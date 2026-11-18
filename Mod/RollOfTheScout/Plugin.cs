using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using RollOfTheScout.Patches;
using Photon.Pun;
using UnityEngine;

namespace RollOfTheScout
{
    /// <summary>
    /// 方案 B「仅主机安装即可游玩」职业模组入口。
    /// 主机执行完整职业逻辑；装有主模组的客机另通过共用组件处理本机残魂宝石结算。
    /// </summary>
    [BepInPlugin(Guid, "RollOfTheScout", "1.2.0")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.peakmodding.RollOfTheScout";

        internal static ManualLogSource Log;

        /// <summary>本模组的 Harmony 实例（第三方兼容层也需要它来挂补丁）。</summary>
        internal static Harmony HarmonyInstance;

        private Harmony _harmony;

        /// <summary>
        /// 本次运行模组的**正式版本号**（取自 BepInEx 插件信息，例如 <c>1.2.0</c>）。
        ///
        /// 配置迁移**只按正式发布版本比对**，不使用开发过程中的批次号：
        /// 玩家是按版本号更新的，同一版本内部的分批实装 / 测试改动不属于玩家的「本次更新内容」。
        /// </summary>
        private string CurrentVersion
        {
            get
            {
                try
                {
                    return Info != null && Info.Metadata != null && Info.Metadata.Version != null
                        ? Info.Metadata.Version.ToString()
                        : "0.0.0";
                }
                catch
                {
                    return "0.0.0";
                }
            }
        }

        /// <summary>
        /// 配置默认值迁移（在 <see cref="ModConfig.Initialize"/> 之后调用）。
        ///
        /// 目标语义（与用户约定）：
        /// · **本次版本更新中默认值发生变化的键** → 强制重置为新版默认值；
        /// · **默认值未变化的键** → 完全继承上一版配置文件中的数值（无论玩家是否手动改过）；
        /// · 新增键由 BepInEx 自然补默认值；已删除 / 改名的旧键留在文件里，不影响运行。
        ///
        /// 「上一版」= 玩家**上次实际运行的正式版本**：
        /// 1. 有 <c>.defaults</c> 快照（1.2.0 起写入，首行带版本号）→ 直接与该版本默认值逐键比较；
        /// 2. 没有快照（从 1.1.x / 1.0.x 升级）→ 读取旧机制留下的 <c>.cfg.rev</c> 批次标记，
        ///    按 <see cref="LegacyChangedKeys"/> 选择「该版本 → 当前版本」的默认值变化集合。
        ///    例如 1.1.1 直升 1.2.0 与 1.1.2 直升 1.2.0 使用不同的集合。
        /// 3. 跳过中间版本（如 1.1.1 → 1.2.0）时，同样按玩家实际持有的版本比对，无需逐版升级。
        /// </summary>
        private void MigrateConfigDefaults(BepInEx.Configuration.ConfigFile config, bool hadConfigFile)
        {
            try
            {
                if (config == null) return;
                string path = config.ConfigFilePath;
                if (string.IsNullOrEmpty(path)) return;

                string version = CurrentVersion;
                string snapshotPath = path + ".defaults";
                string markerPath = path + ".rev";

                // 旧机制（≤1.1.2）在 .cfg.rev 里写的是开发批次号，用于识别玩家上次运行的正式版本。
                string legacyMarker = null;
                try
                {
                    if (System.IO.File.Exists(markerPath))
                    {
                        legacyMarker = System.IO.File.ReadAllText(markerPath).Trim();
                    }
                }
                catch
                {
                    // 标记不可读时按「未知旧版」处理
                }

                bool hasSnapshot = System.IO.File.Exists(snapshotPath);
                string snapshotVersion = null;
                var previousDefaults = new Dictionary<string, string>(System.StringComparer.Ordinal);
                if (hasSnapshot)
                {
                    bool first = true;
                    foreach (string line in System.IO.File.ReadAllLines(snapshotPath))
                    {
                        if (first)
                        {
                            first = false;
                            const string header = "#version\t";
                            if (line.StartsWith(header, System.StringComparison.Ordinal))
                            {
                                snapshotVersion = line.Substring(header.Length).Trim();
                                continue;
                            }
                        }
                        string[] parts = line.Split('\t');
                        if (parts.Length != 3) continue;
                        try
                        {
                            previousDefaults[parts[0] + "\t" + parts[1]] =
                                System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(parts[2]));
                        }
                        catch
                        {
                            // 单行损坏不影响其余键
                        }
                    }
                }

                // 决定比对来源：
                //   null 集合 + compareSnapshot=false → 不迁移（首次安装 / 同一正式版本）
                bool compareSnapshot = false;
                HashSet<string> legacyIds = null;
                string source;

                if (!hadConfigFile)
                {
                    source = "首次安装（无旧配置）";
                }
                else if (hasSnapshot && previousDefaults.Count > 0)
                {
                    if (string.Equals(snapshotVersion, version, System.StringComparison.Ordinal))
                    {
                        source = $"同一正式版本 {version}（不迁移，仅刷新快照）";
                    }
                    else
                    {
                        compareSnapshot = true;
                        source = snapshotVersion == null
                            ? "无版本快照（按快照内容比对）"
                            : $"快照版本 {snapshotVersion} → {version}";
                    }
                }
                else if (string.Equals(legacyMarker, version, System.StringComparison.Ordinal))
                {
                    source = $"同一正式版本 {version}（不迁移，仅刷新快照）";
                }
                else
                {
                    legacyIds = ResolveLegacyChangedIds(legacyMarker);
                    source = legacyMarker == null
                        ? $"未知旧版 → {version}（按全部历史变化处理）"
                        : $"旧版批次 {legacyMarker} → {version}";
                }

                int forced = 0;
                foreach (var def in config.Keys)
                {
                    var entry = config[def];
                    if (entry == null) continue;

                    string key = def.Section + "\t" + def.Key;
                    string currentDefault =
                        BepInEx.Configuration.TomlTypeConverter.ConvertToString(entry.DefaultValue, entry.SettingType);

                    bool changed = false;
                    if (compareSnapshot)
                    {
                        if (previousDefaults.TryGetValue(key, out string oldDefault))
                        {
                            changed = !string.Equals(oldDefault, currentDefault, System.StringComparison.Ordinal);
                        }
                    }
                    else if (legacyIds != null)
                    {
                        changed = legacyIds.Contains(key);
                    }

                    if (!changed) continue;

                    entry.BoxedValue = entry.DefaultValue;
                    forced++;
                    Log.LogInfo(
                        $"[RollOfTheScout] 配置默认值已更新并重置：{def.Section} / {def.Key} = {currentDefault}");
                }

                // 写入/更新「当前版本默认值」快照，供下一次正式版本更新比较
                var sb = new System.Text.StringBuilder();
                sb.Append("#version\t").Append(version).Append('\n');
                foreach (var def in config.Keys)
                {
                    var entry = config[def];
                    if (entry == null) continue;
                    string value =
                        BepInEx.Configuration.TomlTypeConverter.ConvertToString(entry.DefaultValue, entry.SettingType)
                        ?? string.Empty;
                    sb.Append(def.Section).Append('\t').Append(def.Key).Append('\t')
                      .Append(System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value))).Append('\n');
                }

                string snapshot = sb.ToString();
                if (!hasSnapshot || System.IO.File.ReadAllText(snapshotPath) != snapshot)
                {
                    System.IO.File.WriteAllText(snapshotPath, snapshot, new System.Text.UTF8Encoding(false));
                }
                // 标记改为正式版本号，后续启动即可直接按版本号判断
                if (!string.Equals(legacyMarker, version, System.StringComparison.Ordinal))
                {
                    System.IO.File.WriteAllText(markerPath, version);
                }

                if (forced > 0)
                {
                    config.Save();
                    Log.LogWarning(
                        $"[RollOfTheScout] 配置迁移完成（{source}）：{forced} 项默认值发生变化并已强制重置，"
                        + "其余配置保持上一版数值不变。");
                }
            }
            catch (System.Exception e)
            {
                // 迁移失败不影响启动：BepInEx 仍按当前文件运行
                Log.LogWarning($"[RollOfTheScout] 配置默认值迁移失败（已忽略）：{e.Message}");
            }
        }

        /// <summary>
        /// 把旧版批次标记解析成「相对当前正式版本，默认值发生过变化的键」。
        ///
        /// 键用**中文分区 + 中文键名**书写（与 Config.cs 的 BindL 参数一致），
        /// 运行时再经 <see cref="ConfigLocalization.Section"/> / <see cref="ConfigLocalization.Key"/>
        /// 转成实际写入 cfg 的双语名——Section / Key 是固定双语（英文在前、中文在后），
        /// 因此不能直接用中文名去匹配 <c>config.Keys</c>。
        ///
        /// 未知标记（玩家删除过 .cfg.rev，或版本比 1.0.7 还早）→ 取全部历史变化的并集，
        /// 宁可多重置（约 20 项），也不让旧默认值残留。
        /// </summary>
        private static HashSet<string> ResolveLegacyChangedIds(string legacyMarker)
        {
            var ids = new HashSet<string>(System.StringComparer.Ordinal);

            string[] pairs;
            if (!string.IsNullOrEmpty(legacyMarker)
                && LegacyChangedKeys.TryGetValue(legacyMarker, out string[] known))
            {
                pairs = known;
            }
            else
            {
                var all = new List<string>();
                foreach (var kv in LegacyChangedKeys) all.AddRange(kv.Value);
                pairs = all.ToArray();
            }

            foreach (string pair in pairs)
            {
                int tab = pair.IndexOf('\t');
                if (tab <= 0) continue;
                string zhSection = pair.Substring(0, tab);
                string zhKey = pair.Substring(tab + 1);
                try
                {
                    ids.Add(ConfigLocalization.Section(zhSection) + "\t"
                            + ConfigLocalization.Key(zhSection, zhKey));
                }
                catch
                {
                    ids.Add(pair);
                }
            }
            return ids;
        }

        /// <summary>
        /// 旧版（无 <c>.defaults</c> 快照）→ 当前 1.2.0 的默认值变化集合。
        ///
        /// 键 = <c>分区\t键名</c>（中文，与 Config.cs 的 BindL 参数一致）；
        /// 表由 1.1.0 / 1.1.1 / 1.1.2 / 1.0.7 的源码与 1.2.0 逐键机械比对得出。
        ///
        /// **维护规则**：以后某版再次修改默认值时，若希望「跳过该版本的玩家」也能被强制重置，
        /// 需要把该键补进所有**更早版本**的集合（BepInEx 会自动给旧文件补新增键，不必处理新增键）。
        /// 玩家只要运行过 ≥1.2.0 的版本，就改由 <c>.defaults</c> 快照精确比较，无需维护本表。
        /// </summary>
        private static readonly Dictionary<string, string[]> LegacyChangedKeys =
            new Dictionary<string, string[]>(System.StringComparer.Ordinal)
            {
                // 1.1.2（旧机制批次标记）→ 1.2.0：12 项
                ["2026-11-02-trickster-1"] = new[]
                {
                    "M\t享受-无状态扣除",
                    "法师\t反噬-诅咒",
                    "法师\t卷轴-发放间隔",
                    "法师\t卷轴-骷髅诅咒",
                    "法师\t献祭-自身诅咒",
                    "救火队员\t火线救援-额外体力",
                    "救火队员\t尽职尽责-冷却",
                    "救火队员\t尽职尽责-石化",
                    "榔王\t上瘾-检查间隔",
                    "榔王\t上瘾-困倦",
                    "太空人\tNASA-额外增加",
                    "特级厨师\t煤气中毒-每N次",
                },

                // 1.1.1 → 1.2.0：13 项（1.1.2 的 12 项 + 捣蛋鬼发糖 120 → 123）
                ["2026-11-01-alchemist-1"] = new[]
                {
                    "M\t享受-无状态扣除",
                    "捣蛋鬼\t发糖-触发间隔",
                    "法师\t反噬-诅咒",
                    "法师\t卷轴-发放间隔",
                    "法师\t卷轴-骷髅诅咒",
                    "法师\t献祭-自身诅咒",
                    "救火队员\t火线救援-额外体力",
                    "救火队员\t尽职尽责-冷却",
                    "救火队员\t尽职尽责-石化",
                    "榔王\t上瘾-检查间隔",
                    "榔王\t上瘾-困倦",
                    "太空人\tNASA-额外增加",
                    "特级厨师\t煤气中毒-每N次",
                },

                // 1.1.0 → 1.2.0：15 项（1.1.1 的 13 项 + 炼金术士 2 项）
                ["2026-10-31-halloween-hat-1"] = new[]
                {
                    "M\t享受-无状态扣除",
                    "捣蛋鬼\t发糖-触发间隔",
                    "法师\t反噬-诅咒",
                    "法师\t卷轴-发放间隔",
                    "法师\t卷轴-骷髅诅咒",
                    "法师\t献祭-自身诅咒",
                    "炼金术士\t等价交换-负面增加",
                    "炼金术士\t能量汲取-触发次数",
                    "救火队员\t火线救援-额外体力",
                    "救火队员\t尽职尽责-冷却",
                    "救火队员\t尽职尽责-石化",
                    "榔王\t上瘾-检查间隔",
                    "榔王\t上瘾-困倦",
                    "太空人\tNASA-额外增加",
                    "特级厨师\t煤气中毒-每N次",
                },

                // 1.0.7~1.0.9（同一批次标记，按最早的 1.0.7 取并集）→ 1.2.0：17 项
                ["2026-10-25-bilingual3"] = new[]
                {
                    "M\t享受-无状态扣除",
                    "残魂\t封印之力-客机判定冷却",
                    "法师\t反噬-诅咒",
                    "法师\t卷轴-发放间隔",
                    "法师\t卷轴-骷髅诅咒",
                    "法师\t献祭-自身诅咒",
                    "和平主义者\t和平？-踢中体力",
                    "和平主义者\t和平？-未中扣体力",
                    "救火队员\t火线救援-额外体力",
                    "救火队员\t尽职尽责-冷却",
                    "救火队员\t尽职尽责-石化",
                    "榔王\t上瘾-检查间隔",
                    "榔王\t上瘾-困倦",
                    "太空人\tNASA-额外增加",
                    "太空人\t太空食品安全-中毒",
                    "特级厨师\t煤气中毒-每N次",
                    "童军\t集体-半径",
                },
            };

        private void Awake()
        {
            Log = Logger;

            // 绑定前先确认「本次启动之前是否已有旧配置」：全新安装没有可继承的数值，不需要迁移。
            bool hadConfigFile = false;
            try
            {
                hadConfigFile = Config != null && !string.IsNullOrEmpty(Config.ConfigFilePath)
                    && System.IO.File.Exists(Config.ConfigFilePath);
            }
            catch
            {
                // 路径不可用时按「无旧配置」处理
            }

            // 配置项为固定中英双语（见 ConfigLocalization）；绑定到插件自身的 Config，ModConfig 才能读到。
            ModConfig.Initialize(Config);

            // 配置迁移：按「玩家上次实际运行的正式版本」比对默认值。
            MigrateConfigDefaults(Config, hadConfigFile);

            // 驱动器：主机执行完整职业逻辑；客机模式另由共用组件处理本机残魂宝石结算。
            gameObject.AddComponent<HostClassManager>();
            var milesLocal = gameObject.AddComponent<RollOfTheScout.Shared.MilesSoulLocal>();
            milesLocal.Configure(
                msg => Log.LogInfo($"[RollOfTheScout] {msg}"),
                msg => Log.LogWarning($"[RollOfTheScout] {msg}"));

            _harmony = new Harmony(Guid);
            HarmonyInstance = _harmony;

            // 关卡切换
            var lightRpc = AccessTools.Method(typeof(Campfire), "Light_Rpc");
            TryPatch("Campfire.Light_Rpc", lightRpc,
                postfix: AccessTools.Method(typeof(CampfireLightPatch), nameof(CampfireLightPatch.Postfix)));

            // 古老雕像使用事件。
            // 必须挂 Prefix：RespawnChest.SpawnItems 内部会先复活所有死亡玩家，
            // Prefix 才能在复活前统计到真实的死亡人数（见 RespawnChestPatch）。
            var spawnItems = AccessTools.Method(typeof(RespawnChest), "SpawnItems",
                new[] { typeof(List<Transform>) });
            TryPatch("RespawnChest.SpawnItems", spawnItems,
                prefix: AccessTools.Method(typeof(RespawnChestPatch), nameof(RespawnChestPatch.Prefix)));

            // 「复活继承」（领袖 / 后勤 / 挑战者·极限）的确定性通道：挂原版 Character.ReviveCharacter(bool)。
            // 该方法由 RPCA_ReviveAtPosition 在每个客户端（含主机）本地调用，因此**任何**复活来源
            // （童军雕像 / 古老雕像 / 骸骨之书 / 篝火与虚空复活 / 中途加入者首次复活，乃至「仅昏迷倒地被雕像复活」）
            // 都能被覆盖；非 [PunRPC] 方法，签名不会被 PEAKERRpcInfo 改写，故用宽松解析取「首参为 bool」的重载。
            var reviveCharacter = ResolveMethod(typeof(Character), "ReviveCharacter", typeof(bool));
            TryPatch("Character.ReviveCharacter (复活继承·确定性通道)", reviveCharacter,
                prefix: AccessTools.Method(typeof(ReviveCharacterPatch), nameof(ReviveCharacterPatch.Prefix)),
                postfix: AccessTools.Method(typeof(ReviveCharacterPatch), nameof(ReviveCharacterPatch.Postfix)));

            // 背人状态自愈（主机侧兜底）：修复「被背起后苏醒/死亡仍吸附在背人者身上」。
            // 原版 CharacterCarrying.Update 的自动放下只由**背人者的拥有者客户端**执行
            // （条件带 refs.view.IsMine），且死亡 / 复活都不会清理 isCarried / carrier；
            // 这里让主机在那一步没执行时代为广播原版 RPCA_Drop（客机零安装也能被修复）。
            var carryingUpdate = AccessTools.Method(typeof(CharacterCarrying), "Update");
            TryPatch("CharacterCarrying.Update (背人状态自愈)", carryingUpdate,
                postfix: AccessTools.Method(typeof(CarryReleaseWatchdogPatch), nameof(CarryReleaseWatchdogPatch.Postfix)));

            // 刺客·刺杀：获得物品按概率替换为仪式匕首。
            // 拦截 Player.AddItem —— 物品真正进入玩家背包/物品栏的唯一漏斗；
            // 拾取时由主机执行（Item.RequestPickup 内部调用），只在主机生效（见 AssassinPickupPatch）。
            var addItem = AccessTools.Method(typeof(Player), "AddItem");
            TryPatch("Player.AddItem", addItem,
                prefix: AccessTools.Method(typeof(AssassinPickupPatch), nameof(AssassinPickupPatch.Prefix)));

            // 野人·知识污染：拾取岩钉 / 绳索炮 / 锁链发射器 / 救援抓钩 / 反重力炮时变成木棍。
            // 与刺客·刺杀共用同一拦截点 Player.AddItem（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
            TryPatch("Player.AddItem (野人·知识污染)", addItem,
                prefix: AccessTools.Method(typeof(SavagePickupPatch), nameof(SavagePickupPatch.Prefix)));

            // 死灵法师·骸骨：拾取潘多拉魔盒时直接变成骸骨之书。
            // 同样共用 Player.AddItem 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
            TryPatch("Player.AddItem (死灵法师·骸骨·魔盒变书)", addItem,
                prefix: AccessTools.Method(typeof(NecromancerPickupPatch), nameof(NecromancerPickupPatch.Prefix)));

            // 石像鬼·石化改挂 Item.RequestPickup（见下方与潘多拉共用的拦截点）：
            // 本轮调整后石头在多数分支需要「直接消失」，只有 RequestPickup 能拿到世界物品实例并销毁。

            // 程序员·【溢出】：把「额外体力超过上限」的结果改为取模。
            // 挂原版 Character.AddExtraStamina(float)（非 [PunRPC]、签名稳定）。
            // 该方法受 view.IsMine 保护，只在拥有者客户端执行 —— 覆盖「主机自己的角色」；
            // 「主机下发给任意玩家的增量」由 HostApi.ExtraStaminaAdjust 钩子覆盖（见 ProgrammerOverflowPatch 注释）。
            var addExtraStamina = ResolveMethod(typeof(Character), "AddExtraStamina", typeof(float));
            TryPatch("Character.AddExtraStamina (程序员·溢出)", addExtraStamina,
                prefix: AccessTools.Method(typeof(ProgrammerOverflowPatch), nameof(ProgrammerOverflowPatch.Prefix)));

            // 潘多拉之子·潘多拉：拾取物品 50% 变潘多拉魔盒 / 50% 直接消失。
            // 拦截 Item.RequestPickup —— [PunRPC]，拾取者以 RpcTarget.MasterClient 调用，只在主机执行。
            // 与 Item.Consume 同理，PEAKERRpcInfo 会给 [PunRPC] 方法追加 PhotonMessageInfo 参数，
            // 精确签名匹配会失败，故同样用宽松解析（按名 + 首参 PhotonView）。
            var requestPickup = ResolveItemRequestPickup();
            if (requestPickup == null)
            {
                Log.LogWarning("[RollOfTheScout] 未找到 Item.RequestPickup，潘多拉·拾取效果将不可用。");
            }
            else
            {
                TryPatch("Item.RequestPickup", requestPickup,
                    prefix: AccessTools.Method(typeof(PandoraPickupPatch), nameof(PandoraPickupPatch.Prefix)));

                // 圣人·完美主义：拾取物品按概率直接消失。
                // 与潘多拉之子共用同一拦截点 Item.RequestPickup（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (圣人·完美主义)", requestPickup,
                    prefix: AccessTools.Method(typeof(SaintPickupPatch), nameof(SaintPickupPatch.Prefix)));

                // 挑战者·不屑：拾取潘多拉魔盒时物品直接消失。
                // 同样共用 Item.RequestPickup 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (挑战者·不屑)", requestPickup,
                    prefix: AccessTools.Method(typeof(ChallengerDisdainPickupPatch), nameof(ChallengerDisdainPickupPatch.Prefix)));

                // 领队·迈尔斯残魂·封印之力：除特殊物品外，拾取物品直接消失。
                // 同样共用 Item.RequestPickup 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (迈尔斯残魂·封印之力)", requestPickup,
                    prefix: AccessTools.Method(typeof(MilesPickupPatch), nameof(MilesPickupPatch.Prefix)));

                // 区·分解者：拾取「分解者物品池」中的物品时，物品直接消失并使自身饥饿下降。
                // 同样共用 Item.RequestPickup 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (区·分解者)", requestPickup,
                    prefix: AccessTools.Method(typeof(QuDecomposerPickupPatch), nameof(QuDecomposerPickupPatch.Prefix)));

                // 太空人·轻飘飘 / 飞起来：拾取气球直接消失；拾取物品按概率变为火箭背包 / 喷气背包。
                // 同样共用 Item.RequestPickup 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (太空人·轻飘飘/飞起来)", requestPickup,
                    prefix: AccessTools.Method(typeof(AstronautPickupPatch), nameof(AstronautPickupPatch.Prefix)));

                // 混乱末影人·混乱：拾取物品按概率直接消失，并强制对自己使用一次潘多拉餐盒。
                // 同样共用 Item.RequestPickup 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (混乱末影人·混乱)", requestPickup,
                    prefix: AccessTools.Method(typeof(ChaosEndermanPickupPatch), nameof(ChaosEndermanPickupPatch.Prefix)));

                // 石像鬼·石化：食物变石头；拾取石头按概率消失并结算收益 / 化雕像。
                // 必须挂 RequestPickup（而非 Player.AddItem），因为需要销毁世界物品。
                TryPatch("Item.RequestPickup (石像鬼·石化)", requestPickup,
                    prefix: AccessTools.Method(typeof(GargoylePickupPatch), nameof(GargoylePickupPatch.Prefix)));

                // 炼金术士·等价交换 / 能量汲取：工具转化为随机物品、可食用物品直接销毁。
                // 同样必须挂 RequestPickup：两者都要销毁世界物品。
                TryPatch("Item.RequestPickup (炼金术士·等价交换/能量汲取)", requestPickup,
                    prefix: AccessTools.Method(typeof(AlchemistPickupPatch), nameof(AlchemistPickupPatch.Prefix)));

                // 捣蛋鬼·拾取变糖：可食用物品按概率替换为随机糖果（销毁原物品后发放糖果）。
                // 同样共用 Item.RequestPickup 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.RequestPickup (捣蛋鬼·拾取变糖)", requestPickup,
                    prefix: AccessTools.Method(typeof(TricksterPickupPatch), nameof(TricksterPickupPatch.Prefix)));
            }

            // 混乱末影人·末影：直接丢弃曲迁菇 → 清除；蓄力扔出 → 正常生效。
            // 两者靠原版 RPC_SetThrownData 的蓄力值区分（主机可判定，客机零安装）。
            // 按名解析（与 Consume 同理：运行时 [PunRPC] 方法可能被 PEAKERRpcInfo 重写）。
            var rpcSetThrownData = AccessTools.Method(typeof(Item), "RPC_SetThrownData");
            if (rpcSetThrownData == null)
            {
                Log.LogWarning("[RollOfTheScout] 未找到 Item.RPC_SetThrownData，混乱末影人·末影的「丢弃清除」效果将不生效。");
            }
            else
            {
                TryPatch("Item.RPC_SetThrownData (混乱末影人·末影)", rpcSetThrownData,
                    prefix: AccessTools.Method(typeof(ChaosEndermanDropClearPatch), nameof(ChaosEndermanDropClearPatch.Prefix)));
            }

            // 转职：食用指定物品（默认诡异菇）后更换职业。
            // 拦截 Item.Consume —— [PunRPC]，食用者以 RpcTarget.All 广播，主机也收得到（见 ReclassConsumePatch）。
            //
            // 注意：不能用 AccessTools.Method(typeof(Item), "Consume", new[]{ typeof(int) }) 精确匹配 ——
            // 游戏运行时 Assembly-CSharp 会被预加载补丁（PEAKERRpcInfo）重写，[PunRPC] 方法的签名
            // 可能被改动，实测该精确匹配会返回 null（日志：未找到目标方法，跳过补丁：Item.Consume）。
            // 因此这里改用宽松解析（按名 + 首个参数为 int），并在失败时依赖 GlobalEvents.OnItemConsumed 兜底。
            var consume = ResolveItemConsume();
            if (consume == null)
            {
                Log.LogWarning(
                    "[RollOfTheScout] 未找到 Item.Consume，转职、野人·野性未泯与待皓·模因污染将只依赖 GlobalEvents.OnItemConsumed 兜底通道。");
            }
            else
            {
                TryPatch("Item.Consume", consume,
                    prefix: AccessTools.Method(typeof(ReclassConsumePatch), nameof(ReclassConsumePatch.Prefix)));

                // 野人·野性未泯：食用包装食物 / 烤过的食物时增加损伤。
                // 与转职共用同一拦截点 Item.Consume（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.Consume (野人·野性未泯)", consume,
                    prefix: AccessTools.Method(typeof(SavageEatPatch), nameof(SavageEatPatch.Prefix)));

                // 待皓·模因污染：本局存在待皓职业玩家时，其他玩家食用触发物品（好大蛋砸出的煎蛋 Egg）直接转职成待皓。
                // 同样共用 Item.Consume（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.Consume (待皓·模因污染)", consume,
                    prefix: AccessTools.Method(typeof(MemeConsumePatch), nameof(MemeConsumePatch.Prefix)));

                // 太空人·太空食品安全：食用「包装食物 / 烤熟的食物」以外的食物时 +中毒。
                // 同样共用 Item.Consume（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.Consume (太空人·太空食品安全)", consume,
                    prefix: AccessTools.Method(typeof(AstronautEatPatch), nameof(AstronautEatPatch.Prefix)));

                // 榔王：精品大果 / 上瘾 / 纤维化 / 没吃的赶紧戒。
                // 同样共用 Item.Consume（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.Consume (榔王)", consume,
                    prefix: AccessTools.Method(typeof(LangwangEatPatch), nameof(LangwangEatPatch.Prefix)));

                // 混乱末影人·末影：食用运动饮料 / 万灵药后 +损伤。
                // 同样共用 Item.Consume（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.Consume (混乱末影人·末影)", consume,
                    prefix: AccessTools.Method(typeof(ChaosEndermanEatPatch), nameof(ChaosEndermanEatPatch.Prefix)));

                // 捣蛋鬼·蛀牙：食用棉花糖 / 大棒棒糖后 +损伤。
                // 同样共用 Item.Consume（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
                TryPatch("Item.Consume (捣蛋鬼·蛀牙)", consume,
                    prefix: AccessTools.Method(typeof(TricksterEatPatch), nameof(TricksterEatPatch.Prefix)));
            }

            // 旗手·执旗：检测「检查点旗标被插下」。
            // 拦 CheckpointFlag.SetColor —— 插旗者客户端在 CheckpointFlag.Initialize 末尾以
            // RpcTarget.AllBuffered 广播，主机也收得到；插旗者身份由旗标的 PhotonView.Owner 反查。
            // 同样用宽松解析：PEAKERRpcInfo 会给 [PunRPC] 方法追加 PhotonMessageInfo。
            var setFlagColor = ResolveMethod(typeof(CheckpointFlag), "SetColor", typeof(Vector3));
            TryPatch("CheckpointFlag.SetColor", setFlagColor,
                postfix: AccessTools.Method(typeof(CheckpointFlagPatch), nameof(CheckpointFlagPatch.Postfix)));

            // 舞王·舞动青春 / 全场欢呼：感知「谁做了表情 / 跳舞」。
            // 拦 CharacterAnimations.RPCA_PlayRemove —— [PunRPC]，做表情的客户端以 RpcTarget.All 广播，
            // 主机也收得到；同一 RPC 也用于「主机强制任意玩家跳舞」。同样用宽松解析。
            var playEmote = ResolveMethod(typeof(CharacterAnimations), "RPCA_PlayRemove", typeof(string));
            TryPatch("CharacterAnimations.RPCA_PlayRemove", playEmote,
                postfix: AccessTools.Method(typeof(EmotePatch), nameof(EmotePatch.Postfix)));

            // 挑战者·不屑：抓钩（黄金抓钩 / 救援抓钩）钩到玩家时，持钩的挑战者立刻灌满困倦（直接昏迷）。
            // 拦 RescueHook.RPCA_RescueCharacter —— [PunRPC]，钩到角色时以 RpcTarget.All 广播，主机也收得到；
            // 钩到墙壁走 RPCA_RescueWall（另一 RPC），不会误触发。同样用宽松解析（按名 + 首参 PhotonView）。
            var rescueChar = ResolveMethod(typeof(RescueHook), "RPCA_RescueCharacter", typeof(PhotonView));
            TryPatch("RescueHook.RPCA_RescueCharacter (挑战者·不屑)", rescueChar,
                postfix: AccessTools.Method(typeof(ChallengerHookPatch), nameof(ChallengerHookPatch.Postfix)));

            // 黑魔法·天灾兜底：关卡内无 TornadoSpawner（无 TornadoPoints 目标点）时，
            // 龙卷风仍会生成，但 targetParent 为空，需跳过原版 PickTarget，否则每帧 NullReferenceException。
            var tornadoPickTarget = ResolveMethod(typeof(Tornado), "PickTarget", null);
            TryPatch("Tornado.PickTarget (法师·天灾兜底)", tornadoPickTarget,
                prefix: AccessTools.Method(typeof(TornadoPickTargetPatch), nameof(TornadoPickTargetPatch.Prefix)));

            // 特级厨师 / 炊事员·烹饪类效果：感知「谁烤制了什么」。
            // 拦 ItemCooking.FinishCookingImpl —— 它由 [PunRPC] SyncCookingStateRPC(FinishCooking)（RpcTarget.All）
            // 在**所有客户端（含主机）**上调用，因此主机能零客机安装地收到任意玩家的烤制完成事件；
            // 该方法是私有、无参、非 [PunRPC]，签名稳定，用宽松解析（按名）挂载即可。
            var finishCooking = ResolveMethod(typeof(ItemCooking), "FinishCookingImpl", null);
            TryPatch("ItemCooking.FinishCookingImpl (特级厨师/炊事员·烹饪感知)", finishCooking,
                prefix: AccessTools.Method(typeof(CookingFinishPatch), nameof(CookingFinishPatch.Prefix)));

            // 和平主义者·和平？：把「右键（原本拉人）」改为踢人。
            // 拦 CharacterGrabbing.RPCA_StartReaching —— [PunRPC]，玩家按下右键时由本人以 RpcTarget.All 广播，
            // 主机也收得到；主机随即取消拉人（RPCA_StopReaching）并在主机侧完成踢击判定与表现。
            // ⚠ 刻意不调用原版 RPCA_Kick：它会把 isKicking 置真，而该标记只在「踢人模式」下才会被复位，
            // 正常模式下会导致角色永久无法移动（实测 bug）。
            var startReaching = ResolveMethod(typeof(CharacterGrabbing), "RPCA_StartReaching", null);
            TryPatch("CharacterGrabbing.RPCA_StartReaching (和平主义者·右键改踢人)", startReaching,
                postfix: AccessTools.Method(typeof(PacifistReachPatch), nameof(PacifistReachPatch.Postfix)));

            // 自恋狂·精致 / 化学中毒：感知「用完 1 瓶防晒喷雾」。
            // 拦 Action_ReduceUses.ReduceUsesRPC —— [PunRPC]，使用者以 RpcTarget.All 广播，主机也收得到；
            // 递减后 ItemUses == 0 即「这瓶用完」。与其它 [PunRPC] 同理，用宽松解析（按名）应对
            // PEAKERRpcInfo 追加 PhotonMessageInfo 参数导致的签名变化。
            var reduceUses = ResolveMethod(typeof(Action_ReduceUses), "ReduceUsesRPC", null);
            TryPatch("Action_ReduceUses.ReduceUsesRPC (自恋狂·防晒喷雾用完)", reduceUses,
                postfix: AccessTools.Method(typeof(SunscreenUsePatch), nameof(SunscreenUsePatch.Postfix)));

            // 自恋狂·精致（补充）：感知「谁获得了防晒状态」。
            // 挂原版 Affliction_Sunscreen.OnApplied（首次套上）与 Affliction_Sunscreen.Stack（已持有时再次套上刷新）：
            // 两回调均由 CharacterAfflictions 在「新增 / 刷新」时调用；主机对远端角色经 SyncAfflictionsRPC
            // 也会走到（首次 fromRPC:true / 刷新直接 Stack），故零客机安装也感知得到。
            // 用 DeclaredOnly 确保取到 Affliction_Sunscreen 自身的重写（而非基类 Affliction 的空实现）。
            const System.Reflection.BindingFlags declaredInstance =
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly;
            var sunscreenApplied = typeof(Peak.Afflictions.Affliction_Sunscreen).GetMethod("OnApplied", declaredInstance);
            TryPatch("Affliction_Sunscreen.OnApplied (自恋狂·精致·获得防晒状态)", sunscreenApplied,
                postfix: AccessTools.Method(typeof(NarcissistSunscreenStatusPatch), nameof(NarcissistSunscreenStatusPatch.OnAppliedPostfix)));

            var sunscreenStack = typeof(Peak.Afflictions.Affliction_Sunscreen).GetMethod("Stack", declaredInstance);
            TryPatch("Affliction_Sunscreen.Stack (自恋狂·精致·获得防晒状态·刷新)", sunscreenStack,
                postfix: AccessTools.Method(typeof(NarcissistSunscreenStatusPatch), nameof(NarcissistSunscreenStatusPatch.StackPostfix)));

            // 乐队成员·乐器：拾取物品按权重替换为乐器，命中黑名单则保持原样。
            // 与刺客/野人/死灵法师共用 Player.AddItem 拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
            TryPatch("Player.AddItem (乐队成员·乐器)", addItem,
                prefix: AccessTools.Method(typeof(BandPickupPatch), nameof(BandPickupPatch.Prefix)));

            // 乐队成员·演奏：感知「谁开始吹响乐器」。
            // 拦 BugleSFX.RPC_StartToot —— [PunRPC]，持乐器者以 RpcTarget.All 广播，
            // 主机也收得到；角色由 item.holderCharacter（兜底 photonView.Owner）反查。
            // 与其它 [PunRPC] 同理，用宽松解析（按名 + 首参）应对 PEAKERRpcInfo 追加 PhotonMessageInfo。
            var tootStart = ResolveMethod(typeof(BugleSFX), "RPC_StartToot", typeof(int));
            TryPatch("BugleSFX.RPC_StartToot (乐队成员·演奏)", tootStart,
                postfix: AccessTools.Method(typeof(BandBuglePatch), nameof(BandBuglePatch.StartTootPostfix)));

            // 领队·迈尔斯残魂·童军的盛情（克隆成功）：感知「谁用童军的盛情成功复制了物品」。
            // 拦 Action_CloneSelectedItem.RPCA_Shoot —— [PunRPC]，使用者以 RpcTarget.All 广播，
            // 主机也收得到；success == true 即该次使用成功复制了物品。角色由 ItemActionBase.item.holderCharacter 反查。
            var cloneShoot = ResolveMethod(typeof(Peak.Action_CloneSelectedItem), "RPCA_Shoot", typeof(Vector3));
            TryPatch("Action_CloneSelectedItem.RPCA_Shoot (迈尔斯残魂·童军的盛情)", cloneShoot,
                postfix: AccessTools.Method(typeof(MilesClonePatch), nameof(MilesClonePatch.Postfix)));
            TryPatch("Action_CloneSelectedItem.RPCA_Shoot (残魂本机·童军的盛情)", cloneShoot,
                postfix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalClonePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalClonePatch.Postfix)));

            // 领队·迈尔斯残魂·童军宝石「直接使用」感知（毅力 / 进取 / 野心）。
            // 这些宝石在原版是「口袋行为」，按下使用键时由使用者客户端本地执行对应动作，
            // 既不广播 RPC 也不经过 Item.Consume —— 因此挂这些**本地动作**的 Postfix：
            //   · AmuletBase.ToggleGem()（Action_StrangeGem 里调用，野心等）
            //   · Action_HealingGem.RunAction()（毅力）
            //   · Action_SuperJumpAmulet.RunAction()（进取）
            // Prefix 用来在动作**之前**记录使用者的石化值（零号守则的「使用前」抵消基准）。
            var toggleGem = ResolveMethod(typeof(Peak.AmuletBase), "ToggleGem", null);
            TryPatch("AmuletBase.ToggleGem (迈尔斯残魂·宝石使用)", toggleGem,
                prefix: AccessTools.Method(typeof(MilesGemUsePatch), nameof(MilesGemUsePatch.ToggleGemPrefix)),
                postfix: AccessTools.Method(typeof(MilesGemUsePatch), nameof(MilesGemUsePatch.ToggleGemPostfix)));

            var healingGem = ResolveMethod(typeof(Peak.Action_HealingGem), "RunAction", null);
            TryPatch("Action_HealingGem.RunAction (迈尔斯残魂·童军的毅力)", healingGem,
                prefix: AccessTools.Method(typeof(MilesGemUsePatch), nameof(MilesGemUsePatch.HealingGemPrefix)),
                postfix: AccessTools.Method(typeof(MilesGemUsePatch), nameof(MilesGemUsePatch.HealingGemPostfix)));

            var superJumpAmulet = ResolveMethod(typeof(Peak.Action_SuperJumpAmulet), "RunAction", null);
            TryPatch("Action_SuperJumpAmulet.RunAction (迈尔斯残魂·童军的进取)", superJumpAmulet,
                prefix: AccessTools.Method(typeof(MilesGemUsePatch), nameof(MilesGemUsePatch.SuperJumpAmuletPrefix)),
                postfix: AccessTools.Method(typeof(MilesGemUsePatch), nameof(MilesGemUsePatch.SuperJumpAmuletPostfix)));

            // 装有主模组的客机：与附属模组共用本机残魂动作检测，绕过主机旧副本的启发式写回。
            TryPatch("AmuletBase.ToggleGem (残魂本机·宝石使用)", toggleGem,
                prefix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalGemUsePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalGemUsePatch.ToggleGemPrefix)),
                postfix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalGemUsePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalGemUsePatch.ToggleGemPostfix)));
            TryPatch("Action_HealingGem.RunAction (残魂本机·童军的毅力)", healingGem,
                prefix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalGemUsePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalGemUsePatch.HealingGemPrefix)),
                postfix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalGemUsePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalGemUsePatch.HealingGemPostfix)));
            TryPatch("Action_SuperJumpAmulet.RunAction (残魂本机·童军的进取)", superJumpAmulet,
                prefix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalGemUsePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalGemUsePatch.SuperJumpPrefix)),
                postfix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalGemUsePatch),
                    nameof(RollOfTheScout.Shared.MilesLocalGemUsePatch.SuperJumpPostfix)));

            // 领队·迈尔斯残魂·童军宝石「喂食」感知（毅力救人等）。
            // 喂食走 Item.FinishCastSecondary → FeedItem + FeederAction，既不过 RunAction/ToggleGem，
            // 也被 Item.Consume 的「消费者」通道排除（被喂的是昏迷队友）—— 此前主机本人喂宝石完全没有感知。
            // 该方法是普通实例方法、签名稳定（无参），用宽松解析按名挂载即可。
            var finishCast = ResolveMethod(typeof(Item), "FinishCastSecondary", null);
            TryPatch("Item.FinishCastSecondary (迈尔斯残魂·宝石喂食)", finishCast,
                prefix: AccessTools.Method(typeof(MilesFeedGemPatch), nameof(MilesFeedGemPatch.Prefix)),
                postfix: AccessTools.Method(typeof(MilesFeedGemPatch), nameof(MilesFeedGemPatch.Postfix)));
            TryPatch("Item.FinishCastSecondary (残魂本机·宝石喂食)", finishCast,
                prefix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalFeedPatch),
                    nameof(RollOfTheScout.Shared.MilesLocalFeedPatch.Prefix)),
                postfix: AccessTools.Method(typeof(RollOfTheScout.Shared.MilesLocalFeedPatch),
                    nameof(RollOfTheScout.Shared.MilesLocalFeedPatch.Postfix)));

            // 领队·迈尔斯残魂·宝石「喂食开始」感知（区分「喂给昏迷者 / 喂给未昏迷者」的必需信息）。
            // 原版 Item.StartUseSecondary 在开始喂食时以 RpcTarget.All 广播
            // SendFeedDataRPC(giverID, recieverID, itemID, totalUsingTime) —— 主机由此可还原
            // 「谁在喂谁」并判断被喂者是否昏迷（客机喂食时主机看不到被喂者，只能靠这条广播）。
            // [PunRPC] 同理由宽松解析（按名 + 首参 int）应对 PEAKERRpcInfo 追加 PhotonMessageInfo。
            var sendFeedData = ResolveMethod(typeof(Item), "SendFeedDataRPC", typeof(int));
            TryPatch("Item.SendFeedDataRPC (迈尔斯残魂·宝石喂食意图)", sendFeedData,
                postfix: AccessTools.Method(typeof(MilesFeedStartPatch), nameof(MilesFeedStartPatch.Postfix)));

            // 领队·迈尔斯残魂·宝石「激活」广播（客机可靠通道）。
            // AmuletBase.ToggleGem() 会自己以 RpcTarget.All 广播 RPC_GemActiveChanged(bool)，
            // 因此**任意玩家（含客机）**激活童军宝石时主机都收得到 —— 不再只靠石化增量的启发式猜测。
            var gemActiveChanged = ResolveMethod(typeof(Peak.AmuletBase), "RPC_GemActiveChanged", typeof(bool));
            TryPatch("AmuletBase.RPC_GemActiveChanged (迈尔斯残魂·宝石激活)", gemActiveChanged,
                postfix: AccessTools.Method(typeof(MilesGemActivePatch), nameof(MilesGemActivePatch.Postfix)));

            // 领队·迈尔斯残魂·宝珠「本局第一次拾取」兜底通道：挂 Player.AddItem
            // （物品真正进入玩家物品栏 / 主手槽的唯一漏斗），补上 RequestPickup 可能漏掉的路径。
            // 与刺客/野人/死灵法师/乐队成员共用同一拦截点（Harmony 支持多 Prefix；玩家单一职业，不冲突）。
            TryPatch("Player.AddItem (迈尔斯残魂·宝石首拾)", addItem,
                prefix: AccessTools.Method(typeof(MilesAddItemPickupPatch), nameof(MilesAddItemPickupPatch.Prefix)));

            // 炮手·火力：感知「谁被童子军大炮发射」。
            // 拦 ScoutCannon.RPCA_LaunchTarget —— [PunRPC]，炮的所有者以 RpcTarget.All 广播，
            // 主机也收得到；无论炮是谁放的，主机都能据此判定被发射者是否在炮手半径内。
            // 与其它 [PunRPC] 同理，用宽松解析（按名 + 首参 int）应对 PEAKERRpcInfo 追加 PhotonMessageInfo。
            var launchTarget = ResolveMethod(typeof(ScoutCannon), "RPCA_LaunchTarget", typeof(int));
            TryPatch("ScoutCannon.RPCA_LaunchTarget (炮手·火力)", launchTarget,
                postfix: AccessTools.Method(typeof(GunnerCannonPatch), nameof(GunnerCannonPatch.Postfix)));

            // 童军·开箱：感知「谁打开了行李箱」。
            // 拦 Luggage.OpenLuggageRPC —— [PunRPC]，开箱者以 RpcTarget.All 广播（Interact_CastFinished），
            // 主机也能收到；开箱者由 PEAKERRpcInfo 追加的 PhotonMessageInfo 提供。
            // 与其它 [PunRPC] 同理，用宽松解析（按名 + 首参 bool）应对签名追加。
            var openLuggage = ResolveMethod(typeof(Luggage), "OpenLuggageRPC", typeof(bool));
            TryPatch("Luggage.OpenLuggageRPC (童军·开箱)", openLuggage,
                postfix: AccessTools.Method(typeof(ScoutLuggagePatch), nameof(ScoutLuggagePatch.Postfix)));

            // 「头顶职业前缀」：把头顶玩家名称改成「【职业】昵称」。
            // 挂在 UIPlayerNames.UpdateName —— 该方法由每个角色的 IsLookedAt.Update() 每帧调用，
            // 是唯一稳定、每帧都会经过、且能拿到「该名称对应角色」的挂点。
            // ⚠ 纯本地 UI 改动：主机与「装了本模组的客机」都能各自看到（职业数据来源不同，见 HostClassManager）。
            // 非 [PunRPC] 方法、签名稳定（int, Vector3, bool, int），用宽松解析（按名 + 首参 int）挂载即可。
            var updateName = ResolveMethod(typeof(UIPlayerNames), "UpdateName", typeof(int));
            TryPatch("UIPlayerNames.UpdateName (头顶职业前缀)", updateName,
                postfix: AccessTools.Method(typeof(DisplayNamePatch), nameof(DisplayNamePatch.Postfix)));

            // 第三方「头顶id显示」模组兼容层（BetterPlayerDistance / Sense of Direction）：
            // 这两个模组会隐藏原版名牌、改用自己绘制的标签，因此仅靠上面的原版名牌补丁在其标签上看不到前缀。
            // 兼容层以运行时反射挂补丁（软依赖，未安装则跳过），实际挂载由 HostClassManager.Update 每帧驱动（限流重试）。
            PeakOverheadCompat.ThirdPartyOverheadNameCompat.Initialize(
                actor => ModConfig.General.NamePrefix.Value && HostClassManager.Instance != null
                    ? HostClassManager.Instance.GetLocalClassNameByActor(actor)
                    : string.Empty,
                msg => Log.LogWarning(msg));

            Log.LogInfo("[RollOfTheScout] 已加载。仅主机（房主）需要安装本模组。");
        }

        /// <summary>
        /// 按方法名宽松解析目标方法，优先返回「首个参数为 <paramref name="firstParam"/>」的重载。
        /// 无 <paramref name="firstParam"/> 时返回第一个同名方法。用于应对 PEAKERRpcInfo 对
        /// <c>[PunRPC]</c> 方法追加 <c>PhotonMessageInfo</c> 参数导致精确签名匹配失败的场景。
        /// </summary>
        private static System.Reflection.MethodInfo ResolveMethod(
            Type type, string name, Type firstParam)
        {
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;

            System.Reflection.MethodInfo loose = null;
            foreach (var m in type.GetMethods(flags))
            {
                if (m.Name != name) continue;
                if (firstParam == null) return m;

                var ps = m.GetParameters();
                if (ps.Length >= 1 && ps[0].ParameterType == firstParam) return m;
                if (loose == null) loose = m;
            }
            return loose;
        }

        /// <summary>
        /// 宽松解析 <c>Item.Consume</c>：按方法名查找，优先取「首个参数为 int」的重载。
        /// 之所以不用 AccessTools 的精确匹配，是因为游戏运行时 Assembly-CSharp 会被预加载补丁重写，
        /// [PunRPC] 方法的签名可能被改动（详见 Awake 中的注释）。
        /// </summary>
        private static System.Reflection.MethodInfo ResolveItemConsume()
        {
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;

            System.Reflection.MethodInfo loose = null;
            foreach (var m in typeof(Item).GetMethods(flags))
            {
                if (m.Name != "Consume") continue;

                var ps = m.GetParameters();
                if (ps.Length >= 1 && ps[0].ParameterType == typeof(int)) return m;
                if (loose == null) loose = m;
            }
            return loose;
        }

        /// <summary>
        /// 宽松解析 <c>Item.RequestPickup</c>：按方法名查找，优先取「首个参数为 PhotonView」的重载。
        /// 与 <see cref="ResolveItemConsume"/> 同理：PEAKERRpcInfo 会给 [PunRPC] 方法追加
        /// <c>PhotonMessageInfo</c> 参数，导致 AccessTools 的精确签名匹配失败。
        /// </summary>
        private static System.Reflection.MethodInfo ResolveItemRequestPickup()
        {
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;

            System.Reflection.MethodInfo loose = null;
            foreach (var m in typeof(Item).GetMethods(flags))
            {
                if (m.Name != "RequestPickup") continue;

                var ps = m.GetParameters();
                if (ps.Length >= 1 && ps[0].ParameterType == typeof(PhotonView)) return m;
                if (loose == null) loose = m;
            }
            return loose;
        }

        private void TryPatch(string label, System.Reflection.MethodBase target,
            System.Reflection.MethodInfo prefix = null, System.Reflection.MethodInfo postfix = null)
        {
            if (target == null)
            {
                Log.LogWarning($"[RollOfTheScout] 未找到目标方法，跳过补丁：{label}（游戏版本可能不兼容）");
                return;
            }
            try
            {
                var prefixMethod = prefix != null ? new HarmonyMethod(prefix) : null;
                var postfixMethod = postfix != null ? new HarmonyMethod(postfix) : null;
                _harmony.Patch(target, prefix: prefixMethod, postfix: postfixMethod);
                Log.LogInfo($"[RollOfTheScout] 补丁成功：{label}");
            }
            catch (Exception e)
            {
                Log.LogError($"[RollOfTheScout] 补丁失败：{label} → {e.Message}");
            }
        }
    }
}