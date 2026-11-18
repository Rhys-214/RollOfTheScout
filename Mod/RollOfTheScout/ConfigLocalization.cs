using System;
using System.Collections.Generic;
using System.Text;

namespace RollOfTheScout
{
    /// <summary>
    /// 配置文件名称的**固定中英双语**规则（不再随游戏语言变化）。
    ///
    /// · Section：英文分类名在前、中文在后（如 <c>General通用</c>、<c>Explorer先驱</c>）；
    /// · Key：英文按中文键的段数分段、每段首字母大写，再加中文
    ///   （如 <c>Hypermetabolism-HungerIntervalSeconds高代谢-饥饿间隔</c>）；
    /// · Description：英文说明一行、中文说明一行。
    ///
    /// 翻译表以「中文 Section | 中文 Key」为索引；未收录的条目自动回退为中文原文。
    /// <see cref="UseEnglish"/> 仍保留（供其它纯文本 UI 使用），但**不再影响配置文件**。
    /// </summary>
    internal static class ConfigLocalization
    {
        /// <summary>是否使用英文配置（由 <see cref="DetectLanguage"/> 依据游戏语言设置）。</summary>
        internal static bool UseEnglish { get; private set; }

        /// <summary>中文 Section → 英文 Section。</summary>
        private static readonly Dictionary<string, string> Sections = new Dictionary<string, string>
        {
            { "通用", "General" },
            { "先驱", "Explorer" },
            { "领袖", "Leader" },
            { "后勤", "Logistician" },
            { "医生", "Doctor" },
            { "刺客", "Assassin" },
            { "潘多拉", "Pandora" },
            { "死灵法师", "Necromancer" },
            { "M", "M" },
            { "野人", "Savage" },
            { "童军", "Scout" },
            { "旗手", "StandardBearer" },
            { "舞王", "Dancer" },
            { "待皓", "Daihao" },
            { "圣人", "Saint" },
            { "法师", "Mage" },
            { "挑战者", "Challenger" },
            { "特级厨师", "MasterChef" },
            { "炊事员", "Cook" },
            { "和平主义者", "Pacifist" },
            { "仓鼠", "Hamster" },
            { "救火队员", "Firefighter" },
            { "自恋狂", "Narcissist" },
            { "独狼", "LoneWolf" },
            { "炮手", "Gunner" },
            { "乐队成员", "Band" },
            { "残魂", "MilesSoul" },
            { "区", "Qu" },
            { "太空人", "Astronaut" },
            { "榔王", "Langwang" },
            { "程序员", "Programmer" },
            { "混乱末影人", "ChaosEnderman" },
            { "石像鬼", "Gargoyle" },
            { "炼金术士", "Alchemist" },
            { "捣蛋鬼", "Trickster" },
        };

        /// <summary>「中文 Section | 中文 Key」→ 英文 Key / 英文 Description。</summary>
        private static readonly Dictionary<string, (string Key, string Desc)> Entries =
            new Dictionary<string, (string Key, string Desc)>
        {
            { "通用|启用模组", ("modEnabled", "Master switch. When off, the host no longer assigns classes or applies any class effects.") },
            { "通用|随机分配职业", ("randomAssignClasses", "Whether the host assigns classes randomly. true = weighted random assignment (no class selection screen); false = assign classes in class order.") },
            { "通用|羁绊-后勤炊事员", ("logisticianCookBond", "Whether to enable the hidden Logistician <-> Cook bond. When enabled, if the run already has at least one Logistician, every later player has a higher chance to be assigned Cook; if there is already at least one Cook, every later player has a higher chance to be assigned Logistician. Each direction is boosted only once (never stacked per player). Applies to opening, mid-join and reclass assignment. Default on.") },
            { "通用|羁绊-后勤炊事员-提升", ("logisticianCookBondBoost", "Weight boost ratio of the Logistician <-> Cook bond (0.5 = +50%, i.e. weight x1.5). Default 0.5. Only applies when random assignment is on; set to 0 to disable the bond.") },
            { "通用|状态轮询间隔", ("statusPollIntervalSeconds", "Interval (seconds) for the host to poll player sync status, used for closed-loop detection of 'Indomitable / Hypermetabolism / Empathy'. Recommended 0.25~1.") },
            { "通用|职业显示-按键", ("classDisplayKey", "Key that shows the current class assignment on the host's screen. Enter a Unity KeyCode name, e.g. Tab, F1, LeftAlt, BackQuote, Mouse2. Note: clients do not have this mod installed, so the panel can only display on the host (host player)'s own screen.") },
            { "通用|职业显示-模式", ("classDisplayMode", "Display mode of the class assignment panel (values 1 / 2 / 3): 1 = show while the key is held and hide immediately on release; 2 = show for 5 seconds after a single press, then auto-hide; 3 = each press toggles between show and hide. Default 1. Legacy text values (HoldToShow / PressToShow / ToggleOnPress, or the Chinese names) are still accepted.") },
            { "通用|法师效果提示", ("mageEffectHint", "Whether to show, in the host screen's top-left notification area, which effect the Mage triggers each time (eases testing and troubleshooting). Default true. The notification looks like 'Mage: XXX triggered [Enhance]', appears at the top-left and disappears after about 8 seconds. The notification only appears on the host (host player)'s own screen; clients without this mod cannot see it. If clients have the addon mod com.peakmodding.RollOfTheScoutClient installed, see 'classDisplayNetworkSync' below.") },
            { "通用|职业显示-网络同步", ("classDisplayNetworkSync", "Whether to broadcast the class assignment and class effect notifications to clients that have the addon mod com.peakmodding.RollOfTheScoutClient installed (so they can display them on their own screens). How it works: the host periodically broadcasts a class snapshot via a Photon custom event (code 197), and broadcasts the notification text on each notification. Clients without the addon mod are completely unaffected (they ignore what they receive), so clients still work with zero installation. Default true. Set to false to fully disable this broadcast (clients will then see no class display).") },
            { "通用|头顶职业前缀", ("overheadClassPrefix", "Whether to rewrite the overhead player name as '[Class] Nickname', e.g. Alice -> [Explorer] Alice. '[Class]' is colored with that player's skin color when entering the game; the nickname keeps its vanilla color. Warning: this runs per frame and per player through the overhead-name refresh patch; if another overhead-name mod is installed at the same time (e.g. AlwaysDisplayPlayerName), both rewrite the text every frame and cause noticeable frame drops. 'Class' is shown as 'English · Chinese'. The overhead name is per-client local UI, so this switch only affects the local screen. Default false (off).") },
            { "通用|转职-启用", ("reclassEnabled", "Master switch for the reclass mechanic. true = players can change class after consuming the 'reclassTriggerItem' below; false = fully disabled. A reclass randomly reassigns a class by weight among other classes that are not yet full; the max number of successful reclasses per player per game is set by 'reclassCount' below; if no class is available (all other classes are full), the attempt has no effect and does not consume a count.") },
            { "通用|转职-触发物品", ("reclassTriggerItem", "Which item triggers a reclass when consumed (enter the item prefab name). Default Mushroom Glow = the weird mushroom. If wrong or empty, the reclass mechanic will not trigger.") },
            { "通用|转职-次数", ("reclassCount", "Max number of successful reclasses per player per game (default 1). Each successful reclass consumes 1; no count is consumed when no class is available. Setting to 0 equals disabling reclass. Resets at the start of each game.") },
            { "通用|转职-表情启用", ("reclassEmoteEnabled", "Whether players may reclass by performing the 'reclassEmote' (default OFF). When enabled, the player performing the emote instantly reclasses once, identical to consuming the trigger item, and SHARES the 'reclassCount' above (each success consumes 1). Only works while the player is alive, not downed and not dead; emotes forcibly played by class effects never trigger it. 'No No' is a high-frequency communication emote, so this is off by default to avoid accidentally consuming the only reclass of the run.") },
            { "通用|转职-表情", ("reclassEmote", "Emote that triggers the reclass. Enter the raw vanilla animation name (default A_Scout_Emote_Nono, i.e. 'No No'). Case-insensitive; empty disables emote reclass. To avoid conflicts with class effects, this value may NOT be an emote that the host forces (A_Scout_Emote_Dance / Dance1 / Dance2 / BackFlip / PlayDead); if it is, emote reclass is automatically disabled.") },
            { "通用|夜晚抵消寒冷", ("nightColdNegate", "Whether to offset the night cold on 'tier 5 and above difficulty' (night adds +2.5 cold every 5 seconds). How it works: this night cold is resolved by vanilla on each player's own client and the host cannot disable it directly, so instead the host periodically adds 'hot' to all living players - in vanilla, hot and cold cancel each other. Only takes effect during 'night + tier >= 5 (or cold night enabled in a custom game) + fewer than 3 checkpoints passed', matching vanilla conditions. Default true (enabled). Set to false to restore vanilla night cold.") },
            { "通用|夜晚抵消寒冷-间隔", ("nightColdNegateIntervalSeconds", "How many seconds between each 'hot' grant (seconds). Default 5, matching the vanilla night cold accumulation pace. Set to 0 or a negative value to disable this effect.") },
            { "通用|夜晚抵消寒冷-量", ("nightColdNegateAmount", "Amount of 'hot' granted each time (0.025 = 2.5 points). Default 0.025: during full night vanilla adds exactly +2.5 cold every 5 seconds (0.005/second), so this default fully offsets it. If affected by other cold sources at the same time, increase as needed.") },
            { "通用|万圣节-南瓜头", ("halloweenPumpkinHat", "Halloween Easter egg: when enabled, every player's hat in the room (including the airport lobby, players joining mid-session and players who left and rejoined) is forced to the Pumpkin Head (hat ID 27); when disabled, each player's original hat is restored. Toggling this option has a built-in 60-second cooldown: changes made during the cooldown are IGNORED (not queued to apply later), so if you changed it during the cooldown, toggle it once again after the cooldown ends. Performing the Shrug emote (A_Scout_Emote_Shrug) switches that player's hat between the original hat and the Pumpkin Head; this toggle has a per-player 30-second cooldown, and during it no check or decision is performed and nothing is queued to apply later. Host-only; default false (disabled).") },
            { "先驱|启用职业", ("explorerEnabled", "Whether to enable the Explorer class.") },
            { "先驱|最大人数", ("explorerMaxPlayers", "Max players the Explorer can be assigned to. Set to 0 for no limit.") },
            { "先驱|最小人数", ("explorerMinPlayers", "Min players the Explorer is assigned to. When player count is insufficient, this class is filled first.") },
            { "先驱|抽取权重", ("explorerWeight", "Weight for the Explorer being picked during random assignment.") },
            { "先驱|背包物品数", ("trailblazeBackpackItemCount", "Trailblaze: how many items are loaded into the backpack equipped directly on that player each time a new level starts (backpack capacity 4). Items are drawn independently and randomly by weight from the item pool below; duplicates are allowed.") },
            { "先驱|物品权重-绳索", ("itemWeightRope", "Item pool weight: Rope RopeSpool.") },
            { "先驱|物品权重-岩钉", ("itemWeightClimbingSpike", "Item pool weight: Climbing Spike ClimbingSpike.") },
            { "先驱|物品权重-童军饼干", ("itemWeightScoutCookies", "Item pool weight: Scout Cookies ScoutCookies.") },
            { "先驱|物品权重-锁链发射器", ("itemWeightChainShooter", "Item pool weight: Chain Shooter ChainShooter.") },
            { "先驱|物品权重-救援抓钩", ("itemWeightRescueHook", "Item pool weight: Rescue Hook RescueHook.") },
            { "先驱|物品权重-反重力炮", ("itemWeightAntiZooka", "Item pool weight: Anti-Zooka AntiZooka.") },
            { "先驱|高代谢-饥饿间隔", ("hypermetabolismHungerIntervalSeconds", "Hypermetabolism: how many seconds between each hunger injection to the Explorer (seconds). Default 20. The injection applies directly and clears the vanilla hunger accumulator, so it overrides/replaces the game's default natural hunger growth.") },
            { "先驱|高代谢-每次饥饿", ("hypermetabolismHungerAmount", "Hypermetabolism: hunger amount per injection. 0.025 = 2.5 points displayed (engine's minimum effective step).") },
            { "先驱|高代谢-加速间隔", ("hypermetabolismSprintIntervalSeconds", "Hypermetabolism: how many seconds between each sprint boost granted to the Explorer (seconds). Default 40. The boost is implemented by having the Explorer 'drink' an energy drink; the duration is determined by the in-game energy drink itself (about 10 seconds), and cannot be overridden when only the host has it installed (see technical doc §8.9); the actual value is printed to the log.") },
            { "先驱|高代谢-加速后清除困倦", ("hypermetabolismClearDrowsyAfterSprint", "Hypermetabolism: drowsy value cleared from the Explorer when the sprint boost ends (0.25 = 25 points). This cancels the drowsy effect that drinking an energy drink attaches when the boost ends. Set to 0 to disable.") },
            { "领袖|启用职业", ("leaderEnabled", "Whether to enable the Leader class.") },
            { "领袖|最大人数", ("leaderMaxPlayers", "Max players the Leader can be assigned to. Set to 0 for no limit.") },
            { "领袖|最小人数", ("leaderMinPlayers", "Min players the Leader is assigned to. When player count is insufficient, this class is filled first. Default 0 (not forced).") },
            { "领袖|抽取权重", ("leaderWeight", "Weight for the Leader being picked during random assignment.") },
            { "领袖|号召-触发间隔", ("callIntervalSeconds", "Leader Call: auto-trigger interval (seconds), default 180 = 3 minutes. Each trigger grants extra stamina and restores hunger and injury to everyone within radius (including the Leader).") },
            { "领袖|号召-作用半径", ("callRadius", "Leader Call: radius (meters).") },
            { "领袖|号召-额外体力", ("callExtraStamina", "Leader Call: extra stamina (0.25 = 25).") },
            { "领袖|号召-恢复饥饿", ("callRestoreHunger", "Leader Call: hunger restored (0.1 = 10 points).") },
            { "领袖|号召-恢复损伤", ("callRestoreInjury", "Leader Call: injury restored to everyone within radius (including the Leader) each trigger (0.05 = 5 points). Set to 0 to disable.") },
            { "领袖|号召-困倦间隔", ("callDrowsyIntervalSeconds", "Leader Call - Awaken: separately timed drowsy-clearing interval (seconds), default 60 = 1 minute. Independent of 'callIntervalSeconds' above (stamina/hunger/injury every 3 minutes, drowsy every 1 minute).") },
            { "领袖|号召-困倦半径", ("callDrowsyRadius", "Leader Call - Awaken: radius (meters), default 20.") },
            { "领袖|号召-清除困倦", ("callClearDrowsy", "Leader Call - Awaken: drowsy cleared each time for everyone within radius (including the Leader) (0.30 = 30 points).") },
            { "领袖|宿命-初始诅咒", ("fateInitialCurse", "Fate: initial curse at the start (0.20 = 20 points).") },
            { "领袖|宿命-初始石化", ("fateInitialPetrify", "Fate: initial petrify at the start (0.20 = 20 points).") },
            { "领袖|宿命-初始额外体力", ("fateInitialExtraStamina", "Fate: initial extra stamina at the start (0.30 = 30 points).") },
            { "领袖|圣洁-每死亡者诅咒", ("holyCursePerDeath", "Holy: curse added to the Leader per 1 death when using the ancient statue (0.05 = 5 points).") },
            { "领袖|圣洁-每死亡者石化", ("holyPetrifyPerDeath", "Holy: petrify added to the Leader per 1 death when using the ancient statue (0.10 = 10 points).") },
            { "领袖|圣洁-每存活者消除诅咒", ("holyClearCursePerSurvivor", "Holy: curse cleared from the Leader per 1 survivor when using the ancient statue (0.025 = 2.5 points). Whether the survivor count includes the Leader is set by 'holySurvivorCountIncludesLeader' below. Note: the game status minimum step is 0.025 (STATUS_INCREMENT); values below it have no effect, so 0.025 (= 2.5 points displayed) is the smallest effective change the engine allows.") },
            { "领袖|圣洁-存活计数含领袖", ("holySurvivorCountIncludesLeader", "Holy: when computing 'Leader clears curse per 1 survivor', whether the survivor count includes the Leader. false (default) = excludes the Leader; true = includes the Leader (i.e. the Leader clears one extra share while alive).") },
            { "领袖|士气-诅咒", ("moraleCurse", "Morale: curse applied to each living player when the Leader dies (0.10 = 10 points); removed in equal amount when the Leader revives.") },
            { "领袖|士气-额外体力", ("moraleExtraStamina", "Morale: extra stamina applied to each living player when the Leader dies (0.30 = 30 points).") },
            { "领袖|士气-石化", ("moralePetrify", "Morale: petrify applied to each living player when the Leader dies (0.10 = 10 points); removed in equal amount when the Leader revives. Additionally, when the Leader dies, living players also get a sprint boost lasting about 10 seconds (energy drink effect).") },
            { "领袖|神启-额外神秘物品", ("revelationExtraMysticalItem", "Revelation: number of extra mystical items granted to the Leader when using the ancient statue while everyone is alive. They are placed directly into the Leader's 3 empty item slots first; if all 3 slots are full they are spawned near the campfire and pinned (they will not roll away). Set to 0 to disable.") },
            { "领袖|神启-物品池", ("revelationItemPool", "Revelation: whitelist item pool for the extra mystical items (comma-separated prefab names; drawn uniformly at random from the list). By default it contains only genuine mystical items; leaving it empty falls back to 'filter by the vanilla Mystical tag', which also counts unimplemented items (e.g. ClimbingChalk); leaving it empty is not recommended.") },
            { "领袖|复活继承-石化上限", ("reviveInheritPetrifyMax", "After revival the Leader inherits the petrify value at the moment of death, but inherits at most up to this value (0~100). Example: petrify 100 at death -> petrify = 90 after revival; petrify 20 at death -> petrify = 20 after revival. This cap prevents 'die at full petrify -> revived at full petrify -> infinite death loop'.") },
            { "后勤|启用职业", ("logisticianEnabled", "Whether to enable the Logistician class.") },
            { "后勤|最大人数", ("logisticianMaxPlayers", "Max players the Logistician can be assigned to. Set to 0 for no limit.") },
            { "后勤|最小人数", ("logisticianMinPlayers", "Min players the Logistician is assigned to. When player count is insufficient, this class is filled first.") },
            { "后勤|抽取权重", ("logisticianWeight", "Weight for the Logistician being picked during random assignment.") },
            { "后勤|空投-触发间隔", ("airdropIntervalSeconds", "Emergency Airdrop: auto-trigger interval (seconds), default 90 = 1.5 minutes.") },
            { "后勤|空投-每次数量", ("airdropItemCount", "Emergency Airdrop: number of items granted each time.") },
            { "后勤|空投-物品池", ("airdropItemPool", "Emergency Airdrop: list of prefab names of droppable items (comma-separated). Empty means use all non-disabled items. Keep names containing spaces as-is (e.g. Energy Drink).") },
            { "后勤|空投-物品黑名单", ("airdropItemBlacklist", "Emergency Airdrop: item blacklist (comma-separated), takes priority over the item pool. By default it excludes 5 Scout charms: Scout's Grit/Enterprise/Hospitality/Ambition/Glory.") },
            { "后勤|备战充分-初始背包数", ("fullyPreparedInitialBackpackCount", "Fully Prepared: number of backpack-type items granted directly at the start of the game. Each item picks between 'Backpack' and 'Jetpack' using the two weights below.") },
            { "后勤|备战充分-背包权重", ("fullyPreparedBackpackWeight", "Fully Prepared: weight for granted items being 'Backpack'.") },
            { "后勤|备战充分-喷气背包权重", ("fullyPreparedJetpackWeight", "Fully Prepared: weight for granted items being 'Jetpack'. Both this and 'fullyPreparedBackpackWeight' default to 5, i.e. 50% chance each.") },
            { "后勤|积损-初始诅咒", ("accumulatedLossInitialCurse", "Accumulated Loss: initial curse at the start (0.10 = 10 points).") },
            { "后勤|积损-初始石化", ("accumulatedLossInitialPetrify", "Accumulated Loss: initial petrify at the start (0.70 = 70 points).") },
            { "后勤|复活继承-石化值", ("reviveInheritPetrifyValue", "The Logistician no longer inherits the petrify value at the moment of death; instead, on each revival petrify is 'set' to this fixed value (0~100). Example: petrify 100 at death -> petrify = 70 after revival (instead of 25 + 70 = 95, which would cause an immediate second petrify death).") },
            { "医生|启用职业", ("doctorEnabled", "Whether to enable the Doctor class.") },
            { "医生|最大人数", ("doctorMaxPlayers", "Max players the Doctor can be assigned to. Set to 0 for no limit.") },
            { "医生|最小人数", ("doctorMinPlayers", "Min players the Doctor is assigned to. When player count is insufficient, this class is filled first.") },
            { "医生|抽取权重", ("doctorWeight", "Weight for the Doctor being picked during random assignment.") },
            { "医生|背包物品数", ("portableMedkitBackpackItemCount", "Portable Medkit: how many items are loaded into the backpack equipped directly on that player each time a new level starts (backpack capacity 4). Items are drawn independently and randomly by weight from the item pool below; duplicates are allowed.") },
            { "医生|物品权重-绷带", ("itemWeightBandages", "Item pool weight: Bandages.") },
            { "医生|物品权重-药用根茎", ("itemWeightMedicinalRoot", "Item pool weight: Medicinal Root MedicinalRoot.") },
            { "医生|物品权重-医疗箱", ("itemWeightFirstAidKit", "Item pool weight: First Aid Kit FirstAidKit.") },
            { "医生|物品权重-万灵药", ("itemWeightCureAll", "Item pool weight: Cure-All.") },
            { "医生|物品权重-灵药菇", ("itemWeightHealingPuffShroom", "Item pool weight: Healing Puff Shroom HealingPuffShroom.") },
            { "医生|毒理学-触发间隔", ("toxicologyIntervalSeconds", "Toxicology (formerly 'Toxic Familiarity'): trigger interval (seconds).") },
            { "医生|毒理学-作用半径", ("toxicologyRadius", "Toxicology (formerly 'Toxic Familiarity'): radius (meters).") },
            { "医生|毒理学-队友削减量", ("toxicologyTeammateReduction", "Toxicology (formerly 'Toxic Familiarity'): poison/spores reduced on teammates (0.025 = 2.5 points).") },
            { "医生|毒理学-自身倍率", ("toxicologySelfMultiplier", "Toxicology (formerly 'Toxic Familiarity'): reduction multiplier for self (1 = same as teammates).") },
            { "医生|护理学-触发间隔", ("nursingIntervalSeconds", "Nursing: how many seconds between healing injury for all players within radius (seconds), default 8.") },
            { "医生|护理学-作用半径", ("nursingRadius", "Nursing: radius (meters), default 5.") },
            { "医生|护理学-队友削减量", ("nursingTeammateReduction", "Nursing: injury reduced (healed) on teammates within radius (0.025 = 2.5 points).") },
            { "医生|护理学-自身倍率", ("nursingSelfMultiplier", "Nursing: reduction (healing) multiplier for the Doctor themself (1 = same as teammates).") },
            { "医生|共情-自身损伤", ("empathySelfInjury", "Empathy: injury the Doctor takes when a teammate truly dies (0.10 = 10 points). Note: only 'death' triggers it; a teammate being downed and awaiting rescue does not trigger it.") },
            { "医生|共情-冷却", ("empathyCooldown", "Empathy: cooldown time (seconds) after the Doctor takes one empathy injury. During the cooldown, even if another teammate dies, the Doctor will not take empathy injury again; this prevents 'multiple deaths at once -> Doctor repeatedly loses injury and dies'. Set to 0 to disable the cooldown.") },
            { "刺客|启用职业", ("enabled", "Whether the Assassin class is enabled. Default true.") },
            { "刺客|最大人数", ("maxPlayers", "Maximum number of players the Assassin can be assigned to. Set to 0 for no limit.") },
            { "刺客|最小人数", ("minPlayers", "Minimum number of players the Assassin must be assigned to. If too few, this class is filled first.") },
            { "刺客|抽取权重", ("weight", "Weight of the Assassin when randomly assigning classes. Default 5.") },
            { "刺客|刺杀-初始匕首数", ("assassinationInitialDaggerCount", "Assassination: number of RitualDagger placed directly into the player's 3 item slots at the start (default 1).") },
            { "刺客|刺杀-初始吹箭筒数", ("assassinationInitialDartCount", "Assassination: number of HealingDart Variant placed directly into the player's 3 item slots at the start (default 1).") },
            { "刺客|刺杀-拾取变匕首概率", ("assassinationPickupToDaggerChance", "Assassination: chance that any item the Assassin picks up from the world is replaced with RitualDagger / HealingDart Variant (0.10 = 10%). On a hit, one of the two weights (assassinationToDaggerWeight / assassinationToDartWeight) is picked at random as the replacement target. Set to 0 to disable (picked items stay unchanged). Host-only install is enough; clients need zero install.") },
            { "刺客|刺杀-变匕首权重", ("assassinationToDaggerWeight", "Assassination: weight of becoming RitualDagger after the pickup-replacement chance hits. Default 1.") },
            { "刺客|刺杀-变吹箭筒权重", ("assassinationToDartWeight", "Assassination: weight of becoming HealingDart Variant after the pickup-replacement chance hits. Default 1. When the sum of the two weights is 0, nothing is replaced (the original item is kept).") },
            { "刺客|刺杀-拾取变匕首黑名单", ("assassinationPickupToDaggerBlacklist", "Assassination: blacklist of items (prefab names, comma-separated) that never become RitualDagger / HealingDart Variant when picked up. Default exclusions: HealingDart Variant, Flare, Amulet_Healing, Amulet_SuperJump, Amulet_Clone, Amulet_InfiniteStamina, ScoutsHonor, Mushroom Glow, RitualDagger (to keep the RitualDagger granted by this new class from being replaced again). Names containing spaces must be kept as-is (e.g. HealingDart Variant). Leave empty for no blacklist.") },
            { "刺客|契约-羁绊间隔", ("contractIntervalSeconds", "Contract: how often (in seconds) the 'assassin inside the patron radius' bond is settled. Default 30.") },
            { "刺客|契约-羁绊半径", ("contractRadius", "Contract: distance (in meters) within which the bond triggers. Default 15.") },
            { "刺客|契约-刺客额外体力", ("contractAssassinStamina", "Contract: extra stamina granted to the assassin when the bond triggers (0.075 = 7.5 points). Default 0.075.") },
            { "刺客|契约-委托人减负面", ("contractTargetDebuffReduce", "Contract: how much of each debuff is removed from the patron when the bond triggers (0.05 = 5 points). Default 0.05. Applies to injury / poison / spores / cold / hot / drowsy / cobweb / flytrap (not hunger, curse, petrify). Thorns and arrow cannot be sent by the host, so they are excluded.") },
            { "刺客|契约-死亡诅咒", ("contractDeathCurse", "Contract: curse added to the assassin each time the patron dies (0.10 = 10 points). Default 0.10. Can stack multiple times within a level.") },
            { "刺客|契约-达成额外体力", ("contractClearStamina", "Contract: extra stamina granted on entering a new level when the patron never died during the previous level (1.00 = 100 points); all debuffs except curse and petrify are also cleared. Default 1.00.") },
            { "刺客|藏刃-检测间隔", ("bladeIntervalSeconds", "Hidden Blade: how often (in seconds) the mod checks whether all 3 inventory slots hold weapons (Ritual Dagger / Blowgun). Default 30.") },
            { "刺客|藏刃-加速后清除困倦", ("bladeSprintClearDrowsy", "Hidden Blade: drowsiness cleared when the granted sprint ends (0.25 = 25 points, same as Explorer Hyper-metabolism). Default 0.25.") },
            { "潘多拉|启用职业", ("enabled", "Whether the Pandora class is enabled.") },
            { "潘多拉|最大人数", ("maxPlayers", "Maximum number of players Pandora can be assigned to. Set to 0 for no limit.") },
            { "潘多拉|最小人数", ("minPlayers", "Minimum number of players Pandora must be assigned to. If too few, this class is filled first.") },
            { "潘多拉|抽取权重", ("weight", "Weight of Pandora when randomly assigning classes.") },
            { "潘多拉|潘多拉-触发间隔", ("pandoraIntervalSeconds", "Pandora: how many seconds between each application of Pandora's Box to other players within radius (seconds), default 5. Implemented the same way as the Explorer's Hypermetabolism speed boost: spawn a Pandora's Box and make the target player \"use\" it.") },
            { "潘多拉|潘多拉-作用半径", ("pandoraRadius", "Pandora: effect radius (meters), default 5. Other players within range are given Pandora's Box (excluding yourself).") },
            { "潘多拉|潘多拉-拾取变魔盒概率", ("pandoraPickupToBoxChance", "Pandora: chance that any item this class picks up from the world becomes Pandora's Box (0.5 = 50%). With the remaining probability (1 − this value) the item simply disappears — i.e. \"disappear chance = 1 − this value\", the two are complementary. For example 0.5 = 50% becomes a box / 50% disappears; 0 = 100% disappears; 1 = 100% becomes a box. Items matching \"pandoraPickupBlacklist\" are unaffected. Host-only install is enough; clients need zero install.") },
            { "潘多拉|潘多拉-拾取黑名单启用", ("pandoraPickupBlacklistEnabled", "Pandora: whether to enable the \"pickup blacklist\". When on (default), items in the blacklist do not change or disappear when picked up by Pandora; when off the blacklist has no effect and every picked-up item goes through the \"become box / disappear\" check.") },
            { "潘多拉|潘多拉-拾取黑名单", ("pandoraPickupBlacklist", "Pandora: blacklist of items (prefab names, comma-separated) that are \"not affected by the Pandora effect\" when picked up. Default exclusions: PandorasBox, Flare, Amulet_Healing, Amulet_SuperJump, Amulet_Clone, Amulet_InfiniteStamina, ScoutsHonor, Mushroom Glow. Names containing spaces must be kept as-is. Leave empty for no blacklist. Only takes effect when \"pandoraPickupBlacklistEnabled\" is true.") },
            { "潘多拉|潘多拉-魔盒含自身", ("pandoraBoxIncludeSelf", "Pandora: whether the \"apply Pandora's Box every N seconds\" above also counts Pandora himself inside the effect range. false (default) = only other players within radius (excluding yourself); true = includes yourself.") },
            { "潘多拉|潘多拉-诅咒间隔", ("pandoraCurseIntervalSeconds", "Pandora: how many seconds between each stack of curse on Pandora himself (seconds), default 30.") },
            { "潘多拉|潘多拉-诅咒量", ("pandoraCurseAmount", "Pandora: amount of curse stacked on yourself each time (0.05 = 5 points). Set to 0 to disable. Note: status uses 0.025 as the minimum quantum, so increments below that value have no effect.") },
            { "死灵法师|启用职业", ("enabled", "Whether the Necromancer class is enabled.") },
            { "死灵法师|最大人数", ("maxPlayers", "Maximum number of players the Necromancer can be assigned to. Set to 0 for no limit.") },
            { "死灵法师|最小人数", ("minPlayers", "Minimum number of players the Necromancer must be assigned to. If too few, this class is filled first.") },
            { "死灵法师|抽取权重", ("weight", "Weight of the Necromancer when randomly assigning classes.") },
            { "死灵法师|骸骨-初始诅咒", ("boneInitialCurse", "Bone: initial curse at the start (0.50 = 50 points).") },
            { "死灵法师|骸骨-每层骸骨之书数", ("boneBookOfBonesPerLevel", "Bone: number of BookOfBones gained each time a new level is entered. Placed into empty slots of the player's 3 item slots first; if the inventory is full it is spawned at the player's feet and can be picked up after landing. Set to 0 to disable.") },
            { "死灵法师|骸骨-魔盒变骸骨之书", ("bonePandoraBoxToBookOfBones", "Bone: whether a PandorasBox picked up by the Necromancer turns directly into BookOfBones. Default true (on).") },
            { "死灵法师|亡灵-每死亡减诅咒", ("undeadCurseDecreasePerDeath", "Undead: curse the Necromancer loses for every 1 player death (0.05 = 5 points).") },
            { "死灵法师|亡灵-每死亡加体力", ("undeadStaminaIncreasePerDeath", "Undead: extra stamina the Necromancer gains for every 1 player death (0.20 = 20 points).") },
            { "死灵法师|亡灵-复活为人类加诅咒", ("undeadCurseIncreasePerHumanRevive", "Undead: curse the Necromancer gains for every 1 player who revives as a human (0.05 = 5 points). Set to 0 to disable.") },
            { "死灵法师|亡灵-复活为骷髅减诅咒", ("undeadCurseDecreasePerSkeletonRevive", "Undead: curse the Necromancer loses for every 1 player who revives as a skeleton (-0.10 = minus 10 points). Set to 0 to disable.") },
            { "死灵法师|亡灵-骷髅体力间隔", ("undeadSkeletonStaminaIntervalSeconds", "Undead: while there is any skeleton player on the field, how many seconds between each extra stamina gain for the Necromancer (seconds). Default 60.") },
            { "死灵法师|亡灵-每骷髅加体力", ("undeadStaminaIncreasePerSkeleton", "Undead: extra stamina the Necromancer gains per skeleton player each time (0.15 = 15 points). Stacks linearly with the number of skeletons on the field.") },
            { "死灵法师|亡灵-骷髅减诅咒间隔", ("undeadSkeletonCurseIntervalSeconds", "Undead: while there is any skeleton player on the field, how many seconds between each curse decrease for the Necromancer (seconds). Default 180 (3 minutes).") },
            { "死灵法师|亡灵-每骷髅减诅咒", ("undeadCurseDecreasePerSkeleton", "Undead: curse the Necromancer loses per skeleton player each time (-0.025 = minus 2.5 points). Stacks linearly with the number of skeletons on the field. Note: status uses 0.025 as the minimum quantum, so increments below that value have no effect.") },
            { "死灵法师|亡灵-光环间隔", ("undeadAuraIntervalSeconds", "Undead: interval (seconds) at which the Necromancer applies the aura effect to players within radius. Default 5. Set to 0 to disable.") },
            { "死灵法师|亡灵-光环半径", ("undeadAuraRadius", "Undead: aura radius (meters), centered on the Necromancer himself (excluding self). Default 15.") },
            { "死灵法师|亡灵-光环人类中毒", ("undeadAuraHumanPoison", "Undead: poison added by each aura tick to human players within radius (0.025 = 2.5 points). Set to 0 to disable.") },
            { "死灵法师|亡灵-光环骷髅体力", ("undeadAuraSkeletonStamina", "Undead: extra stamina added by each aura tick to skeleton players within radius (0.025 = 2.5 points). Set to 0 to disable.") },
            { "死灵法师|亡灵-光环无敌间隔", ("undeadAuraInvincibilityIntervalSeconds", "Undead: how many seconds between applying an invincibility effect (FortifiedMilk) to skeleton players within the aura radius (excluding the Necromancer himself). Default 10. Set to 0 or negative to disable. It counts independently from \"undeadAuraIntervalSeconds\" and is limited by \"undeadAuraRadius\"; human players are unaffected by this entry.") },
            { "死灵法师|亡灵-光环篝火豁免关卡数", ("undeadAuraCampfireSafeLevels", "[Undead Aura] During the first N levels, while the Necromancer is near the current level's campfire, the \"human players gain poison\" part of the aura is disabled. Default 4. Only affects the human poison part; skeleton extra stamina / invincibility are unaffected. Set to 0 to disable this exemption.") },
            { "死灵法师|亡灵-光环篝火豁免半径", ("undeadAuraCampfireSafeRadius", "[Undead Aura] Radius (meters) of the campfire exemption. Default 50. Set to 0 to disable this exemption.") },
            { "M|启用职业", ("enabled", "Whether the M class is enabled.") },
            { "M|最大人数", ("maxPlayers", "Maximum number of players M can be assigned to. Set to 0 for no limit.") },
            { "M|最小人数", ("minPlayers", "Minimum number of players M must be assigned to. If too few, this class is filled first.") },
            { "M|抽取权重", ("weight", "Weight of M when randomly assigning classes.") },
            { "M|享受-倍率", ("enjoyMultiplier", "Enjoy: multiplier for the extra stamina M gains for every 1 point of the following negative statuses (default 1 = equal amount). Covered negative statuses: injury, poison, spores, thorns, burn, frostbite, webbing, arrow, flytrap. For example 1 = taking 5 points of injury grants 5 points of extra stamina; 2 = grants 10 points; set to 0 to disable this effect.") },
            { "M|享受-检测间隔", ("enjoyCheckIntervalSeconds", "Enjoy: how many seconds between each check of your own status (seconds). Default 60. If at the time of the check you have none of the following specific negative statuses, the extra stamina from \"enjoyNoStatusDeduction\" is deducted. Specific negative statuses: injury, poison, spores, thorns, burn, frostbite, webbing, arrow, flytrap. Set to 0 to disable this effect.") },
            { "M|享受-无状态扣除", ("enjoyNoStatusDeduction", "Enjoy: extra stamina deducted when the check above finds \"no specific negative status\" (0.20 = 20 points). Default 20 points. Extra stamina has a lower bound of 0 and will not go negative. Set to 0 to disable this effect.") },
            { "M|耐受-启用", ("toleranceEnabled", "Tolerance: whether the \"Tolerance\" effect is enabled. Default true.") },
            { "M|耐受-间隔", ("toleranceIntervalSeconds", "Tolerance: how many seconds between each reduction of the following specific negative statuses (seconds). Default 10.") },
            { "M|耐受-削减量", ("toleranceReduction", "Tolerance: amount of the specific negative statuses reduced each time (0.05 = 5 points). Default 5 points. Set to 0 to disable. Covers: injury, poison, spores, thorns, burn, frostbite. Note: thorns is a hard exclusion of the vanilla \"status array channel\" and is only actually reduced when M is the host himself (see technical doc §3.9).") },
            { "野人|启用职业", ("enabled", "Whether the Savage class is enabled.") },
            { "野人|最大人数", ("maxPlayers", "Maximum number of players the Savage can be assigned to. Set to 0 for no limit.") },
            { "野人|最小人数", ("minPlayers", "Minimum number of players the Savage must be assigned to. If too few, this class is filled first.") },
            { "野人|抽取权重", ("weight", "Weight of the Savage when randomly assigning classes.") },
            { "野人|自然韧性-触发间隔", ("naturalTenacityIntervalSeconds", "Natural Toughness: how many seconds between each clearing of poison and spores for the Savage (seconds). Default 5.") },
            { "野人|自然韧性-中毒量", ("naturalTenacityPoison", "Natural Toughness: amount of poison cleared each time (0.025 = 2.5 points, the engine's minimum effective step). Set to 0 to disable.") },
            { "野人|自然韧性-孢子量", ("naturalTenacitySpores", "Natural Toughness: amount of spores cleared each time (0.025 = 2.5 points). Set to 0 to disable.") },
            { "野人|野性未泯-损伤", ("wildnessInjury", "Wildness: injury the Savage gains when eating \"packaged food\" or \"cooked food\" (0.05 = 5 points). Judged by game item tags: packaged food = PackagedFood; cooked food = CookedAmount ≥ 1. Natural food (berries, mushrooms, raw ingredients, etc.) does not trigger this unless cooked; set to 0 to disable the effect. (Mushroom Glow, Energy Drink, FortifiedMilk and Lollipop are excluded.)") },
            { "野人|野性未泯-烤熟自然食物触发", ("wildnessCookedNaturalFoodTrigger", "Wildness: whether natural food (berries, mushrooms, etc.) also triggers the HP loss once it is cooked. On (default): triggers as long as the item has been cooked (CookedAmount ≥ 1), matching the original meaning of \"cooked food\". Off: only vanilla \"Gourmand\" type food (with the GourmandRequirement tag) triggers when cooked, and cooked natural food does not trigger (old behaviour).") },
            { "野人|野性未泯-黑名单", ("wildnessBlacklist", "Wildness: eating these items does not trigger the HP loss (prefab names, comma-separated). Default: Mushroom Glow, Energy Drink, FortifiedMilk, Lollipop. Leave empty for no blacklist (in that case only tag checks such as \"natural food\" apply).") },
            { "野人|不拿拿-触发间隔", ("bananaIntervalSeconds", "Banana: how many seconds between each grant of a pink banana to the Savage (seconds). Default 60.") },
            { "野人|不拿拿-物品", ("bananaItem", "Banana: prefab name of the granted item. Default Berrynana Pink = pink banana. If wrong or empty, nothing is granted.") },
            { "野人|不拿拿-数量", ("bananaCount", "Banana: number granted each time. Placed into empty inventory slots first; if the inventory is full it is spawned at your feet. Set to 0 to disable.") },
            { "野人|知识污染-目标物品", ("knowledgePollutionTargetItem", "Knowledge Pollution: the source item that hits is replaced directly with this item (enter the prefab name). Default FireWood = stick.") },
            { "野人|知识污染-来源物品", ("knowledgePollutionSourceItems", "Knowledge Pollution: prefab names of the source items that get replaced with the \"target item\", comma-separated. Default: ClimbingSpike, RopeShooter, ChainShooter, RescueHook, AntiZooka.") },
            { "童军|启用职业", ("enabled", "Whether the Scout class is enabled. Default true. Scout's \"Luggage\" starts with a \"Fannypack (containing 2 random items)\"; when alone, \"Collective\" is a pure penalty and only turns into a benefit when other players, or other Scouts/Leaders, are nearby.") },
            { "童军|最大人数", ("maxPlayers", "Maximum number of players the Scout can be assigned to. Set to 0 for no limit. Default 4. Note: the tier-2/3 bonuses require other players, or other Scouts/Leaders, within the radius.") },
            { "童军|最小人数", ("minPlayers", "Minimum number of players the Scout must be assigned to. If too few, this class is filled first. Default 0 (not enforced).") },
            { "童军|抽取权重", ("weight", "Weight of the Scout when randomly assigning classes.") },
            { "童军|行李-启用", ("luggageEnabled", "\"Luggage\": whether enabled. Default true.") },
            { "童军|行李-背包", ("luggageBackpack", "\"Luggage\": prefab name of the backpack equipped directly on the Scout at the start. Default Fannypack = funny backpack. If wrong or empty, it falls back to the default Backpack.") },
            { "童军|行李-物品数", ("luggageItemCount", "\"Luggage\": number of random items placed in the backpack (non-repeating). Default 2. Setting 0 gives only an empty backpack.") },
            { "童军|行李-物品池", ("luggageItemPool", "\"Luggage\": candidate pool of random items in the backpack (prefab names, comma-separated, 33 entries in total). Corresponds to: ScoutCookies / Lollipop / Airplane Food / Glizzy / Marshmallow / TrailMix / Granola Bar / Winterberry Yellow / Apple Berry Red / Berrynana Yellow / NestEgg_Raven / Energy Drink / Sports Drink / RopeSpool / FortifiedMilk / Bandages / FirstAidKit / Balloon / BalloonBunch / Glider / Parachute / Parasol / Flare / Lantern / Pirate Compass / Binoculars / Basketball / Compass / Frisbee / Torch / Stone / Passport / BingBong. ⚠ The prefab names for \"Glider / Flare\" could not be confirmed from the available decompiled material, so Glider / Flare are used for now; if they fail to spawn in testing (the log will say the name was not found), replace these two with the real prefab names.") },
            { "童军|集体-半径", ("collectiveRadius", "\"Collective\": radius (meters) for judging \"other players / Scouts or Leaders nearby\". Default 25.") },
            { "童军|集体-独自间隔", ("collectiveAloneIntervalSeconds", "\"Collective·Alone\": when there are no other players within the radius, how many seconds between each stack of injury and hunger on the Scout (seconds). Default 20.") },
            { "童军|集体-独自损伤", ("collectiveAloneInjury", "\"Collective·Alone\": injury added each time (0.025 = 2.5 points). Set to 0 to disable this entry.") },
            { "童军|集体-独自饥饿", ("collectiveAloneHunger", "\"Collective·Alone\": hunger added each time (0.025 = 2.5 points). Set to 0 to disable this entry.") },
            { "童军|集体-同伴损伤间隔", ("collectiveCompanionInjuryIntervalSeconds", "\"Collective·Companion\": when there are other players (but none of them Scouts or Leaders) within the radius, how many seconds between each injury reduction (seconds). Default 20.") },
            { "童军|集体-同伴减损伤", ("collectiveCompanionInjuryReduction", "\"Collective·Companion\": injury reduced each time (0.025 = 2.5 points). Set to 0 to disable this entry.") },
            { "童军|集体-同伴饥饿间隔", ("collectiveCompanionHungerIntervalSeconds", "\"Collective·Companion\": how many seconds between each hunger reduction (seconds). Default 50.") },
            { "童军|集体-同伴减饥饿", ("collectiveCompanionHungerReduction", "\"Collective·Companion\": hunger reduced each time (0.025 = 2.5 points). Set to 0 to disable this entry.") },
            { "童军|集体-童军损伤间隔", ("collectiveScoutInjuryIntervalSeconds", "\"Collective·Scout/Leader\": when there are other Scouts or Leaders within the radius, how many seconds between each injury reduction (seconds). Default 15.") },
            { "童军|集体-童军减损伤", ("collectiveScoutInjuryReduction", "\"Collective·Scout/Leader\": injury reduced each time (0.025 = 2.5 points). Set to 0 to disable this entry.") },
            { "童军|集体-童军饥饿间隔", ("collectiveScoutHungerIntervalSeconds", "\"Collective·Scout/Leader\": how many seconds between each hunger reduction (seconds). Default 30.") },
            { "童军|集体-童军减饥饿", ("collectiveScoutHungerReduction", "\"Collective·Scout/Leader\": hunger reduced each time (0.025 = 2.5 points). Set to 0 to disable this entry.") },
            { "童军|集体-童军额外体力", ("collectiveScoutExtraStamina", "\"Collective·Scout/Leader\": extra stamina gained together with the hunger settlement (0.05 = 5 points). Default 0.05. Set to 0 to disable.") },
            { "童军|开箱-饥饿", ("crateOpeningHunger", "[Crate Opening] Hunger reduced each time you open a luggage (0.05 = 5 points). Default 0.05. Only counts player-initiated crate openings (including trapped luggage); non-luggage objects such as respawn chests do not trigger. Set to 0 to disable.") },
            { "童军|开箱-损伤", ("crateOpeningInjury", "[Crate Opening] Injury reduced each time you open a luggage (0.05 = 5 points). Default 0.05. Set to 0 to disable.") },
            { "旗手|启用职业", ("enabled", "Whether the Standard Bearer class is enabled.") },
            { "旗手|最大人数", ("maxPlayers", "Maximum number of players the Standard Bearer can be assigned to. Set to 0 for no limit.") },
            { "旗手|最小人数", ("minPlayers", "Minimum number of players the Standard Bearer must be assigned to. If too few, this class is filled first.") },
            { "旗手|抽取权重", ("weight", "Weight of the Standard Bearer when randomly assigning classes.") },
            { "旗手|执旗-每层旗标数", ("flagCountPerLevel", "Flag: number of Flag_Plantable_Checkpoint gained each time a new level is entered. Placed into empty slots of the player's 3 item slots first; if the inventory is full it is spawned at the player's feet and can be picked up after landing. Set to 0 to disable.") },
            { "旗手|执旗-触发延迟", ("flagTriggerDelay", "Flag: how many seconds after planting a flag before the effect is applied (seconds). Default 3.") },
            { "旗手|执旗-效果数量下限", ("flagEffectCountMin", "Flag: minimum number of random effects each living player gains per flag planted (1~3). Default 1.") },
            { "旗手|执旗-效果数量上限", ("flagEffectCountMax", "Flag: maximum number of random effects each living player gains per flag planted (1~3). Default 3. The three effects (infinite stamina / speed boost / invincibility) can stack at the same time. If the minimum or maximum is 0 it is forced into the 1~3 range.") },
            { "旗手|执旗-无限体力权重", ("flagInfiniteStaminaWeight", "Flag: weight of the random effect \"infinite stamina (Lollipop)\". Set to 0 to exclude this effect from the draw. Note: after Lollipop's infinite stamina ends, drowsy is stacked \"continuously\" via the vanilla Affliction_AdjustDrowsyOverTime (measured at about 32.5 points); on the client this drowsy can never fade naturally because the continuous stacking keeps refreshing LastAddedStatus, so the host clears it after this effect ends (see \"flagInfiniteStaminaClearDrowsy\").") },
            { "旗手|执旗-加速权重", ("flagSpeedBoostWeight", "Flag: weight of the random effect \"speed boost (Energy Drink)\". Set to 0 to exclude this effect from the draw.") },
            { "旗手|执旗-无敌权重", ("flagInvincibilityWeight", "Flag: weight of the random effect \"invincibility (FortifiedMilk)\". Set to 0 to exclude this effect from the draw.") },
            { "旗手|执旗-加速-清除困倦", ("flagSpeedBoostClearDrowsy", "Flag: after Energy Drink's speed boost ends and the player is given drowsy, the amount of drowsy the host sends to offset it (0.25 = 25 points). Same idea as the Explorer's \"hypermetabolismClearDrowsyAfterSprint\": the boost duration is decided by Energy Drink itself (about 10 seconds) and the host cannot rewrite it. Set to 0 to disable the clearing.") },
            { "旗手|执旗-无限体力-清除困倦", ("flagInfiniteStaminaClearDrowsy", "Flag: after Lollipop's infinite stamina ends and its follow-up \"continuous drowsy stacking\" affliction also ends, the amount of drowsy the host sends to offset it (0.35 = 35 points, covering the measured about 32.5 points). Rationale: this \"continuous stacking\" adjusts drowsy every frame on the client and refreshes LastAddedStatus(Drowsy), so drowsy never meets the natural-fade condition (it shows as \"drowsy value stays unchanged\"); and it only starts stacking after infinite stamina ends, so it must be cleared only after it ends. The host determines the timing by observing this affliction (DrowsyOverTime) change from present to absent. Set to 0 to disable the clearing.") },
            { "旗手|执旗-净化半径", ("flagPurifyRadius", "Flag: radius (meters) within which planting a flag \"immediately\" clears all negative statuses from all players. Default 15. The negative statuses cleared are \"injury / hunger / cold / poison / drowsy / overheating / spores / webbing / flytrap\", and do not include curse or petrify. Set to 0 to disable purification. (Crab / weight / thorns / arrow are uncleansable, consistent with vanilla, as they fall under the game's original \"unhealable\" rule.)") },
            { "旗手|执旗-净化含自身", ("flagPurifyIncludeSelf", "Flag: whether purification also affects the flag planter himself. Default true (includes self).") },
            { "旗手|执旗-插旗石化", ("flagPlantPetrify", "Flag: the extra petrify applied to the Standard Bearer \"himself\" when a flag is planted and purification runs (0.20 = 20 points). Default 0.20. This petrify is the cost of the purification effect and is not cleared by the same purification round (purification already excludes curse and petrify). Set to 0 to disable.") },
            { "舞王|启用职业", ("enabled", "Whether the Dancer class is enabled.") },
            { "舞王|最大人数", ("maxPlayers", "Maximum number of players the Dancer is assigned to. Set to 0 for no limit.") },
            { "舞王|最小人数", ("minPlayers", "Minimum number of players the Dancer is assigned to. When there are too few players, this class is prioritized to fill up.") },
            { "舞王|抽取权重", ("weight", "Weight for the Dancer to be drawn during random assignment.") },
            { "舞王|舞动青春-半径", ("danceYouthRadius", "Dance Youth: radius (meters) for judging \"how close to the Dancer a player must be to count as dancing\". Default 15.") },
            { "舞王|舞动青春-额外体力", ("danceYouthExtraStamina", "Dance Youth: when 1 player within the radius dances, the extra stamina added to both the Dancer and that dancing player (0.025 = 2.5 points). Set to 0 to disable this effect.") },
            { "舞王|舞动青春-检测冷却", ("danceYouthCheckCooldown", "Dance Youth: after one dance is detected, how many seconds that player's further dancing won't trigger this bonus again (seconds). Default 1.") },
            { "舞王|全场欢呼-半径", ("fullCheerRadius", "Full Cheer: when the Dancer itself dances, forces all other living players within this radius (meters) to dance together. Default 15.") },
            { "舞王|狂热舞者-间隔", ("fanaticDancerInterval", "Fanatic Dancer: how many seconds between forcing the Dancer itself to backflip (seconds). Default 120. The backflip is the vanilla emote A_Scout_Emote_BackFlip, and after the flip the player falls down for about 1 second; this action is not \"dancing\" and will not trigger \"Dance Youth\" or \"Full Cheer\". Set to 0 or negative to disable.") },
            { "舞王|跳舞动作名", ("danceActionNames", "Animation names of the dance action (multiple names can be filled separated by commas); the host's \"force dance\" uses the first item in the list. Default A_Scout_Emote_Dance1 (verified to work); in addition, any emote name containing dance (case-insensitive) is also treated as dancing, so in most cases no change is needed. If no action is visible when force-dancing: manually perform a dance emote in game, then search the log for \"舞王·观测到表情\" to find the actual animation name, and fill it here (put it first).") },
            { "待皓|启用职业", ("enabled", "Whether the Daihao class is enabled.") },
            { "待皓|最大人数", ("maxPlayers", "Maximum number of players Daihao is assigned to. Set to 0 for no limit.") },
            { "待皓|最小人数", ("minPlayers", "Minimum number of players Daihao is assigned to. When there are too few players, this class is prioritized to fill up.") },
            { "待皓|抽取权重", ("weight", "Weight for Daihao to be drawn during random assignment.") },
            { "待皓|化身-启用", ("avatarEnabled", "Avatar: whether to replace the Daihao player's outfit with the style specified below for this round. false = don't change the outfit at all. Only applied when the player's class is Daihao; when the player is no longer Daihao (e.g. leaves via class change), their original outfit is restored immediately.") },
            { "待皓|化身-皮肤", ("avatarSkin", "Avatar: skin color ID. Default 0 (Daihao set). -1 = keep the player's original skin.") },
            { "待皓|化身-眼睛", ("avatarEyes", "Avatar: eyes ID. Default 3 (Daihao set). -1 = keep the player's original eyes.") },
            { "待皓|化身-嘴巴", ("avatarMouth", "Avatar: mouth ID. Default 6 (Daihao set). -1 = keep the player's original mouth.") },
            { "待皓|化身-饰品", ("avatarAccessory", "Avatar: accessory ID. Default 8 (Daihao set). -1 = keep the player's original accessory.") },
            { "待皓|化身-服装", ("avatarOutfit", "Avatar: outfit ID. Default 25 (Daihao set). -1 = keep the player's original outfit.") },
            { "待皓|化身-帽子", ("avatarHat", "Avatar: hat ID. Default 25 (Daihao set). -1 = keep the player's original hat.") },
            { "待皓|化身-腰带", ("avatarBelt", "Avatar: belt ID. Default -1 = keep the player's original belt.") },
            { "待皓|化身-奖章", ("avatarBadge", "Avatar: badge ID. Default -1 = keep the player's original badge.") },
            { "待皓|化身-监控时长", ("avatarMonitorDuration", "Avatar: the self-healing monitoring duration (seconds) during which, after applying, it keeps comparing every second and re-sends if overwritten. Default 15. The target player's own client asynchronously reads the Steam outfit after the character is instantiated and broadcasts another copy of the real outfit; if it arrives later than this effect it will overwrite the avatar back (shown as \"not taking effect at the start, only taking effect after leaving and returning to the class\"). So for a period after the player is assigned as Daihao, it checks once per second and self-heals by re-sending; after the window ends it no longer checks. Set to 0 or negative = disable self-healing (apply only once).") },
            { "待皓|喂喂喂-检测间隔", ("helloHelloCheckInterval", "Hello Hello, Can You Hear Me: how many seconds between checks of the Daihao player's voice status (seconds). Default 60. The check is based on the in-game \"actually speaking\" judgement (with a noise threshold; merely having the mic on without speaking doesn't count), and extra stamina is only added if the player is actually speaking at that exact moment. Set to 0 or negative to disable.") },
            { "待皓|喂喂喂-额外体力", ("helloHelloExtraStamina", "Hello Hello, Can You Hear Me: the extra stamina added to that Daihao player when speaking is detected (0.1 = 10 points). Set to 0 to disable this effect.") },
            { "待皓|脚滑-触发间隔", ("slipTriggerInterval", "Slippery Feet: how many seconds between forcing the Daihao player to backflip (seconds). Default 150. The backflip is the vanilla emote A_Scout_Emote_BackFlip, and the player always falls down after the flip (down for about 1 second). Set to 0 or negative to disable.") },
            { "待皓|生产-物品", ("produceItem", "Produce: item prefab name granted periodically. Default NestEgg (a big egg that yields a fried egg Egg when smashed open).") },
            { "待皓|生产-发放间隔", ("produceGrantInterval", "Produce: how many seconds between granting 1 \"Produce-Item\" to each Daihao player (seconds). Default 120. Grants are put into the 3 free inventory slots first; when all three slots are full it spawns at the player's feet (pickable up after landing). Set to 0 or negative to disable granting.") },
            { "待皓|生产-体力间隔", ("produceStaminaInterval", "Produce: when any of the Daihao player's 3 inventory slots contains the \"Produce-Item\", how many seconds between adding extra stamina once (seconds). Default 60. Set to 0 or negative to disable.") },
            { "待皓|生产-额外体力", ("produceExtraStamina", "Produce: the extra stamina added each time a \"Produce-Item\" is detected in the inventory (0.05 = 5 points). Set to 0 to disable.") },
            { "待皓|模因污染-启用", ("memePollutionEnabled", "Meme Pollution: when a Daihao class player exists in this round, other players who eat the \"Meme Pollution-Trigger Item\" will directly change class into Daihao. Default true. To change class, that player must not already be Daihao. Note: this class change bypasses the \"maxPlayers\" limit (otherwise this effect could never trigger once Daihao has reached its limit).") },
            { "待皓|模因污染-触发物品", ("memePollutionTriggerItem", "Meme Pollution: item prefab name that triggers the class change (comma-separated, multiple allowed). Default Egg (fried egg, produced by smashing open the big egg NestEgg). Note: the big egg NestEgg itself is a smashable egg and doesn't go through the eating channel, so the trigger can only be the fried egg Egg it yields.") },
            { "待皓|模因污染-篝火豁免关卡数", ("memePollutionCampfireSafeLevels", "[Meme Pollution] During the first N levels, if the player eating the trigger item is near the current level's campfire, the reclass into Daihao does not happen. Default 4. Only the reclass is blocked; eating and other class effects are unaffected. Set to 0 to disable this exemption.") },
            { "待皓|模因污染-篝火豁免半径", ("memePollutionCampfireSafeRadius", "[Meme Pollution] Radius (meters) of the campfire exemption. Default 30. Set to 0 to disable this exemption.") },
            { "待皓|我们全都是-半径", ("weAreAllRadius", "We Are All: counting radius (meters). Default 50.") },
            { "待皓|我们全都是-触发间隔", ("weAreAllTriggerInterval", "We Are All: how many seconds between settlements (seconds). Default 30. Set to 0 or negative to disable this effect.") },
            { "待皓|我们全都是-减损伤", ("weAreAllInjuryReduction", "We Are All: for each other Daihao besides yourself within the radius, the injury reduced (healed) at this settlement (0.025 = 2.5 points). Default 0.025, i.e. every 30 seconds heal yourself by \"number of other Daihao × 2.5 points\". Set to 0 to disable this effect.") },
            { "圣人|启用职业", ("enabled", "Whether the Saint class is enabled.") },
            { "圣人|最大人数", ("maxPlayers", "Maximum number of players the Saint is assigned to. Set to 0 for no limit.") },
            { "圣人|最小人数", ("minPlayers", "Minimum number of players the Saint is assigned to. When there are too few players, this class is prioritized to fill up.") },
            { "圣人|抽取权重", ("weight", "Weight for the Saint to be drawn during random assignment.") },
            { "圣人|教诲-触发间隔", ("teachingTriggerInterval", "Teaching: how many seconds between applying a bonus to other players within the radius (seconds). Default 10.") },
            { "圣人|教诲-半径", ("teachingRadius", "Teaching: effect radius (meters). Default 10. Other players within range are buffed (excluding yourself).") },
            { "圣人|教诲-额外体力", ("teachingExtraStamina", "Teaching: the extra stamina added to each other player within the radius each time (0.025 = 2.5 points). Set to 0 to disable this item.") },
            { "圣人|教诲-困倦", ("teachingDrowsy", "Teaching: the drowsy added to each other player within the radius each time (0.10 = 10 points). Set to 0 to disable this item. Note: statuses use 0.025 as the minimum quantum, so increments below that value have no effect.") },
            { "圣人|完美主义-触发间隔", ("perfectionismTriggerInterval", "Perfectionism: how many seconds between adding extra stamina to the Saint itself (seconds). Default 60.") },
            { "圣人|完美主义-额外体力", ("perfectionismExtraStamina", "Perfectionism: the extra stamina added to the Saint itself each time (1 = 100 points). Set to 0 to disable this item.") },
            { "圣人|完美主义-拾取消失概率", ("perfectionismPickupVanishChance", "Perfectionism: when the Saint picks up an item from the world, the chance that the item directly disappears (1 = 100%). Items matching \"Perfectionism-Pickup Blacklist\" are not affected (they go into the pack as normal). Takes effect only when installed on the host; zero install on clients.") },
            { "圣人|完美主义-拾取黑名单", ("perfectionismPickupBlacklist", "Perfectionism: blacklist of items (prefab names, comma-separated) that are \"not affected by Perfectionism (won't disappear)\" when picked up. Default excluded: Mushroom Glow, Flare, Amulet_Healing, Amulet_SuperJump, Amulet_Clone, Amulet_InfiniteStamina, ScoutsHonor. Names containing spaces must be kept as-is. Leave blank to set no blacklist.") },
            { "圣人|辟谷养生-饥饿", ("fastingHunger", "Fasting: the hunger cleared for the Saint each time a new level is entered (1 = 100 points, i.e. empties hunger). This value is positive, meaning the amount of hunger to \"subtract\"; set to 0 to disable this item.") },
            { "圣人|辟谷养生-无敌", ("fastingInvincible", "Fasting: besides clearing hunger, whether an invincibility effect is additionally applied to the Saint each time a new level is entered (FortifiedMilk). Default true. Only settled when \"Fasting-Hunger\" > 0.") },
            { "圣人|超然物外-启用", ("detachmentEnabled", "Detachment: whether the Saint is immune to the following negative effects imposed by other classes. Default true. Immunity scope: (1) Pandora's Child · Pandora (won't be afflicted with Pandora's Box while within Pandora's range); (2) Necromancer · Undead · Aura (as a human player won't gain injury from the aura; the skeleton form's stamina bonus is unaffected); (3) Dancer · Full Cheer (won't be forced to dance along when the Dancer dances).") },
            { "圣人|跌落神坛-检测间隔", ("fallenFromAltarCheckInterval", "Fall from the Altar: how many seconds between checks of whether the Saint itself has taken injury (seconds). Default 1.") },
            { "圣人|跌落神坛-损伤", ("fallenFromAltarInjury", "Fall from the Altar: when the Saint itself is detected to have increased injury during this interval, the additional injury appended (1 = 100 points). This effect is extremely lethal and interacts with the injury it appends itself; set to 0 to disable.") },
            { "法师|启用职业", ("enabled", "Whether the Mage class is enabled.") },
            { "法师|最大人数", ("maxPlayers", "Maximum number of players the Mage is assigned to. Set to 0 for no limit.") },
            { "法师|最小人数", ("minPlayers", "Minimum number of players the Mage is assigned to. When there are too few players, this class is prioritized to fill up.") },
            { "法师|抽取权重", ("weight", "Weight for the Mage to be drawn during random assignment.") },
            { "法师|卷轴-发放间隔", ("scrollGrantInterval", "Magic Scroll: how many seconds between granting 1 scroll to each Mage (seconds). Default 150 (2.5 minutes). Grants are put into the 3 free inventory slots first; when all three slots are full it spawns at the mage's feet (pickable up after landing). Set to 0 or negative to disable granting.") },
            { "法师|卷轴-物品", ("scrollItem", "Magic Scroll: item prefab name for the scroll. Default GuidebookPageScroll Variant (a scroll that turns into a tutorial page after use).") },
            { "法师|卷轴-延迟", ("scrollDelay", "Magic Scroll: in human form, how many seconds after opening the scroll before the random effect triggers (seconds). Default 3.") },
            { "法师|卷轴-人类石化", ("scrollHumanPetrify", "Magic Scroll: the petrify added to the Mage itself each time a scroll is opened in human form (0.05 = 5 points). Set to 0 to disable.") },
            { "法师|卷轴-骷髅诅咒", ("scrollSkeletonCurse", "Black Magic: the curse added to the Mage itself each time a scroll is opened in skeleton form (0.025 = 2.5 points). Set to 0 to disable.") },
            { "法师|卷轴-连锁概率", ("scrollChainChance", "Black Magic: after triggering 1 effect, the chance to trigger the next effect again (0~1). Default 0.30 (30%). After each chain trigger, this chance is re-rolled to decide whether to continue; set to 0 to trigger only 1 effect at a time.") },
            { "法师|卷轴-连锁间隔", ("scrollChainInterval", "Black Magic: when chain-triggering, the delay of the next effect relative to the previous one (seconds). Default 1. Used to avoid triggering too many effects at once and to reduce instantaneous performance cost. Set to 0 to settle continuously almost immediately (about the next frame).") },
            { "法师|强化-半径", ("enhanceRadius", "[Enhance] effect radius (meters), including yourself. Default 15.") },
            { "法师|激化-半径", ("intensifyRadius", "[Intensify] effect radius (meters), including yourself. Default 15.") },
            { "法师|固化-半径", ("solidifyRadius", "[Solidify] effect radius (meters), including yourself. Default 15.") },
            { "法师|点化-半径", ("enlightenRadius", "[Enlighten] effect radius (meters). Default 10. Excludes yourself.") },
            { "法师|点化-额外体力", ("enlightenExtraStamina", "[Enlighten] the extra stamina added to each player within the radius each time (0.5 = 50 points). Set to 0 to disable this item.") },
            { "法师|净化-半径", ("purifyRadius", "[Purify] effect radius (meters), including yourself. Default 10.") },
            { "法师|净化-时长", ("purifyDuration", "[Purify] duration (seconds). Default 5. During it, negative statuses are reduced by \"Purify-Per Second\" every second.") },
            { "法师|净化-每秒", ("purifyPerSecond", "[Purify] the amount of negative status cleared for each player within the radius per second (0.025 = 2.5 points). Applies to curable negative statuses (injury/hunger/cold/poison/drowsy/hot/spores/web/venus flytrap). Set to 0 to disable.") },
            { "法师|治愈-半径", ("healRadius", "[Heal] effect radius (meters), including yourself. Default 15.") },
            { "法师|治愈-时长", ("healDuration", "[Heal] duration (seconds). Default 10. During it, injury is reduced by \"Heal-Per Second\" every second.") },
            { "法师|治愈-每秒", ("healPerSecond", "[Heal] the amount of injury cleared for each player within the radius per second (0.025 = 2.5 points). Set to 0 to disable.") },
            { "法师|反重-半径", ("antiGravityRadius", "[Anti-Gravity] effect radius (meters), including yourself. Default 20.") },
            { "法师|反重-时长", ("antiGravityDuration", "[Anti-Gravity] duration (seconds). Default 10. During it, 1 anti-gravity field is spawned at the feet every \"Anti-Gravity-Interval\" seconds.") },
            { "法师|反重-间隔", ("antiGravityInterval", "[Anti-Gravity] how many seconds between spawning 1 anti-gravity field at the feet of each player within the radius (seconds). Default 5.") },
            { "法师|反重-预制体", ("antiGravityPrefab", "[Anti-Gravity] prefab name of the anti-gravity field spawned each time. Default AntiSphere (the same prefab as the anti-gravity field spawned by firing the anti-gravity cannon). Leave blank to make this effect fail. Implementation: the prefab's registered in-game name is first looked up and resolved in the scene, and only falls back to this configured name if not found.") },
            { "法师|传送-半径", ("teleportRadius", "[Teleport] selection radius (meters) of the players to be teleported, including yourself. Default 10.") },
            { "法师|传送-最小距离", ("teleportMinDistance", "[Teleport] minimum distance (meters) between the target player and the Mage. Default 50. I.e. teleports players within the radius to a random player \"more than 50 meters away from the Mage\".") },
            { "法师|复活-距离", ("reviveDistance", "[Resurrect]/[Soul Return] when reviving a player, the offset distance (meters) of the revive point relative to the Mage. Default 1.5 (i.e. \"beside yourself\").") },
            { "法师|血祭-半径", ("bloodSacrificeRadius", "[Blood Sacrifice] effect radius (meters). Default 15.") },
            { "法师|血祭-人类损伤", ("bloodSacrificeHumanInjury", "[Blood Sacrifice] the injury added to each human player within the radius (0.10 = 10 points). Set to 0 to disable.") },
            { "法师|血祭-人类体力", ("bloodSacrificeHumanStamina", "[Blood Sacrifice] the extra stamina added to each human player within the radius (0.20 = 20 points). Set to 0 to disable.") },
            { "法师|血祭-自身每人诅咒", ("bloodSacrificeSelfPerPlayerCurse", "[Blood Sacrifice] for each 1 player affected, the curse added to the Mage itself (0.025 = 2.5 points). Set to 0 to disable.") },
            { "法师|血祭-自身每人体力", ("bloodSacrificeSelfPerPlayerStamina", "[Blood Sacrifice] for each 1 player affected, the extra stamina added to the Mage itself (0.25 = 25 points). Set to 0 to disable.") },
            { "法师|献祭-半径", ("sacrificeRadius", "[Sacrifice] effect radius (meters). Default 15.") },
            { "法师|献祭-物品", ("sacrificeItem", "[Sacrifice] item prefab name \"used\" on a random 1 player within the radius. Default Cursed Skull. Implementation: the host spawns the item and hands it to the target player to use via the vanilla feeding channel. Leave blank and this effect only buffs yourself and doesn't affect the target.") },
            { "法师|献祭-自身诅咒", ("sacrificeSelfCurse", "[Sacrifice] the curse added to the Mage itself (0.075 = 7.5 points). Set to 0 to disable.") },
            { "法师|易位-最小距离", ("swapMinDistance", "[Swap] minimum distance (meters) between the target player whose position is swapped and the Mage. Default 50. If no qualifying player exists, gain 1 Quqian Mushroom instead.") },
            { "法师|天灾-存在时长", ("calamityDuration", "[Calamity] tornado existence duration (seconds); destroyed by the host when it expires. Default 5.") },
            { "法师|虫灾-半径", ("insectPlagueRadius", "[Insect Plague] effect radius (meters), including yourself. Default 15.") },
            { "法师|虫灾-生成高度", ("insectPlagueSpawnHeight", "[Insect Plague] the height (meters) at which beetles spawn \"above the head\" of each player. Default 2.5.") },
            { "法师|尸变-半径", ("zombifyRadius", "[Zombify] effect radius (meters), excluding yourself. Default 15.") },
            { "法师|尸变-孢子", ("zombifySpores", "[Zombify] the spores added to a random 1 human player within the radius (1 = 100 points). Set to 0 to disable.") },
            { "法师|尸变-自身诅咒", ("zombifySelfCurse", "[Zombify] the curse added to the Mage itself (0.025 = 2.5 points). Set to 0 to disable.") },
            { "法师|尸变-僵尸距离", ("zombifyZombieDistance", "[Zombify] when there is no qualifying human player within the radius, spawn 1 zombie \"how many meters away\" from the Mage instead. Default 3.") },
            { "法师|还魂-领队距离", ("soulReturnLeaderDistance", "[Soul Return] when there is no dead player to revive, spawn 1 Scout Leader \"how many meters in front of\" the Mage (meters). Default 10.") },
            { "法师|还魂-追击时间", ("soulReturnChaseDuration", "[Soul Return] duration (seconds) for which the Scout Leader is forced to chase the Mage. Default 15; after the timeout the leader stops chasing and leaves on its own (same as the vanilla loudspeaker mechanic).") },
            { "法师|反噬-半径", ("backlashRadius", "[Backlash] effect radius (meters), including yourself. Default 15.") },
            { "法师|反噬-诅咒", ("backlashCurse", "[Backlash] the curse added to each player within the radius (0.05 = 5 points). Set to 0 to disable.") },
            { "法师|反噬-石化", ("backlashPetrify", "[Backlash] the petrify added to each player within the radius (0.10 = 10 points). Set to 0 to disable.") },
            { "法师|权重-强化", ("weightEnhance", "[Enhance] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-激化", ("weightIntensify", "[Intensify] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-固化", ("weightSolidify", "[Solidify] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-点化", ("weightEnlighten", "[Enlighten] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-净化", ("weightPurify", "[Purify] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-治愈", ("weightHeal", "[Heal] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-反重", ("weightAntiGravity", "[Anti-Gravity] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-传送", ("weightTeleport", "[Teleport] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-苏生", ("weightResurrect", "[Resurrect] weight for being randomly drawn. Set to 0 and this effect won't be drawn.") },
            { "法师|权重-血祭", ("weightBloodSacrifice", "[Blood Sacrifice] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-献祭", ("weightSacrifice", "[Sacrifice] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-易位", ("weightSwap", "[Swap] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-天灾", ("weightCalamity", "[Calamity] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-虫灾", ("weightInsectPlague", "[Insect Plague] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-尸变", ("weightZombify", "[Zombify] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-还魂", ("weightSoulReturn", "[Soul Return] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "法师|权重-反噬", ("weightBacklash", "[Backlash] weight for being randomly drawn (black magic pool only). Set to 0 and this effect won't be drawn.") },
            { "挑战者|启用职业", ("enabled", "Whether to enable the Challenger class.") },
            { "挑战者|最大人数", ("maxPlayers", "Maximum number of Challengers assigned in a match. 0 = unlimited. Default 1.") },
            { "挑战者|最小人数", ("minPlayers", "Minimum number of Challengers assigned in a match (used to fill first during random assignment). Default 0.") },
            { "挑战者|抽取权重", ("weight", "Weight for the Challenger to be drawn during random assignment. Default 10.") },
            { "挑战者|极限-初始诅咒", ("limitInitialCurse", "[Extreme] Curse automatically gained at the start (0.60 = 60 points). Default 0.60. Set to 0 to disable.") },
            { "挑战者|极限-初始石化", ("limitInitialPetrify", "[Extreme] Petrify automatically gained at the start (0.70 = 70 points). Default 0.70. Set to 0 to disable.") },
            { "挑战者|极限-复活诅咒", ("limitReviveCurse", "[Extreme] On revive after death, curse is restored to exactly this fixed value (0.60 = 60 points). Default 0.60. Vanilla revive adds +5 points of curse; the host realigns curse to this fixed value after revive (delta is sent). Set to 0 to zero out curse on revive.") },
            { "挑战者|极限-复活石化", ("limitRevivePetrify", "[Extreme] On revive after death, petrify is restored to exactly this fixed value (0.70 = 70 points). Default 0.70. Vanilla revive subtracts 75 points of petrify; the host repeatedly corrects it into place after revive (absolute assignment, idempotent). Set to 0 to stop restoring petrify on revive.") },
            { "挑战者|顶级玩家-黄金抓钩", ("topPlayerGoldenHook", "[Top Player] Number of golden hooks granted at the start (prefab RescueHook_Infinite, the infinite golden rescue claw of hook mode). Default 1. Set to 0 to not grant.") },
            { "挑战者|顶级玩家-滑翔翼", ("topPlayerGlider", "[Top Player] Number of gliders granted at the start (prefab Glider). Default 1. Set to 0 to not grant.") },
            { "挑战者|顶级玩家-免疫潘多拉", ("topPlayerPandoraImmune", "[Top Player] Whether the Challenger is immune to Pandora's class effect: standing within Pandora's range will not apply the Pandora's Box. Default true (refer to Saint's Detached, but only covers Pandora; does not resist undead aura injury / forced follow-dance of the crowd cheer).") },
            { "挑战者|不屑-损伤", ("disdainInjury", "[Disdain] Injury immediately added to self when hooking a player with a hook (golden hook / rescue hook) (0.50 = 50 points). Set to 0 to disable.") },
            { "挑战者|不屑-魔盒消失", ("disdainBoxVanish", "[Disdain] When the Challenger picks up the Pandora's Box (prefab PandorasBox), the item vanishes immediately and does not enter the backpack. Default true. Set to false to disable (then the box can be picked up normally).") },
            { "特级厨师|启用职业", ("enabled", "Whether to enable the MasterChef class.") },
            { "特级厨师|最大人数", ("maxPlayers", "Maximum number of MasterChefs assigned in a match. 0 = unlimited. Default 1.") },
            { "特级厨师|最小人数", ("minPlayers", "Minimum number of MasterChefs assigned in a match (used to fill first during random assignment). Default 0.") },
            { "特级厨师|抽取权重", ("weight", "Weight for the MasterChef to be drawn during random assignment. Default 10.") },
            { "特级厨师|自带厨具-初始数量", ("ownCookwareInitialCount", "[Own Cookware] Initial number of portable stoves granted at the start (prefab PortableStovetopItem). Placed into the 3 inventory slots first; if all are full, spawned at the player's feet. Default 1. Set to 0 to not grant.") },
            { "特级厨师|自带厨具-发放间隔", ("ownCookwareGrantInterval", "[Own Cookware] How many seconds between each extra portable stove granted (default 300 seconds = 5 minutes). Set to 0 or negative to disable.") },
            { "特级厨师|自带厨具-每次数量", ("ownCookwareCount", "[Own Cookware] Number of portable stoves granted per trigger. Default 1.") },
            { "特级厨师|手暖炉-间隔", ("handWarmerInterval", "[Hand Warmer] How many seconds between each settlement of the hot bonus for holding a portable stove (default 1 second). Set to 0 or negative to disable.") },
            { "特级厨师|手暖炉-炎热量", ("handWarmerHot", "[Hand Warmer] Hot gained per settlement (0.025 = 2.5 points). Default 0.025.") },
            { "特级厨师|烹饪-减饥饿", ("cookingHungerReduce", "[Cooking] Hunger reduced on self per item cooked in a match (0.025 = 2.5 points). Default 0.025. Set to 0 to disable.") },
            { "特级厨师|煤气中毒-每N次", ("gasPoisonEveryN", "[Gas Poisoning] Number of items cooked per poison trigger in a match. Default 5. Set to 0 to disable.") },
            { "特级厨师|煤气中毒-中毒量", ("gasPoisonAmount", "[Gas Poisoning] Poison added per trigger (0.10 = 10 points). Default 0.10.") },
            { "特级厨师|破坏大师-触发间隔", ("demolitionMasterInterval", "[Demolition Master] Within each interval of how many seconds, cooking non-food items grants extra stamina at most once (default 60 seconds = 1 minute). That is, multiple non-food cookings within the same minute trigger only once. Set to 0 or negative to disable.") },
            { "特级厨师|破坏大师-额外体力", ("demolitionMasterExtraStamina", "[Demolition Master] Extra stamina gained on trigger (0.10 = 10 points). Default 0.10.") },
            { "炊事员|启用职业", ("enabled", "Whether to enable the Cook class.") },
            { "炊事员|最大人数", ("maxPlayers", "Maximum number of Cooks assigned in a match. 0 = unlimited. Default 1.") },
            { "炊事员|最小人数", ("minPlayers", "Minimum number of Cooks assigned in a match (used to fill first during random assignment). Default 0.") },
            { "炊事员|抽取权重", ("weight", "Weight for the Cook to be drawn during random assignment. Default 10.") },
            { "炊事员|后勤保障-每层数量", ("logisticsPerLevelCount", "[Logistics Support] Number of portable stoves automatically gained on entering each new level (prefab PortableStovetopItem). Placed into the 3 inventory slots first; if all are full, spawned at the player's feet. Default 1. Set to 0 to not grant.") },
            { "炊事员|后勤保障-发放间隔", ("logisticsGrantInterval", "[Logistics Support] How many seconds between each extra portable stove granted (default 180 seconds = 3 minutes). Set to 0 or negative to disable.") },
            { "炊事员|后勤保障-每次数量", ("logisticsCount", "[Logistics Support] Number of portable stoves granted per trigger. Default 1.") },
            { "炊事员|后勤保障-后勤半径", ("logisticsRadius", "[Logistics Support] The random food grant below triggers only when a Logistician is within this many meters of self. Default 30.") },
            { "炊事员|后勤保障-食物间隔", ("logisticsFoodInterval", "[Logistics Support] When a Logistician is within radius, grant 1 random food into self's 3 inventory slots every this many seconds (default 90 seconds). Not granted when all 3 slots are full, and never forced into the main hand (same rule as Logistician's Emergency Airdrop). Set to 0 or negative to disable.") },
            { "炊事员|后勤保障-食物池", ("logisticsFoodPool", "[Logistics Support] Candidate pool of random food (item prefab names separated by English commas). Default 52 entries: 22 normal foods + 18 berries + 12 mushrooms (including poisonous variants such as Mushroom Cluster Poison, Mushroom Lace Poison, Mushroom Normie Poison). Misspelled or unimplemented names are skipped automatically. When left empty, falls back to all items in the database that carry the restore-hunger component Action_RestoreHunger.") },
            { "炊事员|饮食供给-半径", ("foodSupplyRadius", "[Food Supply] Effect radius when cooking a never-cooked food (default 15 meters, including self).") },
            { "炊事员|饮食供给-减饥饿", ("foodSupplyHungerReduce", "[Food Supply] Hunger reduced for each player within radius (0.05 = 5 points). Default 0.05.") },
            { "炊事员|饮食供给-额外体力", ("foodSupplyExtraStamina", "[Food Supply] Extra stamina gained by each player within radius (0.05 = 5 points). Default 0.05.") },
            { "炊事员|食品安全-减饥饿", ("foodSafetyHungerReduce", "[Food Safety] Hunger reduced on self after eating cooked food (0.025 = 2.5 points). Default 0.025.") },
            { "炊事员|食品安全-减损伤", ("foodSafetyInjuryReduce", "[Food Safety] Injury reduced on self after eating cooked food (0.025 = 2.5 points). Default 0.025.") },
            { "炊事员|食品安全-额外体力", ("foodSafetyExtraStamina", "[Food Safety] Extra stamina gained on self after eating cooked food (0.10 = 10 points). Default 0.10.") },
            { "炊事员|创伤应激-损伤", ("traumaInjury", "[Trauma Stress] Injury added on self after eating uncooked food (0.10 = 10 points). Default 0.10. (Except Mushroom Glow, Energy Drink, FortifiedMilk, Lollipop)") },
            { "炊事员|创伤应激-中毒", ("traumaPoison", "[Trauma Stress] Poison added on self after eating uncooked food (0.20 = 20 points). Default 0.20.") },
            { "炊事员|创伤应激-困倦", ("traumaDrowsy", "[Trauma Stress] Drowsy added on self after eating uncooked food (0.30 = 30 points). Default 0.30.") },
            { "炊事员|创伤应激-光环半径", ("traumaAuraRadius", "[Trauma Stress] Radius of continuous detection (default 15 meters).") },
            { "炊事员|创伤应激-间隔", ("traumaInterval", "[Trauma Stress] When a player (including self) within radius has hunger above the threshold, add drowsy to self every this many seconds (default 3 seconds). Set to 0 or negative to disable.") },
            { "炊事员|创伤应激-饥饿阈值", ("traumaHungerThreshold", "[Trauma Stress] Hunger threshold for detection (0.30 = 30 points). Triggers when a player within radius has hunger above this value. Default 0.30.") },
            { "炊事员|创伤应激-困倦量", ("traumaDrowsyAmount", "[Trauma Stress] Drowsy added to self per trigger (0.05 = 5 points). Default 0.05.") },
            { "炊事员|创伤应激-黑名单", ("traumaBlacklist", "[Trauma Stress] Eating these items does NOT trigger injury / poison / drowsy (prefab names, separated by English commas). Default: Mushroom Glow (class-change trigger item), Energy Drink, FortifiedMilk, Lollipop. Empty means no blacklist.") },
            { "和平主义者|启用职业", ("enabled", "Whether to enable the Pacifist class.") },
            { "和平主义者|最大人数", ("maxPlayers", "Maximum number of Pacifists assigned in a match. 0 = unlimited. Default 1.") },
            { "和平主义者|最小人数", ("minPlayers", "Minimum number of Pacifists assigned in a match (used to fill first during random assignment). Default 0.") },
            { "和平主义者|抽取权重", ("weight", "Weight for the Pacifist to be drawn during random assignment. Default 10.") },
            { "和平主义者|和平？-初始诅咒", ("peaceInitialCurse", "[Peace?] Curse automatically gained at the start (0.20 = 20 points). Default 0.20. Set to 0 to disable.") },
            { "和平主义者|和平？-踢中体力", ("peaceKickExtraStamina", "[Peace?] Extra stamina gained when kicking a player (0.05 = 5 points). Default 0.05.") },
            { "和平主义者|和平？-未中扣体力", ("peaceMissDeductStamina", "[Peace?] Extra stamina deducted when a kick misses a player (0.05 = 5 points). Default 0.05.") },
            { "和平主义者|和平？-未中困倦", ("peaceMissDrowsy", "[Peace?] Drowsy added when a kick misses a player (0.20 = 20 points). Default 0.20.") },
            { "和平主义者|和平？-踢人冷却", ("peaceKickCooldown", "[Peace?] Minimum interval (seconds) between two right-click kicks, used for deduplication: after holding right-click, vanilla repeatedly broadcasts start-pulling within about 0.2 seconds, and without throttling a single key press kicks several times. Default 0.7.") },
            { "和平主义者|和平？-踢人距离", ("peaceKickRange", "[Peace?] Judgement distance of the kick (meters): only players within this distance and inside the forward cone count as a hit. Default 1.5 (vanilla kick judgement distance is about 1 meter).") },
            { "和平主义者|和平？-踢人角度", ("peaceKickAngle", "[Peace?] Judgement angle of the kick (degrees, one side): if the angle between the target and the kicker's facing exceeds this value, it is not a hit. Default 60 (vanilla kick is about 45).") },
            { "和平主义者|和平？-击倒时长", ("peaceKnockdownDuration", "[Peace?] Duration (seconds) for a kicked player to enter the downed (ragdoll) state, matching the vanilla kick knockdown duration. Default 1. Set to 0 to only settle stamina and sound without knocking the target down.") },
            { "仓鼠|启用职业", ("enabled", "Whether to enable the Hamster class.") },
            { "仓鼠|最大人数", ("maxPlayers", "Maximum number of Hamsters assigned in a match. 0 = unlimited. Default 1.") },
            { "仓鼠|最小人数", ("minPlayers", "Minimum number of Hamsters assigned in a match (used to fill first during random assignment). Default 0.") },
            { "仓鼠|抽取权重", ("weight", "Weight for the Hamster to be drawn during random assignment. Default 10.") },
            { "仓鼠|我全都要-初始背包", ("wantAllInitialBackpack", "[I Want It All] Number of backpacks equipped for the Hamster at the start. Default 1 (one empty backpack). Same mechanism as the Logistician's Well Prepared: granted idempotently every frame after class assignment; an already-equipped backpack is overwritten. Set to 0 to disable.") },
            { "仓鼠|我全都要-负重阈值", ("wantAllWeightThreshold", "[I Want It All] Minimum self weight required to trigger speed-up (0.50 = 50 points). Weight is computed live by vanilla from backpack + 3 inventory slots + main hand + carried teammate, and written into the state array (index Weight) in quantum steps of 0.025; this mod reads that synced value directly. Default 0.50.") },
            { "仓鼠|我全都要-加速间隔", ("wantAllSpeedInterval", "[I Want It All] Maintains speed-up while weight meets the threshold: re-granted immediately once the effect ends (achieving infinite speed-up); this value is the minimum interval (seconds) between two re-grants. Default 10. Note: the vanilla Energy Drink's speed-up (FasterBoi) does not extend duration when drunk again while active (Affliction_FasterBoi.Stack only takes max(totalTime) and does not reset accumulated timeElapsed), so blind granting at a fixed interval cannot chain it; this mod instead re-grants as soon as the effect ends. This value must be less than the measured duration of the Energy Drink (about 11 seconds) to guarantee no gap. Set to 0 or negative to disable this effect.") },
            { "仓鼠|我全都要-加速清除困倦", ("wantAllSpeedClearDrowsy", "[I Want It All] After the Energy Drink's speed-up ends and the player is given drowsy, the amount of drowsy cancelled by the host (0.25 = 25 points). Same principle as Explorer's High Metabolism - clear drowsy after speed-up. Set to 0 to disable clearing.") },
            { "仓鼠|我全都要-额外体力间隔", ("wantAllExtraStaminaInterval", "[I Want It All] While weight meets the threshold, gain extra stamina every this many seconds (seconds). Default 20. Timed independently from I Want It All - speed interval. Set to 0 or negative to disable.") },
            { "仓鼠|我全都要-额外体力", ("wantAllExtraStamina", "[I Want It All] Extra stamina gained each time while weight meets the threshold (0.05 = 5 points). Default 0.05. Set to 0 to disable.") },
            { "和平主义者|和平-昏迷治疗量", ("peaceDownedHeal", "[Peace!] Debuff reduction applied to a downed (unconscious) player you kick (0.025 = 2.5 points). Default 0.025. Applies to injury / poison / spores / cold / hot / drowsiness / cobweb / flytrap (not hunger, curse, petrify); thorns and arrow cannot be sent by the host. Kicking a downed player no longer knocks them down.") },
            { "和平主义者|和平-连击次数", ("peaceStreakCount", "[Peace!] How many consecutive kicks on the same non-downed player trigger the sprint. Default 3.") },
            { "和平主义者|和平-连击窗口", ("peaceStreakWindow", "[Peace!] Maximum seconds allowed between two kicks of the streak; exceeding it, or kicking someone else, resets the count. Default 10.") },
            { "和平主义者|和平-加速延迟", ("peaceStreakSprintDelay", "[Peace!] Delay (seconds) before the kicked player receives the sprint once the streak is reached. Default 3.") },
            { "仓鼠|清仓-损伤阈值", ("hamsterCleanseThreshold", "[Clear-Out Stop-Loss] Injury taken in one sample that triggers this effect (0.20 = 20 points). Default 0.20. Sampling follows the status poll (0.5 s), so several hits between two polls count as one.") },
            { "仓鼠|清仓-冷却", ("hamsterCleanseCooldown", "[Clear-Out Stop-Loss] Minimum seconds between two triggers. Default 300. Set to 0 for no cooldown (not recommended).") },
            { "仓鼠|清仓-优先食物", ("hamsterCleansePreferFood", "[Clear-Out Stop-Loss] Prefer consuming a food item from the backpack (berry / mushroom / packaged food / cooked / aloe). true = prefer food, otherwise the first non-empty slot; false = always the first non-empty slot. Default true.") },
            { "救火队员|启用职业", ("enabled", "Whether to enable the Firefighter class.") },
            { "救火队员|最大人数", ("maxPlayers", "Maximum number of Firefighters assigned in a match. 0 = unlimited. Default 1.") },
            { "救火队员|最小人数", ("minPlayers", "Minimum number of Firefighters assigned in a match (used to fill first during random assignment). Default 0.") },
            { "救火队员|抽取权重", ("weight", "Weight for the Firefighter to be drawn during random assignment. Default 10.") },
            { "救火队员|温暖臂膀-间隔", ("warmArmInterval", "[Warm Arms] When carrying a player, how many seconds between each healing settlement (seconds). Default 20. Set to 0 or negative to disable.") },
            { "救火队员|温暖臂膀-减负面", ("warmArmDebuffReduce", "[Warm Arms] Each settlement while carrying reduces the carried player's debuffs by this amount (0.025 = 2.5 points). Default 0.025. Applies to injury / poison / spores / cold / hot / drowsiness / cobweb / flytrap (not hunger, curse, petrify); thorns and arrow cannot be sent by the host. Only the carried player is affected; the Firefighter no longer heals himself.") },
            { "救火队员|火线救援-无敌物品", ("frontlineRescueInvincibleItem", "[Frontline Rescue] Prefab name of the invincibility item granted to the Firefighter each time a player enters unconscious (downed, not dead). Default FortifiedMilk = milk gold (vanilla invincibility effect). Placed into an empty inventory slot first; if all 3 slots are full, spawned at the player's feet.") },
            { "救火队员|火线救援-加速清除困倦", ("frontlineRescueSpeedClearDrowsy", "[Frontline Rescue] After the Energy Drink's speed-up ends and the player is given drowsy, the amount of drowsy cancelled by the host (0.25 = 25 points). Same principle as Explorer's High Metabolism - clear drowsy after speed-up. Set to 0 to disable clearing.") },
            { "救火队员|火线救援-延迟", ("frontlineRescueDelay", "[Frontline Rescue] After a player enters unconscious, how many seconds the Firefighter delays before going to rescue (seconds). Default 3. When the time is up, if that unconscious player is still unconscious and the Firefighter is still alive, an invincibility effect is applied to them and the Firefighter is teleported to that unconscious player, waiting to carry them.") },
            { "救火队员|火线救援-额外体力", ("frontlineRescueExtraStamina", "[Frontline Rescue] Extra stamina gained at once when the Firefighter picks up the unconscious player waiting for rescue (0.70 = 70 points). Default 0.70. Set to 0 to disable. Note: vanilla extra stamina has a hard cap (1 − petrify×0.01); the excess is discarded.") },
            { "救火队员|火线救援-减石化", ("frontlineRescuePetrifyReduce", "[Frontline Rescue] Petrify immediately removed from the Firefighter when picking up the rescued player (integer percent, default 5). Set to 0 to disable.") },
            { "救火队员|火线救援-冷却", ("frontlineRescueCooldown", "[Frontline Rescue] Minimum interval (seconds) between two triggers for each Firefighter. Default 10. Registering a rescue task for the Firefighter when a player enters unconscious counts as one trigger; no new rescue tasks are registered during cooldown. Also: this effect cannot trigger while the Firefighter is himself carrying a player. Set to 0 or negative to disable cooldown.") },
            { "救火队员|尽职尽责-石化", ("dedicatedPetrify", "[Dedicated] Each time a human player dies (actually dies; unconscious does not count; skeleton players do not count), the petrify added to each Firefighter (0.10 = 10 points). Default 0.10. Set to 0 to disable. Each player's FIRST death in a run does not trigger this effect (exempt per player).") },
            { "救火队员|尽职尽责-冷却", ("dedicatedCooldown", "[Dedicated] Minimum interval (seconds) between two petrify for each Firefighter. Default 30. Still triggered by every human player death, but each Firefighter settles at most once per cooldown. Set to 0 or negative to disable cooldown.") },
            { "救火队员|尽职尽责-高石化改困倦", ("dedicatedDrowsyInstead", "[Dedicated] When the Firefighter's own petrify is at or above the high-petrify threshold, this punishment adds drowsiness instead of petrify (0.20 = 20 points). Default 0.20.") },
            { "救火队员|尽职尽责-高石化阈值", ("dedicatedDrowsyPetrifyThreshold", "[Dedicated] Own petrify required for the drowsy-instead branch (0.50 = 50 points). Default 0.50.") },
            { "救火队员|精壮体魄-间隔", ("sturdyInterval", "[Sturdy] How often (seconds) the Firefighter reduces his own debuffs. Default 8. Set to 0 or negative to disable.") },
            { "救火队员|精壮体魄-减负面", ("sturdyDebuffReduce", "[Sturdy] Debuff reduction applied to the Firefighter each tick (0.025 = 2.5 points). Default 0.025. Applies to injury / poison / spores / cold / hot / drowsiness / cobweb / flytrap (not hunger, curse, petrify); thorns and arrow cannot be sent by the host.") },
            { "自恋狂|启用职业", ("enabled", "Whether to enable the Narcissist class.") },
            { "自恋狂|最大人数", ("maxPlayers", "Maximum number of Narcissists assigned in a match. 0 = unlimited. Default 1.") },
            { "自恋狂|最小人数", ("minPlayers", "Minimum number of Narcissists assigned in a match (used to fill first during random assignment). Default 0.") },
            { "自恋狂|抽取权重", ("weight", "Weight for the Narcissist to be drawn during random assignment. Default 10.") },
            { "自恋狂|化妆盒-每层数量", ("makeupBoxPerLevelCount", "[Makeup Box] Number of sunscreen sprays automatically gained on entering each new level (default 3). Force-overwrites the player's 3 inventory slots (clears the target slot first, then writes, so it is granted even if the inventory is full). Set to 0 to disable.") },
            { "自恋狂|化妆盒-物品", ("makeupBoxItem", "[Makeup Box] Prefab name of the item granted. Default Sunscreen = sunscreen spray.") },
            { "自恋狂|精致-初始诅咒", ("exquisiteInitialCurse", "[Exquisite] Initial curse carried at the start (0.10 = 10 points). Default 0.10. Set to 0 to disable. Same mechanism as the Leader's Fate and other initial curses (absolute assignment + repeated correction); late joiners are topped up idempotently after reviving into place.") },
            { "自恋狂|精致-额外体力", ("exquisiteExtraStamina", "[Exquisite] Extra stamina gained each time 1 sunscreen spray is used up (0.30 = 30 points). Default 0.30.") },
            { "自恋狂|精致-状态额外体力", ("exquisiteStatusExtraStamina", "[Exquisite] Extra stamina gained each time self gains the sunscreen status (applying the vanilla Sunscreen status via sunscreen spray, including refreshes) (0.20 = 20 points). Default 0.20. Set to 0 to disable.") },
            { "自恋狂|精致-状态额外体力冷却", ("exquisiteStatusExtraStaminaCooldown", "[Exquisite] Cooldown (seconds) for gaining extra stamina each time the sunscreen status is gained. Default 5. The sunscreen status is refreshed repeatedly while it lasts (every refresh triggers a gain), so to prevent high-frequency extra stamina farming, the same player settles only once per cooldown. Set to 0 or negative to disable cooldown (no rate limit).") },
            { "自恋狂|化学中毒-石化", ("chemicalPoisonPetrify", "[Chemical Poisoning] Petrify added each time 1 sunscreen spray is used up (0.10 = 10 points). Default 0.10. Set to 0 to disable.") },
            { "自恋狂|精致-层数上限", ("refinedStackCap", "[Refined] Each finished sunscreen bottle adds +1 stack; cap (default 6). Accumulates across the whole run (not reset per level); death resets to 0.") },
            { "自恋狂|精致-无限体力瓶数", ("refinedInfiniteEveryBottles", "[Refined] Every this many finished bottles grants one infinite stamina (default 3). Counted per level, at most once per level.") },
            { "自恋狂|精致-温暖物品", ("refinedWarmItem", "[Refined] Item fed to the player each time the sunscreen status is gained (same cooldown as the status extra stamina) to grant the vanilla warmth effect. Default Heat Pack. Leave empty to disable.") },
            { "自恋狂|医美-根茎额外体力", ("beautyRootStamina", "[Beauty] Extra stamina when eating MedicinalRoot (0.05 = 5 points). Default 0.05.") },
            { "自恋狂|医美-根茎减石化", ("beautyRootPetrify", "[Beauty] Petrify removed when eating MedicinalRoot (integer percent, default 5).") },
            { "自恋狂|医美-芦荟加速清困倦", ("beautyAloeSprintDrowsy", "[Beauty] Drowsiness cleared when the sprint from eating aloe ends (0.25 = 25 points). Default 0.25.") },
            { "自恋狂|医美-椰子物品", ("beautyCoconutItem", "[Beauty] Prefab name of the 'half coconut'. Default Item_Coconut_half. Change it if the real prefab differs.") },
            { "自恋狂|医美-椰子额外体力", ("beautyCoconutStamina", "[Beauty] Extra stamina when eating a half coconut (0.075 = 7.5 points). Default 0.075.") },
            { "自恋狂|医美-万灵药额外体力", ("beautyCureAllStamina", "[Beauty] Extra stamina when eating Cure-All (0.50 = 50 points). Default 0.50.") },
            { "自恋狂|医美-万灵药减石化", ("beautyCureAllPetrify", "[Beauty] Petrify removed when eating Cure-All (integer percent, default 5).") },
            { "自恋狂|医美-发放延迟", ("beautyDelaySeconds", "[Beauty] Delay (seconds) before the extra stamina is granted, so it does not collide with the vanilla cooked-food bonus in the same frame. Default 0.5.") },
            { "自恋狂|完美妆容-检测间隔", ("makeupInterval", "[Perfect Makeup] How often (seconds) the refined stack count is checked. Default 60.") },
            { "自恋狂|完美妆容-层数要求", ("makeupStackThreshold", "[Perfect Makeup] Refined stacks required to trigger (default 6). Grants one sprint and one invincibility.") },
            { "独狼|启用职业", ("enabled", "Whether to enable the Lone Wolf class.") },
            { "独狼|最大人数", ("maxPlayers", "Maximum number of Lone Wolves assigned in a match. 0 = unlimited. Default 1.") },
            { "独狼|最小人数", ("minPlayers", "Minimum number of Lone Wolves assigned in a match (used to fill first during random assignment). Default 0.") },
            { "独狼|抽取权重", ("weight", "Weight for the Lone Wolf to be drawn during random assignment. Default 10.") },
            { "独狼|独行-间隔", ("soloInterval", "[Lone Road] When there is no other player nearby (no other living player within self's solo radius), gain extra stamina every this many seconds (seconds). Default 30. Set to 0 to disable.") },
            { "独狼|独行-半径", ("soloRadius", "[Lone Road] Distance (meters) for judging no one nearby, centered on the Lone Wolf; being alone means no other player within this radius. Default 50.") },
            { "独狼|独行-额外体力", ("soloExtraStamina", "[Lone Road] Extra stamina gained per solo settlement (0.10 = 10 points). Default 0.10. Set to 0 to disable.") },
            { "独狼|同伴-半径", ("companionRadius", "[Lone Road] Distance (meters) for judging someone nearby, centered on the Lone Wolf; any other player within this radius triggers drowsy. Default 15.") },
            { "独狼|同伴-困倦间隔", ("companionDrowsyInterval", "[Lone Road] When a player is nearby, apply drowsy every this many seconds (seconds). Default 3. Set to 0 to disable.") },
            { "独狼|同伴-困倦", ("companionDrowsy", "[Lone Road] Drowsy applied each time when a player is nearby (0.025 = 2.5 points). Default 0.025. Set to 0 to disable.") },
            { "独狼|独行-层数上限", ("loneWolfStackCap", "[Lone Road] Each solo tick adds +1 stack; cap (default 20).") },
            { "独狼|独行-篝火豁免关卡数", ("loneWolfCampfireSafeLevels", "[Lone Road] Within the first N levels, the whole effect (stamina, stacks and drowsiness) is disabled while within the campfire safe radius. Default 4.") },
            { "独狼|独行-篝火豁免半径", ("loneWolfCampfireSafeRadius", "[Lone Road] Campfire safe radius in meters. Default 30. Set to 0 to disable.") },
            { "独狼|归队-作用半径", ("loneWolfReturnRadius", "[Return] Radius (meters) of other players that receive the buffs when stacks are consumed. Default 20.") },
            { "独狼|归队-每层额外体力", ("loneWolfReturnStaminaPerStack", "[Return] Extra stamina per stack granted to each affected player (0.05 = 5 points). Default 0.05.") },
            { "独狼|归队-减困倦", ("loneWolfReturnDrowsyReduce", "[Return] Drowsiness removed from each affected player (0.30 = 30 points). Default 0.30.") },
            { "独狼|归队-加速层数", ("loneWolfReturnSprintStacks", "[Return] Consuming at least this many stacks also grants affected players one sprint. Default 6.") },
            { "独狼|归队-冷却", ("loneWolfReturnCooldown", "[Return] Minimum seconds between two buff grants. Default 90. During cooldown stacks are still consumed but no buffs are granted.") },
            { "独狼|层数-减伤间隔", ("loneWolfStackHealInterval", "[Lone Wolf] How often (seconds) the stack count is checked for the self-heal. Default 60.") },
            { "独狼|层数-减伤量", ("loneWolfStackHealAmount", "[Lone Wolf] Injury removed when the stack requirement is met (0.025 = 2.5 points). Default 0.025.") },
            { "独狼|层数-减伤层数", ("loneWolfStackHealStacks", "[Lone Wolf] Stacks required for the self-heal. Default 6.") },
            { "炮手|启用职业", ("enabled", "Whether to enable the Gunner class.") },
            { "炮手|最大人数", ("maxPlayers", "Maximum number of Gunners assigned in a match. 0 = unlimited. Default 1.") },
            { "炮手|最小人数", ("minPlayers", "Minimum number of Gunners assigned in a match (used to fill first during random assignment). Default 0.") },
            { "炮手|抽取权重", ("weight", "Weight for the Gunner to be drawn during random assignment. Default 10.") },
            { "炮手|开炮-每层大炮数", ("fireCannonPerLevelCount", "[Fire Cannon] Number of ScoutCannonItem automatically gained on entering each new level (default 1). Placed into an empty inventory slot first; if no slot is free, it is not granted this time and retried in later frames. Set to 0 to disable.") },
            { "炮手|开炮-大炮间隔", ("fireCannonInterval", "[Fire Cannon] Gain one extra ScoutCannonItem every this many seconds (seconds). Default 180 (3 minutes). Set to 0 to disable.") },
            { "炮手|开炮-大炮数", ("fireCannonCount", "[Fire Cannon] Number of ScoutCannonItem gained at each cannon interval (default 1).") },
            { "炮手|炸膛-炸药", ("barrelBurstDynamite", "[Barrel Burst] Number of Dynamite gained each time self takes injury (injury status increased versus the previous round) (default 1). Placed into an empty inventory slot first; if all 3 slots are full, placed into the main hand and forced to be held. Set to 0 to disable.") },
            { "炮手|火力-半径", ("fireSupportRadius", "[Fire Support] A player launched by a scout cannon gains a sprint and balloons when within this distance (meters) of any Gunner. Default 15. Measured from the launched player to the Gunner (not from the cannon). Set to 0 to disable.") },
            { "炮手|火力-气球数", ("fireSupportBalloonCount", "[Fire Support] Number of balloons tied to the launched player on trigger (default 2). Set to 0 to grant only the sprint.") },
            { "炮手|火力-气球清除延迟", ("fireSupportBalloonLifetime", "[Fire Support] Seconds before the host force-removes the tied balloons (default 10). Vanilla balloons already pop after 10 s (TiedBalloon.popTime); a shorter value removes them earlier, a longer value extends that pop time too. Set to 0 to leave removal entirely to the vanilla pop.") },
            { "炮手|火力-加速清除困倦", ("fireSupportSprintDrowsyClear", "[Fire Support] Drowsiness cleared when the sprint ends (0.25 = 25 points). Default 0.25. Set to 0 to disable.") },
            { "乐队成员|启用职业", ("enabled", "Whether to enable the Band class.") },
            { "乐队成员|最大人数", ("maxPlayers", "Maximum number of Band members assigned this run. 0 = unlimited. Default 5.") },
            { "乐队成员|最小人数", ("minPlayers", "Minimum number of Band members assigned this run (used to prioritize filling when randomly assigning). Default 0.") },
            { "乐队成员|抽取权重", ("weight", "Weight of the Band class when randomly assigning. Default 5.") },
            { "乐队成员|乐器-不变权重", ("instrumentKeepWeight", "[Instrument] Weight of keeping the item unchanged when picking up an item (default 50).") },
            { "乐队成员|乐器-小号权重", ("instrumentBugleWeight", "[Instrument] Weight of turning a picked-up item into a Bugle (default 30).") },
            { "乐队成员|乐器-号角权重", ("instrumentHornWeight", "[Instrument] Weight of turning a picked-up item into the Scoutmaster's Bugle (Bugle_Scoutmaster Variant) (default 10).") },
            { "乐队成员|乐器-友谊喇叭权重", ("instrumentFriendshipHornWeight", "[Instrument] Weight of turning a picked-up item into the Friendship Horn (Bugle_Magic) (default 10).") },
            { "乐队成员|乐器-黑名单", ("instrumentBlacklist", "[Instrument] Pickup replacement blacklist (comma-separated prefab names): matching items are never replaced with an instrument. By default excludes Mushroom Glow, the three instruments themselves, the Flare, and the 5 Scout amulets.") },
            { "乐队成员|乐器-检测间隔", ("instrumentCheckInterval", "[Instrument] How often (in seconds) the instruments carried in the 3 inventory slots are scanned. Default 30. Set to 0 to disable.") },
            { "乐队成员|乐器-小号额外体力", ("instrumentBugleExtraStamina", "[Instrument] Extra stamina added for each Bugle carried when detected (0.025 = 2.5 points). Default 0.025.") },
            { "乐队成员|乐器-号角额外体力", ("instrumentHornExtraStamina", "[Instrument] Extra stamina added for each Scoutmaster's Bugle (Bugle_Scoutmaster Variant) carried when detected (0.05 = 5 points). Default 0.05.") },
            { "乐队成员|乐器-友谊喇叭额外体力", ("instrumentFriendshipHornExtraStamina", "[Instrument] Extra stamina added for each Friendship Horn (Bugle_Magic) carried when detected (0.05 = 5 points). Default 0.05.") },
            { "乐队成员|演奏-单次半径", ("performanceSingleRadius", "[Performance] Effect radius (in meters, excluding self) per single blow. Default 15.") },
            { "乐队成员|演奏-单次额外体力", ("performanceSingleExtraStamina", "[Performance] Extra stamina granted to other players within the radius per blow (0.025 = 2.5 points). Default 0.025. Set to 0 to disable.") },
            { "乐队成员|演奏-冷却", ("performanceCooldown", "[Performance] Cooldown / deduplication window (in seconds) for the Bugle's single-blow effect. Default 1. Set to 0 to disable deduplication.") },
            { "乐队成员|演奏-号角自身额外体力", ("performanceHornSelfExtraStamina", "[Performance] Extra stamina added to self when blowing the Scoutmaster's Bugle (Bugle_Scoutmaster Variant) (0.025 = 2.5 points). Default 0.025. Set to 0 to disable.") },
            { "乐队成员|演奏-困倦每当吹响次数", ("performanceDrowsyEveryCount", "[Performance] After how many cumulative blows (Bugle / Horn / Friendship Horn combined) drowsy is applied to self once. Default 4. Set to 0 to disable.") },
            { "乐队成员|演奏-困倦量", ("performanceDrowsyAmount", "[Performance] Drowsy added to self for every performanceDrowsyEveryCount cumulative blows (0.05 = 5 points). Default 0.05.") },
            { "乐队成员|乐队-间隔", ("bandIntervalSeconds", "[Band] How often (in seconds) the effect is settled based on the number of nearby other Band members. Default 30. Set to 0 to disable.") },
            { "乐队成员|乐队-半径", ("bandRadius", "[Band] Distance (in meters) used to scan for nearby other Band members. Default 15.") },
            { "乐队成员|乐队-额外体力", ("bandExtraStamina", "[Band] Extra stamina added per nearby other Band member (0.05 = 5 points). Default 0.05.") },
            { "乐队成员|乐队-清除困倦", ("bandClearDrowsy", "[Band] Drowsy cleared per nearby other Band member (0.30 = 30 points). Default 0.30.") },
            { "乐队成员|乐队-半径加成", ("bandRadiusBonus", "[Band] Meters added to the [Performance] radius per nearby other Band member. Default 5.") },
            { "乐队成员|乐队-半径加成上限", ("bandRadiusBonusCap", "[Band] Cap (in meters) on the [Performance] radius bonus. Default 20.") },
            { "乐队成员|转职-启用", ("transferEnabled", "Whether to enable the [Band] supplementary effect: players who carry an instrument near a Band member for a long time may convert to the Band class.") },
            { "乐队成员|转职-物品", ("transferItems", "[Band] Instrument prefab names (comma-separated) required to trigger the conversion check: the condition is met when at least 1 of the player's 3 inventory slots holds any of them. Default Bugle, the Scoutmaster's Bugle (Bugle_Scoutmaster Variant), the Friendship Horn (Bugle_Magic).") },
            { "乐队成员|转职-半径", ("transferRadius", "[Band] Distance (in meters) used to determine that a Band member is nearby. Default 5.") },
            { "乐队成员|转职-检测间隔", ("transferCheckInterval", "[Band] Check interval (in seconds) for the supplementary effect. Default 30. Set to 0 to disable this effect.") },
            { "乐队成员|转职-连续次数", ("transferStreakCount", "[Band] Number of consecutive successful checks required before entering the chance-based conversion check. Default 2 (i.e. about 2 x transferCheckInterval seconds of consecutive success); no check is performed while the condition is not continuously met, to save performance.") },
            { "乐队成员|转职-概率", ("transferChance", "[Band] Chance (0.10 = 10%) of immediately converting to a Band member, checked once per transferCheckInterval seconds after the condition is met. Default 0.10. This conversion is triggered by the passive effect, costs nothing, is not limited by the conversion count, and bypasses the maxPlayers limit.") },
            { "乐队成员|体弱-初始诅咒", ("frailtyInitialCurse", "[Frailty] Initial curse value at the start of the run (0.20 = 20 points). Default 0.20. Set to 0 to disable. Uses the same mechanism as the Leader's Fate and other initial curses (absolute assignment + repeated correction); late joiners are idempotently topped up after they revive in place.") },
            { "残魂|启用职业", ("enabled", "Whether to enable the Lead Miles Soul class.") },
            { "残魂|最大人数", ("maxPlayers", "Maximum number of Miles Souls assigned this run. 0 = unlimited. Default 1.") },
            { "残魂|最小人数", ("minPlayers", "Minimum number of Miles Souls assigned this run (used to prioritize filling when randomly assigning). Default 0.") },
            { "残魂|抽取权重", ("weight", "Weight of the Miles Soul when randomly assigning. Default 10.") },
            { "残魂|受诅残魂-初始诅咒", ("cursedSoulInitialCurse", "[Cursed Soul] Initial curse value at the start of the run (0.15 = 15 points). Default 0.15. Set to 0 to disable. Uses the same mechanism as the Leader's Fate and other initial curses (absolute assignment + repeated correction); late joiners are idempotently topped up after they revive in place.") },
            { "残魂|受诅残魂-保护启用", ("cursedSoulProtectionEnabled", "[Cursed Soul] Whether curse protection is enabled: other than own class effects and Mage - Magic Scroll - Purify, any reduction of own curse by any means is forcibly restored to the latest recorded value. Default true.") },
            { "残魂|受诅残魂-检测间隔", ("cursedSoulCheckInterval", "[Cursed Soul] How often (in seconds) it checks whether own curse has been externally reduced. Default 1.") },
            { "残魂|受诅残魂-免疫潘多拉", ("cursedSoulImmunePandora", "[Cursed Soul] Whether immune to Pandora's Child's [Pandora] effect (Pandora's box is not applied). Default true. Shares the Pandora entry guard with the Saint's [Transcendence].") },
            { "残魂|受诅残魂-仅海滩可成为", ("cursedSoulShoreOnly", "[Cursed Soul] Whether to restrict this class to only being obtainable on the first-level beach (Shore biome): after lighting the beach campfire and entering level 2 (Rainforest / jungle mushroom etc.), new late-joining players and class conversions of players present can no longer become a Miles Soul (already assigned souls are unaffected; only new ones are blocked). Default true.") },
            { "残魂|众魂阻挠-每层诅咒", ("soulHindrancePerLevelCurse", "[Soul Hindrance] Curse added to self each time a new level is entered (0.05 = 5 points). Default 0.05. Not added when entering the Peak biome or the Void biome.") },
            { "残魂|众魂阻挠-触发次数", ("soulHindranceTriggerCount", "[Soul Hindrance] After how many cumulative uses of Scout gem items (Perseverance / Initiative / Hospitality / Ambition combined), 1 Scoutmaster is spawned outside own radius. Default 13. Set to 0 to disable.") },
            { "残魂|众魂阻挠-生成距离", ("soulHindranceSpawnDistance", "[Soul Hindrance] Scoutmaster spawn distance: spawned beyond this distance from self in a random direction (meters). Default 30.") },
            { "残魂|众魂阻挠-追击时间", ("soulHindranceChaseDuration", "[Soul Hindrance] Duration (in seconds) the Scoutmaster is forced to chase after spawning; after this it reverts to vanilla AI. Default 30.") },
            { "残魂|封印之力-启用", ("sealPowerEnabled", "[Seal Power] Master switch. When on, any item except special items vanishes immediately when picked up. Default true.") },
            { "残魂|封印之力-特殊物品", ("sealPowerSpecialItems", "[Seal Power] Special item whitelist (comma-separated prefab names): these items can still be picked up normally. Default = Mushroom Glow, Flare, the Scout's Perseverance / Initiative / Hospitality / Ambition / Honor, Strange Gem, Backpack, Funny Backpack.") },
            { "残魂|封印之力-客机判定阈值", ("sealPowerClientDetectThreshold", "[Seal Power] Petrify-value threshold (points) for detecting a client player using a Scout gem item. Reason: direct use of a Scout gem is a local action on the user's client and does not broadcast an RPC, so the host cannot detect it directly. Therefore a heuristic is used for clients: when a player is holding a Scout gem item (CharacterData.currentItem) and their petrify value increases by >= this threshold at once, it counts as using that gem once. Default 2.5: touching the Furnace / Bog special stones adds exactly +2.5 each time (no trigger), while each gem use adds more than 2.5 petrify (trigger). Set to 0 or negative to disable this client detection channel (client gem use will then not be detected).") },
            { "残魂|封印之力-客机判定间隔", ("sealPowerClientDetectInterval", "[Seal Power] Polling interval (in seconds) for the client holding-a-gem + petrify-increase heuristic. Default 0.5.") },
            { "残魂|封印之力-客机判定冷却", ("sealPowerClientDetectCooldown", "[Seal Power] Trigger cooldown (seconds) for the four Scout gem effects on clients without either the main mod or the new client addon. During cooldown, using the same gem does not trigger its class effect (including petrify reduction). Reliable RPCs, feeding and the petrify heuristic all share this limit; switching to another gem is unaffected. Default 1.5.") },
            { "残魂|毅力-石化", ("perseverancePetrify", "[Perseverance] Petrify immediately reduced after each use of the Scout's Perseverance (Amulet_Healing) (0.10 = 10 points). Default 0.10.") },
            { "残魂|毅力-饥饿", ("perseveranceHunger", "[Perseverance] Hunger immediately reduced after each use (0.10 = 10 points). Default 0.10.") },
            { "残魂|毅力-首拾诅咒", ("perseveranceFirstPickupCurse", "[Perseverance] Curse reduced on the first pickup this run (0.05 = 5 points). Default 0.05.") },
            { "残魂|进取-石化", ("initiativePetrify", "[Initiative] Petrify immediately reduced after each use of the Scout's Initiative (Amulet_SuperJump) (0.05 = 5 points). Default 0.05.") },
            { "残魂|进取-饥饿", ("initiativeHunger", "[Initiative] Hunger immediately reduced after each use (0.05 = 5 points). Default 0.05.") },
            { "残魂|进取-额外体力", ("initiativeExtraStamina", "[Initiative] Extra stamina immediately added after each use (0.05 = 5 points). Default 0.05. Set to 0 to disable.") },
            { "残魂|进取-首拾诅咒", ("initiativeFirstPickupCurse", "[Initiative] Curse reduced on the first pickup this run (0.05 = 5 points). Default 0.05.") },
            { "残魂|盛情-石化", ("hospitalityPetrify", "[Hospitality] Petrify immediately reduced after each use that successfully copied an item (Scout's Hospitality Amulet_Clone) (0.20 = 20 points). Default 0.20.") },
            { "残魂|盛情-饥饿", ("hospitalityHunger", "[Hospitality] Hunger immediately reduced after each use that successfully copied an item (0.10 = 10 points). Default 0.10.") },
            { "残魂|盛情-额外体力", ("hospitalityExtraStamina", "[Hospitality] Extra stamina immediately added after each use that successfully copied an item (0.20 = 20 points). Default 0.20. Set to 0 to disable.") },
            { "残魂|盛情-首拾诅咒", ("hospitalityFirstPickupCurse", "[Hospitality] Curse reduced on the first pickup this run (0.05 = 5 points). Default 0.05.") },
            { "残魂|野心-石化", ("ambitionPetrify", "[Ambition] Petrify immediately reduced after each use of the Scout's Ambition (Amulet_InfiniteStamina) (0.25 = 25 points). Default 0.25.") },
            { "残魂|野心-饥饿", ("ambitionHunger", "[Ambition] Hunger immediately reduced after each use (0.10 = 10 points). Default 0.10.") },
            { "残魂|野心-额外体力", ("ambitionExtraStamina", "[Ambition] Extra stamina immediately added after each use (0.25 = 25 points). Default 0.25.") },
            { "残魂|野心-首拾诅咒", ("ambitionFirstPickupCurse", "[Ambition] Curse reduced on the first pickup this run (0.05 = 5 points). Default 0.05.") },
            { "残魂|童军力量-诅咒", ("scoutPowerCurse", "[Scout Power] Curse additionally reduced after all four Scout gem items have been picked up (0.10 = 10 points), and all negative statuses other than curse (including petrify) are cleared. Default 0.10.") },
            { "残魂|零号守则-毅力助人", ("ruleZeroPerseveranceHelp", "[Rule Zero] When feeding the Scout's Perseverance to another player who is unconscious (downed but not dead): the petrify added to self by this use is cleared by an equal amount (net change of 0), and this use does not count toward the [Soul Hindrance] counter. Note the three cases (only Perseverance distinguishes them): self-use = Seal Power (-10 petrify / -10 hunger); feeding a non-unconscious other player = no class effect (vanilla petrify gain applies and it still counts); feeding an unconscious player = this entry. Default true.") },
            { "残魂|零号守则-额外体力", ("ruleZeroExtraStamina", "[Rule Zero] Extra stamina added to self when feeding Perseverance to an unconscious (downed but not dead) player, in addition to clearing the petrify added this time by an equal amount (0.30 = 30 points). Default 0.30. Set to 0 to disable.") },
            { "残魂|零号守则-无敌物品", ("ruleZeroInvincibleItem", "[Rule Zero] Invincibility-effect item applied to self when someone becomes unconscious (default FortifiedMilk). Leave empty to apply no invincibility effect (teleport only).") },
            { "残魂|零号守则-传送冷却", ("ruleZeroTeleportCooldown", "[Rule Zero] Trigger cooldown (in seconds) for unconscious -> invincibility + teleport to the unconscious player. Default 10. Set to 0 to disable the cooldown.") },
            { "残魂|零号守则-死亡损伤", ("ruleZeroDeathInjury", "[Rule Zero] Injury added to self for each player who dies (0.10 = 10 points). Default 0.10.") },
            { "残魂|零号守则-附近玩家-间隔", ("ruleZeroNearbyPlayersInterval", "[Rule Zero] How often (in seconds) the number of players within the radius around self is checked. Default 30. Set to 0 to disable.") },
            { "残魂|零号守则-附近玩家-半径", ("ruleZeroNearbyPlayersRadius", "[Rule Zero] Radius (in meters) of the above check. Default 30.") },
            { "残魂|零号守则-附近玩家-额外体力", ("ruleZeroNearbyPlayersExtraStamina", "[Rule Zero] Extra stamina added to self for each player within the check radius (excluding self) (0.05 = 5 points). Default 0.05. Example: 4 players within the radius -> +0.20 (20 points) at once.") },
            { "残魂|封印解放-启用", ("sealReleaseEnabled", "[Seal Release] Whether enabled: after releasing the Scoutmaster's soul at the Void, clears all negative statuses of all players present (including curse and petrify) and adds extra stamina. Default true.") },
            { "残魂|封印解放-额外体力", ("sealReleaseExtraStamina", "[Seal Release] Extra stamina granted to each player present on release (1 = 100 points). Default 1.") },
            { "区|启用职业", ("enabled", "Whether to enable the Qu class.") },
            { "区|最大人数", ("maxPlayers", "Maximum number of Qu assigned this run. 0 = unlimited. Default 4. [Many Qu] applies bonuses based on the number of living Qu within own radius (see manyQuThresholdRadius), including self (>=3 / >=4), and [Blockchain] forcibly converts players with excess spores into Qu, which requires several Qu to be near each other, so the default is 4.") },
            { "区|最小人数", ("minPlayers", "Minimum number of Qu assigned this run (used to prioritize filling when randomly assigning). Default 0.") },
            { "区|抽取权重", ("weight", "Weight of the Qu class when randomly assigning. Default 10.") },
            { "区|攀爬-启用", ("climbEnabled", "[!? Qu Qu?!] Whether to enable the climbing-is-always-slippery-as-in-rainforest-rain effect. Default true. In vanilla, climb speed and climb stamina cost multiplier are both resolved on the climber's own client (data.climbMod is not network-synced and is overwritten every frame by the owner from a local raycast), so the host cannot override them -> slower speed was abandoned. It is now implemented as periodic forced release (see the next two entries), which equivalently increases stamina cost by forcing the player to re-grip the wall and climb the same height again.") },
            { "区|攀爬-间隔", ("climbIntervalSeconds", "[!? Qu Qu?!] During climbing, how often (in seconds) the climb is forcibly interrupted. Default 0.5. Set to 0 or negative to disable. After the interruption the character releases (falls / must re-grip to resume climbing), equivalently consuming extra stamina. The timer only accumulates while climbing: once interrupted (isClimbing becomes false) it resets, so it does not run idle after release, and only triggers again after the player re-grips and climbs the full interval again.") },
            { "区|攀爬-忽略攀爬物", ("climbIgnoreClimbables", "[!? Qu Qu?!] While climbing, whether using placed/mounted climbables (vines / ropes / anti-gravity ropes / chains / pitons) does not trigger the forced release. Default true. true = only natural rock walls (vanilla isClimbing) are slippery and release; using the above climbables (ropes / anti-gravity ropes / chains -> isRopeClimbing; vines -> isVineClimbing; pitons hammered in that become climbing spikes / pickaxe -> hanging on ClimbHandle) does not release. false = any climbing (natural rock / rope / vine) releases.") },
            { "区|死亡生成虫儿-启用", ("deathSpawnBugEnabled", "[!? Qu Qu?!] When a Qu truly dies, whether a cooked Early Worm is spawned at the corpse. Default true.") },
            { "区|分解者-启用", ("decomposerEnabled", "[Decomposer] Whether enabled: picking up an item from the item pool below makes the item vanish and lowers own hunger. Default true.") },
            { "区|分解者-饥饿", ("decomposerHunger", "[Decomposer] Hunger reduced from self each time it triggers (0.05 = 5 points, applied as a negative). Default 0.05.") },
            { "区|分解者-物品池", ("decomposerItemPool", "[Decomposer] List of items that are decomposed immediately on pickup (comma-separated prefab names). Default = the four banana peels, Wood Stick, Torch, the three poisonous mushrooms (the poisonous variants of the Trumpet Mushroom / Silver Needle Mushroom / Bun Mushroom), Bounce Shroom, Trampoline Shroom, Cloud Shroom, Curvy Shroom, Elixir Shroom, Cactus, Magic Bean, Guidebook, Scroll, Book of Bones. Warning: torn-off book pages (including the pages generated by using a scroll) do not need to be listed here: their prefab names all start with GuidebookPage (observed as GuidebookPage_0_Intro / GuidebookPage_3_Revival / GuidebookPage_10_Sleepy / GuidebookPage_7_BurningSun ..., numbering and names change between versions), and the code matches them uniformly by that prefix, so GuidebookPage / GuidebookPageScroll Variant in this list are for documentation only. Names that are wrong or not implemented are skipped automatically.") },
            { "区|区块链-启用", ("blockchainEnabled", "[Blockchain] Whether enabled. Default true.") },
            { "区|区块链-间隔", ("blockchainIntervalSeconds", "[Blockchain] How often (in seconds) the settlement of clear own spores + add spores to nearby other players + infection check happens. Default 7.") },
            { "区|区块链-自身清除孢子", ("blockchainSelfClearSpores", "[Blockchain] Amount of spores cleared from self each settlement (1 = 100 points, enough to empty). Default 1. Set to 0 to disable.") },
            { "区|区块链-同伴孢子", ("blockchainAllySpores", "[Blockchain] Spores added each settlement to all players within the radius except other Qu (0.025 = 2.5 points). Default 0.025. Multiple Qu do not stack: a player is added to once as long as any living Qu is within 10 meters, rather than stacking per Qu.") },
            { "区|区块链-作用半径", ("blockchainRadius", "[Blockchain] Effect radius (in meters): other players within the radius gain spores, and players within the radius with excess spores are forcibly converted to Qu. Default 10.") },
            { "区|区块链-喂食孢子", ("blockchainFeedSpores", "[Blockchain] Spores additionally added to the fed player each time a Qu feeds another player 1 Early Worm (cooked or not) (0.15 = 15 points). Default 0.15.") },
            { "区|区块链-篝火豁免关卡数", ("blockchainCampfireSafeLevels", "[Blockchain] During the first N levels, a Qu near the current level's campfire does not apply the aura spores to other players. Default 4. Only the \"blockchainAllySpores\" application is affected; self spore clearing and infection checks (triggered by existing spores) are unaffected. With multiple Qu, the check only counts Qu outside the exemption zone. Set to 0 to disable this exemption.") },
            { "区|区块链-篝火豁免半径", ("blockchainCampfireSafeRadius", "[Blockchain] Radius (meters) of the campfire exemption. Default 50. Set to 0 to disable this exemption.") },
            { "区|区块链-传染启用", ("blockchainInfectEnabled", "[Blockchain] Whether players whose spore value reaches the threshold and who are within the radius are forcibly converted to Qu. Default true.") },
            { "区|区块链-传染阈值", ("blockchainInfectThreshold", "[Blockchain] Spore threshold required for infection (0.5 = 50 points). Default 0.5.") },
            { "区|区块链-奖励虫儿", ("blockchainRewardBug", "[Blockchain] Whether all Qu on the field each gain 1 Early Worm each time another player is successfully infected into a Qu. Default true.") },
            { "区|好多区-启用", ("manyQuEnabled", "[Many Qu] Whether enabled. Default true.") },
            { "区|好多区-触发次数", ("manyQuTriggerCount", "[Many Qu] For every this many triggers of [Decomposer] on self, 1 Early Worm is gained (counted separately per player). Default 5. Set to 0 to disable.") },
            { "区|好多区-间隔", ("manyQuIntervalSeconds", "[Many Qu] How often (in seconds) the worm / Qu count bonus is settled. Default 60.") },
            { "区|好多区-减饥饿", ("manyQuHungerReduction", "[Many Qu] Hunger reduced from self per worm or nearby Qu (0.025 = 2.5 points). Default 0.025.") },
            { "区|好多区-额外体力", ("manyQuExtraStamina", "[Many Qu] Extra stamina added to self per worm or nearby Qu (0.025 = 2.5 points). Default 0.025.") },
            { "区|好多区-区半径", ("manyQuQuRadius", "[Many Qu] Qu within this many meters of self also count toward the bonus (meters). Default 30.") },
            { "区|好多区-阈值半径", ("manyQuThresholdRadius", "[Many Qu] Radius (in meters) used to count the number of living Qu within own radius (including self) for the speedup / infinite stamina threshold check. Default 20. (This is a different radius from manyQuQuRadius 30m above: the latter is used to compute the number of stacks, this one to decide the speedup / infinite stamina.)") },
            { "区|好多区-最大层数", ("manyQuMaxStacks", "[Many Qu] Maximum number of stacks the bonus can accumulate. Default 4. Stacks = number of Early Worms in the inventory + number of Qu within own radius (see manyQuQuRadius) excluding self; capped at this value when exceeded (each stack = the hunger of manyQuHungerReduction plus the extra stamina of manyQuExtraStamina). Set to 0 or negative = no stack limit.") },
            { "区|好多区-加速虫儿数", ("manyQuSpeedBugCount", "[Many Qu] When the number of Early Worms in the inventory reaches this value, an extra speedup effect is granted. Default 3.") },
            { "区|好多区-加速区数", ("manyQuSpeedQuCount", "[Many Qu] When the number of living Qu within own manyQuThresholdRadius (including self) reaches this value, an extra speedup effect is granted. Default 3.") },
            { "区|好多区-无限体力区数", ("manyQuInfiniteStaminaQuCount", "[Many Qu] When the number of living Qu within own manyQuThresholdRadius (including self) reaches this value, an extra infinite stamina effect is granted. Default 4.") },
            { "区|区毒不食子-启用", ("quPoisonEnabled", "[Qu Poison] Whether enabled. Default true.") },
            { "区|区毒不食子-诅咒", ("quPoisonCurse", "[Qu Poison] Curse added to self each time a Qu eats 1 Early Worm (cooked or not) (0.10 = 10 points). Default 0.10.") },
            { "太空人|启用职业", ("enabled", "Whether to enable the Astronaut class.") },
            { "太空人|最大人数", ("maxPlayers", "Maximum number of players the Astronaut is assigned to. Set to 0 for unlimited.") },
            { "太空人|最小人数", ("minPlayers", "Minimum number of players the Astronaut is assigned to. This class is prioritized to fill up when there are too few.") },
            { "太空人|抽取权重", ("weight", "Weight of the Astronaut when randomly assigning.") },
            { "太空人|轻飘飘-初始气球数", ("floatyInitialBalloonCount", "[Floaty] Number of balloons tied to the Astronaut at the start of the run. Default 2. Set to 0 to disable the initial balloons.") },
            { "太空人|轻飘飘-间隔", ("floatyIntervalSeconds", "[Floaty] How often (in seconds) balloons are tied to this Astronaut again. Default 120 (2 minutes). Set to 0 to disable periodic balloon tying.") },
            { "太空人|轻飘飘-每次气球数", ("floatyBalloonCountPerTime", "[Floaty] Number of balloons tied to this Astronaut at each floatyIntervalSeconds. Default 2.") },
            { "太空人|轻飘飘-拾取气球消失", ("floatyBalloonPickupVanishes", "[Floaty] When the Astronaut picks up a Balloon or BalloonBunch, whether the item vanishes (does not enter the inventory). Default true. If false, pickup behaves as in vanilla.") },
            { "太空人|飞起来-启用", ("takeoffEnabled", "[Takeoff] Whether enabled. Default true.") },
            { "太空人|飞起来-火箭背包概率", ("takeoffRocketpackChance", "[Takeoff] Chance (0.20 = 20%) of an item becoming a Rocketpack on pickup. When the roll succeeds: the picked-up item vanishes and 1 Rocketpack is spawned at the feet. Default 0.20. Set to 0 to disable this branch.") },
            { "太空人|飞起来-喷气背包概率", ("takeoffJetpackChance", "[Takeoff] Chance (0.10 = 10%) of an item becoming a Jetpack on pickup. The Rocketpack branch is rolled first; this branch is rolled only if that misses. On success the picked-up item vanishes and a Jetpack is spawned at the feet. Default 0.10. Set to 0 to disable this branch.") },
            { "太空人|飞起来-对食物物品也生效", ("takeoffAffectsFoodItems", "[Takeoff] Whether food items also take part in the chance change. Default false. Requirement: picking up a non-food item (and not in the special item blacklist) has a chance to become a Rocketpack / Jetpack; picking up a food item or an item in the special item blacklist always stays unchanged and no chance roll is made. Food items = items with the Berry / Mushroom / PackagedFood tag, or CookedAmount >= 1 (cooked). Change to true only if you want even food to possibly become a backpack (this deviates from the requirement).") },
            { "太空人|飞起来-特殊物品黑名单", ("takeoffSpecialItemBlacklist", "[Takeoff] Prefab names of special items that are unaffected (never turned into a backpack), comma-separated. Default: Mushroom Glow, Rocketpack, Jetpack, Flare, Strange Gem, the Scout's Perseverance / Initiative / Hospitality / Ambition (the four amulets), the Scout's Honor ScoutsHonor.") },
            { "太空人|太空食品安全-中毒", ("spaceFoodSafetyPoison", "[Space Food Safety] Poison value added each time the Astronaut eats an unqualified food (0.20 = 20 points). Qualified = packaged food (PackagedFood tag) or cooked food (CookedAmount >= 1). Items in the blacklist are exempt and do not trigger poison (not including Mushroom Glow, Cure-All). Default 0.20. Set to 0 to disable.") },
            { "太空人|太空食品安全-黑名单", ("spaceFoodSafetyBlacklist", "[Space Food Safety] Eating these items does not trigger poison (prefab names, comma-separated). Default Mushroom Glow / Cure-All - i.e. Mushroom Glow and Cure-All are not included. Leave empty to exempt no items (Mushroom Glow and Cure-All will then also trigger poison).") },
            { "太空人|NASA-间隔", ("nasaIntervalSeconds", "[NASA] How often (in seconds) the hot / cold reduction is settled. Default 5.") },
            { "太空人|NASA-炎热", ("nasaHot", "[NASA] Hot value reduced from this Astronaut each time (0.05 = 5 points). Default 0.05. Set to 0 to disable.") },
            { "太空人|NASA-寒冷", ("nasaCold", "[NASA] Cold value reduced from this Astronaut each time (0.05 = 5 points). Default 0.05. Set to 0 to disable.") },
            { "太空人|NASA-额外增加", ("nasaExtraIncrease", "[NASA] Additional amount of the same status added each time this Astronaut gains cobweb or flytrap (0.2 = 20 points). Curse does not participate. Default 0.2. Set to 0 to disable.") },
            { "太空人|NASA-额外增加-冷却", ("nasaExtraIncreaseCooldown", "[NASA] After each extra cobweb / flytrap increase, how many seconds to skip detection and further increases. Prevents a single increase from repeating when the host's synced remote status lags behind. Default 1.0. Set to 0 or a negative value to disable the cooldown (old behavior).") },
            { "榔王|启用职业", ("enabled", "Whether to enable the Langwang class.") },
            { "榔王|最大人数", ("maxPlayers", "Maximum number of players the Langwang is assigned to. Set to 0 for unlimited. Default 10. (The Langwang can forcibly convert other players into Langwang through [Quit If Not Eating], making it an infectious class, so by default the player count is relaxed to 10 like Daihao / Qu, not 1.) Note: the forced conversion of [Quit If Not Eating] is not limited by this cap.") },
            { "榔王|最小人数", ("minPlayers", "Minimum number of players the Langwang is assigned to. This class is prioritized to fill up when there are too few.") },
            { "榔王|抽取权重", ("weight", "Weight of the Langwang when randomly assigning. Default 5 (an infectious class, on the same tier as Daihao / Qu and lower than the 10 of normal classes).") },
            { "榔王|精品大果-发放间隔", ("premiumBerryGrantInterval", "[Premium Berry] How often (in seconds) 1 kingberry is granted to each Langwang. Default 100. Placed into empty slots of the 3 inventory slots first; if the inventory is full, spawned at the feet. Set to 0 to disable granting.") },
            { "榔王|精品大果-青荔莓物品", ("premiumBerryGreenKingberryItem", "[Premium Berry] Item prefab name of the green kingberry. Default Kingberry Green. Eating it grants the Langwang one speedup effect.") },
            { "榔王|精品大果-青荔莓权重", ("premiumBerryGreenKingberryWeight", "[Premium Berry] Weight of drawing the green kingberry. Default 10.") },
            { "榔王|精品大果-紫荔莓物品", ("premiumBerryPurpleKingberryItem", "[Premium Berry] Item prefab name of the purple kingberry. Default Kingberry Purple. Eating it grants the Langwang one infinite stamina effect.") },
            { "榔王|精品大果-紫荔莓权重", ("premiumBerryPurpleKingberryWeight", "[Premium Berry] Weight of drawing the purple kingberry. Default 5.") },
            { "榔王|荔莓物品", ("kingberryItems", "Prefab names (comma-separated) treated as kingberry in [Addiction] and [Quit If Not Eating]. Default: Kingberry Green / Kingberry Purple (the kingberry series). If this does not match the in-game kingberry naming, fill in the real prefab names here (including the green / purple kingberry).") },
            { "榔王|上瘾-每次困倦", ("addictionDrowsyPerEat", "[Addiction] Drowsy value added each time the Langwang eats a non-kingberry food (0.30 = 30 points). Default 0.30. Set to 0 to disable.") },
            { "榔王|上瘾-未食用间隔", ("addictionNoEatInterval", "[Addiction] Number of seconds after the last kingberry eaten before drowsy starts increasing continuously. Default 300.") },
            { "榔王|上瘾-检查间隔", ("addictionCheckInterval", "[Addiction] How often (in seconds) drowsy is settled after the timeout. Default 3.") },
            { "榔王|上瘾-困倦", ("addictionDrowsy", "[Addiction] Drowsy value added each settlement after the timeout (0.025 = 2.5 points). Default 0.025. Set to 0 to disable.") },
            { "榔王|纤维化-损伤", ("fibrosisInjury", "[Fibrosis] Injury value added each time the Langwang eats any item (0.05 = 5 points). Default 0.05. Set to 0 to disable. (Except Mushroom Glow, Energy Drink, FortifiedMilk, Lollipop.)") },
            { "榔王|纤维化-黑名单", ("fibrosisBlacklist", "[Fibrosis] Eating these items does not trigger injury (prefab names, comma-separated). Default: Mushroom Glow (the class-conversion trigger item), Cure-All, Energy Drink, FortifiedMilk, Lollipop. Warning: Cure-All is also in the blacklist (one of the 5 items listed in the requirement), so 5 items are actually exempted; the parenthetical note in the effect description lists only 4 per the original requirement. Leave empty for no blacklist.") },
            { "榔王|没吃的赶紧戒-启用", ("quitWithoutFoodEnabled", "[Quit If Not Eating] When a Langwang exists this run, other players who eat kingberries a specified number of times in a row are forcibly converted into Langwang. Default true.") },
            { "榔王|没吃的赶紧戒-连续次数", ("quitWithoutFoodStreakCount", "[Quit If Not Eating] Forced conversion triggers when the number of consecutive kingberries eaten is greater than this value (streak count > this value). Default 3 (i.e. it triggers from the 4th consecutive time). Consecutive means no kingberry food is eaten in between; counted separately per player per run. Set to 0 or negative to disable.") },
            { "程序员|启用职业", ("enabled", "Whether to enable the Programmer class.") },
            { "程序员|最大人数", ("maxPlayers", "Maximum number of players the Programmer is assigned to. Set to 0 for unlimited. Default 1.") },
            { "程序员|最小人数", ("minPlayers", "Minimum number of players the Programmer is assigned to. This class is prioritized to fill up when there are too few.") },
            { "程序员|抽取权重", ("weight", "Weight of the Programmer when randomly assigning. Default 10.") },
            { "程序员|BUG-间隔", ("bugIntervalSeconds", "[BUG] How often (in seconds) a random insect is gained. Default 180. Set to 0 to disable granting.") },
            { "程序员|BUG-蜱虫物品", ("bugTickItem", "[BUG] Item prefab name of the Tick. Default Bugfix.") },
            { "程序员|BUG-蜱虫权重", ("bugTickWeight", "[BUG] Weight of drawing the Tick. Default 70.") },
            { "程序员|BUG-蝎子物品", ("bugScorpionItem", "[BUG] Item prefab name of the Scorpion. Default Scorpion.") },
            { "程序员|BUG-蝎子权重", ("bugScorpionWeight", "[BUG] Weight of drawing the Scorpion. Default 20.") },
            { "程序员|BUG-早起虫儿物品", ("bugEarlyWormItem", "[BUG] Item prefab name of the Early Worm. Default EarlyWorm.") },
            { "程序员|BUG-早起虫儿权重", ("bugEarlyWormWeight", "[BUG] Weight of drawing the Early Worm. Default 10.") },
            { "程序员|BUG-蜱虫中毒", ("bugTickPoison", "[BUG] Poison value immediately added when the Tick is drawn (0.10 = 10 points). Default 0.10. Set to 0 to disable.") },
            { "程序员|BUG-蝎子中毒", ("bugScorpionPoison", "[BUG] Poison value immediately added when the Scorpion is drawn (0.25 = 25 points). Default 0.25. Set to 0 to disable.") },
            { "程序员|溢出-启用", ("overflowEnabled", "[Overflow] Whether enabled. Default true.") },
            { "程序员|溢出-上限", ("overflowCap", "[Overflow] Once extra stamina reaches this value it is no longer capped but taken modulo (100 = full, matching the in-game extra stamina cap). Default 100. Example: with 95 extra stamina, eating food that would add +10 gives (95+10) mod 100 = 5, and extra stamina becomes 5.") },
            { "程序员|熬夜-启用", ("stayUpLateEnabled", "[Stay Up Late] Whether enabled. Default true.") },
            { "程序员|熬夜-间隔", ("stayUpLateIntervalSeconds", "[Stay Up Late] How often (in seconds) it checks. Default 60. If it is night at the check (DayNightManager.isDay < 0.5), one Energy Drink effect is gained; drowsy caused by it is not additionally cleared after the speedup ends. Set to 0 to disable.") },
            { "程序员|开挂-启用", ("cheatEnabled", "[Cheat] Whether enabled. Default true.") },
            { "程序员|开挂-检测间隔", ("cheatNoTeammateCheckInterval", "[Cheat - No Teammates] How often (in seconds) it checks. Default 10. If there are no other players within own no teammate radius at the check, 1 negative status of self is randomly reduced. Set to 0 to disable.") },
            { "程序员|开挂-无队友半径", ("cheatNoTeammateRadius", "[Cheat - No Teammates] Radius (in meters) used to determine no other players. Default 30.") },
            { "程序员|开挂-削减量", ("cheatReduceAmount", "[Cheat - No Teammates] Amount by which 1 negative status is randomly reduced each time (0.025 = 2.5 points). Default 0.025. Set to 0 to disable.") },
            { "程序员|开挂-负面状态", ("cheatNegativeStatuses", "[Cheat - No Teammates] Negative statuses that can be randomly reduced (STATUSTYPE names, comma-separated). Default: Injury / Spores / Poison / Sleep / Cold / Hot.") },
            { "程序员|开挂-复制启用", ("cheatCopyEnabled", "[Cheat - Copy] Whether enabled. Default true.") },
            { "程序员|开挂-复制间隔", ("cheatCopyIntervalSeconds", "[Cheat - Copy] How often (in seconds) it checks. Default 180. If self has no negative status at the check (see cheatNegativeStatuses), 1 random class effect of a random other player present's current class is copied, lasting cheatCopyDuration seconds. Set to 0 to disable.") },
            { "程序员|开挂-复制时长", ("cheatCopyDuration", "[Cheat - Copy] Duration (in seconds) the copied class effect stays active. Default 180 (same as the copy interval, until the next check). For timed affliction effects like speedup / infinite stamina it is re-applied automatically within the window; for one-shot effects (granting items / applying statuses) it applies only once. Set to 0 for one-shot only, no re-application.") },
            { "程序员|开挂-复制提示", ("cheatCopyToast", "[Cheat - Copy] Whether an on-screen notice is shown when an effect is successfully copied (the same Toast as Mage effect notices). Default true.") },
            { "混乱末影人|启用职业", ("chaosEndermanEnabled", "Whether to enable the Chaos Enderman class.") },
            { "混乱末影人|最大人数", ("chaosEndermanMaxPlayers", "Maximum number of players the Chaos Enderman is assigned to. Set to 0 for unlimited. Default 1.") },
            { "混乱末影人|最小人数", ("chaosEndermanMinPlayers", "Minimum number of players the Chaos Enderman is assigned to. This class is prioritized to fill up when there are too few.") },
            { "混乱末影人|抽取权重", ("chaosEndermanWeight", "Weight of the Chaos Enderman when randomly assigning. Default 5 (heavy drawbacks, below the 10 of normal classes).") },
            { "混乱末影人|混乱传送-检测间隔", ("chaosTeleportCheckInterval", "[Chaos Teleport] How often (in seconds) it checks your own negative statuses. Default 30. Set to 0 to disable this check.") },
            { "混乱末影人|混乱传送-状态轮换间隔", ("chaosTeleportStatesRotateInterval", "[Chaos Teleport] How often (in seconds) the detected status is re-picked at random from the pool. Default 150.") },
            { "混乱末影人|混乱传送-状态池", ("chaosTeleportStatusPool", "[Chaos Teleport] Negative statuses that participate in the rotation check (STATUSTYPE names, comma-separated). Default: Injury / Hot / Cold / Poison / Spores / Thorns / Drowsy / Curse / Petrify / Arrow. Each rotation picks one at random from the pool (avoiding an immediate repeat when possible); unrecognized names are skipped (and logged once).") },
            { "混乱末影人|混乱传送-未增加发放曲迁菇", ("chaosTeleportFungusWhenUnchanged", "[Chaos Teleport] Whether you gain 1 Warp Fungus when the detected status did not increase compared with the previous check. Default true. The fungus is placed only into the 3 inventory slots; when they are full, you gain nothing. (The first check has no previous record, is treated as 'no increase', and also tries to grant 1.)") },
            { "混乱末影人|混乱-拾取消失概率", ("chaosPickupVanishChance", "[Chaos] Chance that a picked-up item vanishes directly (0.5 = 50%). On a hit: the item vanishes and one Pandora's lunchbox is forcibly used on yourself. Default 0.50. Set to 0 to disable.") },
            { "混乱末影人|混乱-特殊物品黑名单", ("chaosPickupBlacklist", "[Chaos] Picking up these items is unaffected (neither vanishes nor triggers the Pandora's lunchbox), comma-separated. Default: Mushroom Glow, Warp Fungus, Pandora's lunchbox, Flare, Strange Gem, the Scout's Perseverance / Initiative / Hospitality / Ambition, the Scout's Honor.") },
            { "混乱末影人|末影-惩罚饮品", ("enderPenaltyDrinks", "[Ender] Eating these drinks (prefab names, comma-separated) adds injury. Default Sports Drink / Cure-All.") },
            { "混乱末影人|末影-饮品损伤", ("enderDrinkInjury", "[Ender] Injury added each time a 'Ender penalty drink' is consumed (0.2 = 20 points). Default 0.20. Set to 0 to disable.") },
            { "混乱末影人|末影-死亡生成曲迁菇", ("enderDeathFungus", "[Ender] Whether 1 Warp Fungus is spawned at the corpse on death. Default true.") },
            { "混乱末影人|末影-水体检测间隔", ("enderWaterCheckInterval", "[Ender] How often (in seconds) it checks whether you are in a water body and how many Warp Fungi you carry. Default 5. Water means actual water bodies (Shore / Tropics / Swamp etc.); hot springs in Alpine / Mesa are not counted. Set to 0 to disable the water check and the fungus accumulation check.") },
            { "混乱末影人|末影-水中损伤", ("enderWaterInjury", "[Ender] Injury added when in a water body at the check (0.10 = 10 points). Default 0.10. Set to 0 to disable.") },
            { "混乱末影人|末影-水中传送", ("enderWaterTeleport", "[Ender] Whether you are immediately teleported to a random other living player when in a water body at the check (hot springs excluded). Default true.") },
            { "混乱末影人|末影-曲迁菇数量阈值", ("enderFungusCountThreshold", "[Ender] Drowsiness triggers when the total number of Warp Fungi in your inventory + equipped backpack is greater than this value. Default 1 (i.e. triggers at 2 or more).") },
            { "混乱末影人|末影-曲迁菇困倦", ("enderFungusDrowsy", "[Ender] Drowsiness added at each check when the Warp Fungus total exceeds the threshold (0.20 = 20 points). Default 0.20. Set to 0 to disable.") },
            { "混乱末影人|曲迁菇物品", ("warpFungusItem", "Item prefab name of the Warp Fungus, used for granting, counting and death drops. Default WarpFungus.") },
            { "石像鬼|启用职业", ("gargoyleEnabled", "Whether to enable the Gargoyle class.") },
            { "石像鬼|最大人数", ("gargoyleMaxPlayers", "Maximum number of players the Gargoyle is assigned to. Set to 0 for unlimited. Default 1.") },
            { "石像鬼|最小人数", ("gargoyleMinPlayers", "Minimum number of players the Gargoyle is assigned to. This class is prioritized to fill up when there are too few.") },
            { "石像鬼|抽取权重", ("gargoyleWeight", "Weight of the Gargoyle when randomly assigning. Default 5 (requires long stationary periods, heavy drawbacks).") },
            { "石像鬼|石躯-初始石化", ("stoneBodyInitialPetrify", "[Stone Body] Starting petrify value (0.40 = 40 points). Default 0.40.") },
            { "石像鬼|石躯-位移检测间隔", ("stoneBodyMoveCheckInterval", "[Stone Body] How often (in seconds) the position is recorded and checked. Default 5. Set to 0 to disable the movement check.") },
            { "石像鬼|石躯-静止位移阈值", ("stoneBodyMoveThreshold", "[Stone Body] Movement below this distance (meters) between two checks counts as stationary. Default 1.0.") },
            { "石像鬼|石躯-静止石化增加", ("stoneBodyStationaryPetrifyGain", "[Stone Body] Petrify added at each check while stationary (integer percent). Default 5.") },
            { "石像鬼|石躯-石化上限", ("stoneBodyPetrifyCap", "[Stone Body] Petrify cap for the stationary gain; once reached, being stationary no longer adds petrify. Default 80.") },
            { "石像鬼|石躯-移动石化减少", ("stoneBodyMovingPetrifyLoss", "[Stone Body] Petrify removed at each check while moving (integer percent). Default 1.") },
            { "石像鬼|石躯-状态检测间隔", ("stoneBodyStatusCheckInterval", "[Stone Body] How often (in seconds) the petrify-based status benefits are resolved. Default 10. Set to 0 to disable.") },
            { "石像鬼|石躯-困倦阈值", ("stoneBodyDrowsyThreshold", "[Stone Body] Petrify value at which drowsiness reduction begins (0.30 = 30 points). Default 0.30.") },
            { "石像鬼|石躯-困倦削减", ("stoneBodyDrowsyReduce", "[Stone Body] Drowsiness reduced at each status check (0.25 = 25 points). Default 0.25.") },
            { "石像鬼|石躯-额外体力阈值", ("stoneBodyStaminaThreshold", "[Stone Body] Petrify value at which extra stamina is gained and poison/spores are reduced (0.50 = 50 points). Default 0.50.") },
            { "石像鬼|石躯-额外体力", ("stoneBodyStaminaGain", "[Stone Body] Extra stamina gained at each status check. Default 5.") },
            { "石像鬼|石躯-中毒削减", ("stoneBodyPoisonReduce", "[Stone Body] Poison reduced at each status check (0.30 = 30 points). Default 0.30.") },
            { "石像鬼|石躯-孢子削减", ("stoneBodySporesReduce", "[Stone Body] Spores reduced at each status check (0.30 = 30 points). Default 0.30.") },
            { "石像鬼|石躯-饥饿阈值", ("stoneBodyHungerThreshold", "[Stone Body] Petrify value at which hunger/cold/hot are additionally reduced (0.70 = 70 points). Default 0.70.") },
            { "石像鬼|石躯-饥饿削减", ("stoneBodyHungerReduce", "[Stone Body] Hunger reduced at each status check (0.025 = 2.5 points). Default 0.025.") },
            { "石像鬼|石躯-寒冷削减", ("stoneBodyColdReduce", "[Stone Body] Cold reduced at each status check (0.50 = 50 points). Default 0.50.") },
            { "石像鬼|石躯-炎热削减", ("stoneBodyHotReduce", "[Stone Body] Heat reduced at each status check (0.50 = 50 points). Default 0.50.") },
            { "石像鬼|石躯-无敌阈值", ("stoneBodyInvincibilityThreshold", "[Stone Body] Petrify value at which one invincibility is gained at each status check (0.80 = 80 points). Default 0.80.") },
            { "石像鬼|石躯-无敌启用", ("stoneBodyInvincibilityEnabled", "[Stone Body] Whether the 'gain invincibility at the petrify threshold' effect is enabled. Default true.") },
            { "石像鬼|石化-食物石化阈值", ("petrifyFoodPetrifyThreshold", "[Petrify] If own petrify is at least this value, picked-up edible items turn into stone (integer percent). Default 30.") },
            { "石像鬼|石化-食物变石物品", ("petrifyFoodToStoneItem", "[Petrify] Item prefab name that an edible item turns into. Default Stone.") },
            { "石像鬼|石化-食物豁免物品", ("petrifyFoodExemptItems", "[Petrify] These edible items never turn into stone even at the threshold (comma-separated). Default: Mushroom Glow, Cure-All, PandorasBox.") },
            { "石像鬼|石化-石头物品", ("petrifyStoneItem", "[Petrify] Item prefab name of the Stone used for the random roll. Default Stone.") },
            { "石像鬼|石化-雕像物品", ("petrifyStatueItem", "[Petrify] Item prefab name that a stone turns into on the 2.5% branch. Default ScoutEffigy (Scout statue).") },
            { "石像鬼|石化-石头-无变化概率", ("petrifyStoneNoChangeChance", "[Petrify Stone] Chance that picking up a stone does nothing. Default 0.30.") },
            { "石像鬼|石化-石头-石化回体概率", ("petrifyStonePetrifyStaminaChance", "[Petrify Stone] Chance of '+petrify / -injury / +extra stamina' when picking up a stone. Default 0.30.") },
            { "石像鬼|石化-石头-石化回体-石化", ("petrifyStonePetrifyGain", "[Petrify Stone] Petrify gained by that branch (integer percent). Default 5.") },
            { "石像鬼|石化-石头-石化回体-损伤", ("petrifyStoneInjuryReduce", "[Petrify Stone] Injury reduced by that branch (0.05 = 5 points). Default 0.05.") },
            { "石像鬼|石化-石头-石化回体-体力", ("petrifyStoneStaminaGain", "[Petrify Stone] Extra stamina gained by that branch. Default 10.") },
            { "石像鬼|石化-石头-解饿加速概率", ("petrifyStoneHungerSprintChance", "[Petrify Stone] Chance of '-hunger / one sprint' when picking up a stone. Default 0.30.") },
            { "石像鬼|石化-石头-解饿加速-饥饿", ("petrifyStoneHungerReduce", "[Petrify Stone] Hunger reduced by that branch (0.10 = 10 points). Default 0.10.") },
            { "石像鬼|石化-石头-解饿加速-加速", ("petrifyStoneSprintEnabled", "[Petrify Stone] Whether that branch grants one sprint (drowsiness is not cleared when it ends). Default true.") },
            { "石像鬼|石化-石头-清负概率", ("petrifyStoneCleanseChance", "[Petrify Stone] Chance of 'clear debuffs (except curse and petrify) + one invincibility' when picking up a stone. Default 0.075.") },
            { "石像鬼|石化-石头-清负-无敌", ("petrifyStoneCleanseInvincible", "[Petrify Stone] Whether the cleanse branch also grants one invincibility. Default true.") },
            { "石像鬼|石化-石头-雕像概率", ("petrifyStoneStatueChance", "[Petrify Stone] Chance of the special 'turn into a Scout statue' roll when picking up a stone. Default 0.025.") },
            { "石像鬼|石化-石头-雕像-低档阈值", ("petrifyStoneStatueLowThreshold", "[Petrify Stone] Lower petrify threshold for the statue roll: at least this and below the high threshold adds curse. Default 50.") },
            { "石像鬼|石化-石头-雕像-高档阈值", ("petrifyStoneStatueHighThreshold", "[Petrify Stone] High petrify threshold for the statue roll: at least this adds no curse. Default 70.") },
            { "石像鬼|石化-石头-雕像-诅咒", ("petrifyStoneStatueCurse", "[Petrify Stone] Curse added by the lower statue branch (0.05 = 5 points). Default 0.05.") },
            { "石像鬼|石化-石头-雕像-清空石化", ("petrifyStoneStatuePetrifyClear", "[Petrify Stone] Petrify cleared by the statue branch (100 = zero). Default 100.") },
            { "石像鬼|破壳-间隔", ("shellBreakInterval", "[Shell Break] How often (in seconds) it checks. Default 20. Set to 0 to disable.") },
            { "石像鬼|破壳-冷却", ("shellBreakCooldown", "[Shell Break] Cooldown after a successful trigger (seconds). During the cooldown the petrify check is skipped and the effect cannot trigger again. Default 180.") },
            { "石像鬼|破壳-石化阈值", ("shellBreakPetrifyThreshold", "[Shell Break] Petrify must be greater than this value to trigger (integer percent). Default 80 (i.e. >80).") },
            { "石像鬼|破壳-清空石化", ("shellBreakPetrifyClear", "[Shell Break] Petrify cleared when triggered (100 = zero). Default 100.") },
            { "石像鬼|破壳-半径", ("shellBreakRadius", "[Shell Break] Effect radius (meters), including yourself. Default 15.") },
            { "石像鬼|破壳-困倦削减", ("shellBreakDrowsyReduce", "[Shell Break] Drowsiness reduced for all players in radius (1.00 = 100 points). Default 1.00.") },
            { "石像鬼|破壳-额外体力", ("shellBreakStaminaGain", "[Shell Break] Extra stamina gained by all players in radius. Default 20.") },
            { "石像鬼|破壳-无敌", ("shellBreakInvincible", "[Shell Break] Whether you gain one invincibility when triggered. Default true.") },
            { "石像鬼|破壳-加速", ("shellBreakSprint", "[Shell Break] Whether you gain one sprint when triggered. Default true.") },
            { "石像鬼|破壳-无限体力", ("shellBreakInfiniteStamina", "[Shell Break] Whether you gain one infinite stamina when triggered. Default true.") },
            { "石像鬼|畏光-间隔", ("lightShyInterval", "[Light Shy] How often (in seconds) it checks daytime and drowsiness. Default 10. Set to 0 to disable.") },
            { "石像鬼|畏光-低石化阈值", ("lightShyLowPetrifyThreshold", "[Light Shy] Daytime drowsiness is added only while own petrify is below this value (integer percent). Default 30.") },
            { "石像鬼|畏光-白天困倦", ("lightShyDayDrowsy", "[Light Shy] Drowsiness added at each check during daytime while petrify is below the threshold (0.15 = 15 points). Default 0.15.") },
            { "石像鬼|畏光-困倦阈值", ("lightShyDrowsyThreshold", "[Light Shy] Drowsiness value at which injury and petrify are added (0.50 = 50 points). Default 0.50.") },
            { "石像鬼|畏光-困倦损伤", ("lightShyDrowsyInjury", "[Light Shy] Injury added when drowsiness reaches the threshold (0.025 = 2.5 points). Default 0.025.") },
            { "石像鬼|畏光-困倦石化", ("lightShyDrowsyPetrify", "[Light Shy] Petrify added when drowsiness reaches the threshold (integer percent). Default 10.") },
            { "石像鬼|守护-间隔", ("guardianInterval", "[Guardian] How often (in seconds) it checks. Default 60. Set to 0 to disable.") },
            { "石像鬼|守护-石化阈值", ("guardianPetrifyThreshold", "[Guardian] Own petrify must reach this value to trigger (integer percent). Default 60.") },
            { "石像鬼|守护-半径", ("guardianRadius", "[Guardian] Effect radius (meters), excluding yourself. Default 20.") },
            { "石像鬼|守护-损伤削减", ("guardianInjuryReduce", "[Guardian] Injury reduced for other players in radius (0.05 = 5 points). Default 0.05.") },
            { "石像鬼|守护-无敌", ("guardianInvincible", "[Guardian] Whether every other player in radius gains one invincibility. Default true.") },
            { "炼金术士|启用职业", ("alchemistEnabled", "Whether to enable the Alchemist class.") },
            { "炼金术士|最大人数", ("alchemistMaxPlayers", "Maximum number of players the Alchemist is assigned to. Set to 0 for unlimited. Default 1.") },
            { "炼金术士|最小人数", ("alchemistMinPlayers", "Minimum number of players the Alchemist is assigned to. This class is prioritized to fill up when there are too few.") },
            { "炼金术士|抽取权重", ("alchemistWeight", "Weight of the Alchemist when randomly assigning. Default 10.") },
            { "炼金术士|等价交换-冷却", ("equivalentExchangeCooldownSeconds", "[Equivalent Exchange] Cooldown (seconds) between two triggers. Default 5. Set to 0 to disable the cooldown.") },
            { "炼金术士|等价交换-工具物品池", ("equivalentExchangeToolItems", "[Equivalent Exchange] The effect triggers only when picking up these tool items (comma-separated prefab names). Taking items out of a backpack / fanny pack does NOT trigger it. Default: rope / piton / rope gun / chain shooter / rescue hook / anti-gravity rope / anti-gravity rope gun / bandages / first-aid kit / antidote / balloon / dynamite / lantern / candle / magic bean / scout cannon / portable stove / heat pack / sunscreen / parasol / glider / parachute / binoculars / compass / pirate compass / bugle / ritual dagger.") },
            { "炼金术士|等价交换-负面状态池", ("equivalentExchangeStatusPool", "[Equivalent Exchange] At each trigger one random negative status from this pool is increased (STATUSTYPE names, comma-separated). Default: Injury / Hunger / Poison / Spores / Hot / Cold / Web / Curse / Petrify. Unrecognized names are skipped (and logged once).") },
            { "炼金术士|等价交换-负面增加", ("equivalentExchangeStatusAmount", "[Equivalent Exchange] Amount added to the chosen negative status (0.10 = 10 points). Default 0.10. Petrify is stored as an integer percentage, so 10 points means +10 petrify.") },
            { "炼金术士|等价交换-转换-石头木棍概率", ("equivalentExchangeConvertStoneStickChance", "[Equivalent Exchange] Chance that the tool turns into stone (the group's default item list contains only Stone). Default 0.30.") },
            { "炼金术士|等价交换-转换-石头木棍物品", ("equivalentExchangeConvertStoneStickItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group (comma-separated). Default Stone.") },
            { "炼金术士|等价交换-转换-药材魔豆概率", ("equivalentExchangeConvertRootBeanChance", "[Equivalent Exchange] Chance that the tool turns into medicinal root / magic bean. Default 0.25.") },
            { "炼金术士|等价交换-转换-药材魔豆物品", ("equivalentExchangeConvertRootBeanItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group. Default MedicinalRoot,MagicBean.") },
            { "炼金术士|等价交换-转换-绳索饮料概率", ("equivalentExchangeConvertRopeDrinkChance", "[Equivalent Exchange] Chance that the tool turns into rope / energy drink / sports drink. Default 0.15.") },
            { "炼金术士|等价交换-转换-绳索饮料物品", ("equivalentExchangeConvertRopeDrinkItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group. Default RopeSpool,Energy Drink,Sports Drink.") },
            { "炼金术士|等价交换-转换-攀爬道具概率", ("equivalentExchangeConvertClimbToolChance", "[Equivalent Exchange] Chance that the tool turns into piton / rope gun / chain shooter / scout cannon / rescue hook. Default 0.10.") },
            { "炼金术士|等价交换-转换-攀爬道具物品", ("equivalentExchangeConvertClimbToolItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group.") },
            { "炼金术士|等价交换-转换-气球概率", ("equivalentExchangeConvertBalloonChance", "[Equivalent Exchange] Chance that the tool turns into a balloon / bunch of balloons. Default 0.075.") },
            { "炼金术士|等价交换-转换-气球物品", ("equivalentExchangeConvertBalloonItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group.") },
            { "炼金术士|等价交换-转换-反重道具概率", ("equivalentExchangeConvertAntiGravityChance", "[Equivalent Exchange] Chance that the tool turns into anti-gravity rope / anti-gravity rope gun / anti-gravity cannon / mandrake. Default 0.05.") },
            { "炼金术士|等价交换-转换-反重道具物品", ("equivalentExchangeConvertAntiGravityItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group.") },
            { "炼金术士|等价交换-转换-潘多拉概率", ("equivalentExchangeConvertPandoraChance", "[Equivalent Exchange] Chance that the tool turns into a Pandora's lunchbox. Default 0.03.") },
            { "炼金术士|等价交换-转换-潘多拉物品", ("equivalentExchangeConvertPandoraItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group. Default PandorasBox.") },
            { "炼金术士|等价交换-转换-炸药水晶概率", ("equivalentExchangeConvertExplosiveChance", "[Equivalent Exchange] Chance that the tool turns into dynamite / strange crystal. Default 0.025.") },
            { "炼金术士|等价交换-转换-炸药水晶物品", ("equivalentExchangeConvertExplosiveItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group.") },
            { "炼金术士|等价交换-转换-童军雕像概率", ("equivalentExchangeConvertStatueChance", "[Equivalent Exchange] Chance that the tool turns into a Scout statue. Default 0.01.") },
            { "炼金术士|等价交换-转换-童军雕像物品", ("equivalentExchangeConvertStatueItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group. Default ScoutEffigy.") },
            { "炼金术士|等价交换-转换-古老玩偶概率", ("equivalentExchangeConvertDollChance", "[Equivalent Exchange] Chance that the tool turns into an Ancient Doll. Default 0.01.") },
            { "炼金术士|等价交换-转换-古老玩偶物品", ("equivalentExchangeConvertDollItems", "[Equivalent Exchange] Items randomly picked with equal chance in this outcome group. Default AncientIdol.") },
            { "炼金术士|能量汲取-豁免物品", ("energyDrainExemptItems", "[Energy Drain] These items are never destroyed even if edible; they are picked up normally (comma-separated). Default: Mushroom Glow, Sports Drink, MedicinalRoot, Mandrake, PandorasBox, Cure-All.") },
            { "炼金术士|能量汲取-额外食物物品", ("energyDrainExtraEdibleItems", "[Energy Drain] Besides the vanilla 'restores hunger / food tags / cooked' rule, these prefab names are also treated as edible (comma-separated). Default AloeVera.") },
            { "炼金术士|能量汲取-冷却", ("energyDrainCooldownSeconds", "[Energy Drain] Cooldown (seconds) between two triggers. Default 3. Set to 0 to disable the cooldown.") },
            { "炼金术士|能量汲取-负面削减", ("energyDrainStatusReduce", "[Energy Drain] Each destroyed edible item reduces the curable negative statuses by this amount (0.025 = 2.5 points). Covers Injury / Hunger / Cold / Poison / Curse / Drowsy / Hot / Spores / Web / FlyTrap; petrify is handled separately by 'energyDrainPetrifyReduce'. Default 0.025.") },
            { "炼金术士|能量汲取-石化削减", ("energyDrainPetrifyReduce", "[Energy Drain] Petrify points reduced each time an edible item is destroyed (integer percent). Default 3. Set to 0 to leave petrify unchanged.") },
            { "炼金术士|能量汲取-额外体力", ("energyDrainStamina", "[Energy Drain] Extra stamina gained each time an edible item is destroyed (0.05 = 5 points). Default 0.05.") },
            { "炼金术士|能量汲取-触发次数", ("energyDrainRewardEvery", "[Energy Drain] Every this many triggers a bonus reward roll happens. Default 12. Set to 0 to disable the roll. A pickup that is identical to the previous edible pickup does not count toward the tally (prevents farming the same food in place).") },
            { "炼金术士|能量汲取-潘多拉概率", ("energyDrainPandoraChance", "[Energy Drain] Chance to gain a Pandora's lunchbox in the bonus reward roll. Default 0.40.") },
            { "炼金术士|能量汲取-潘多拉物品", ("energyDrainPandoraItem", "[Energy Drain] Item prefab name of that reward. Default PandorasBox.") },
            { "炼金术士|能量汲取-万灵药概率", ("energyDrainCureAllChance", "[Energy Drain] Chance to gain a Cure-All in the bonus reward roll. Default 0.50.") },
            { "炼金术士|能量汲取-万灵药物品", ("energyDrainCureAllItem", "[Energy Drain] Item prefab name of that reward. Default Cure-All.") },
            { "炼金术士|能量汲取-炸药概率", ("energyDrainDynamiteChance", "[Energy Drain] Chance to gain dynamite in the bonus reward roll. Default 0.10.") },
            { "炼金术士|能量汲取-炸药物品", ("energyDrainDynamiteItem", "[Energy Drain] Item prefab name of that reward. Default Dynamite. Rewards always fill an empty inventory slot first; when all 3 slots are full they are forced into the main hand and immediately held.") },
            { "炼金术士|贤者之石-触发数量", ("philosopherStoneThreshold", "[Philosopher's Stone] How many stones gained through Equivalent Exchange trigger one special transmutation. Default 12. Set to 0 to disable.") },
            { "炼金术士|贤者之石-童军雕像概率", ("philosopherStoneStatueChance", "[Philosopher's Stone] Chance that the Nth stone becomes a Scout statue. Default 0.25.") },
            { "炼金术士|贤者之石-童军雕像物品", ("philosopherStoneStatueItem", "[Philosopher's Stone] Item prefab name of that outcome. Default ScoutEffigy.") },
            { "炼金术士|贤者之石-古老玩偶概率", ("philosopherStoneDollChance", "[Philosopher's Stone] Chance that the Nth stone becomes an Ancient Doll. Default 0.10.") },
            { "炼金术士|贤者之石-古老玩偶物品", ("philosopherStoneDollItem", "[Philosopher's Stone] Item prefab name of that outcome. Default AncientIdol.") },
            { "炼金术士|贤者之石-童军宝石概率", ("philosopherStoneGemChance", "[Philosopher's Stone] Chance that the Nth stone becomes a Scout gem (one of five). Default 0.05.") },
            { "炼金术士|贤者之石-童军宝石物品", ("philosopherStoneGemItems", "[Philosopher's Stone] Scout gems randomly picked with equal chance in that outcome (comma-separated). Default: Scout's Perseverance / Initiative / Hospitality / Ambition / Honor.") },
            { "炼金术士|贤者之石-清负-启用", ("philosopherStoneCleanseEnabled", "[Philosopher's Stone] The remaining chance (when none of the three above hits): the stone vanishes, all your negative statuses are cleared, you gain extra stamina and one invincibility. Default true.") },
            { "炼金术士|贤者之石-清负-额外体力", ("philosopherStoneCleanseStamina", "[Philosopher's Stone] Extra stamina gained by the cleanse outcome (1.0 = 100 points). Default 1.0.") },
            { "炼金术士|贤者之石-清负-无敌", ("philosopherStoneCleanseInvincible", "[Philosopher's Stone] Whether the cleanse outcome also grants one invincibility. Default true.") },
            { "炼金术士|禁忌炼成-检测间隔", ("forbiddenAlchemyIntervalSeconds", "[Forbidden Alchemy] How often (in seconds) it checks whether you are carrying another player. Default 0.5. Set to 0 to disable.") },
            { "炼金术士|禁忌炼成-骷髅概率", ("forbiddenAlchemySkeletonChance", "[Forbidden Alchemy] Chance that the carried player is turned directly into a skeleton when you pick them up; the rest goes to the 'Cursed Skull + zombie' branch. Default 0.70.") },
            { "炼金术士|禁忌炼成-自身诅咒", ("forbiddenAlchemySelfCurse", "[Forbidden Alchemy] Curse added to yourself by the skeleton branch (0.20 = 20 points). Default 0.20.") },
            { "炼金术士|禁忌炼成-诅咒头骨物品", ("forbiddenAlchemySkullItem", "[Forbidden Alchemy] Item prefab name forcibly used by the carried player in the 'Cursed Skull + zombie' branch. Default Cursed Skull.") },
            { "炼金术士|禁忌炼成-僵尸物品", ("forbiddenAlchemyZombieItem", "[Forbidden Alchemy] Zombie prefab name spawned at the carried player's position in the 'Cursed Skull + zombie' branch. Default MushroomZombie.") },
            { "捣蛋鬼|启用职业", ("tricksterEnabled", "Whether to enable the Trickster class.") },
            { "捣蛋鬼|最大人数", ("tricksterMaxPlayers", "Maximum number of players the Trickster is assigned to. Set to 0 for unlimited. Default 2.") },
            { "捣蛋鬼|最小人数", ("tricksterMinPlayers", "Minimum number of players the Trickster is assigned to. This class is prioritized to fill up when there are too few.") },
            { "捣蛋鬼|抽取权重", ("tricksterWeight", "Weight of the Trickster when randomly assigning. Default 5.") },
            { "捣蛋鬼|发糖-触发间隔", ("sugarIntervalSeconds", "[Sugar] How often (in seconds) candy is given to players within radius. Default 123. Set to 0 to disable.") },
            { "捣蛋鬼|发糖-半径", ("sugarRadius", "[Sugar] Radius (meters). Every other player within it (excluding yourself) is checked once. Default 30.") },
            { "捣蛋鬼|发糖-自身每人额外体力", ("sugarSelfStaminaPerPlayer", "[Sugar] Extra stamina you gain for each player who successfully receives candy (0.05 = 5 points). Default 0.05.") },
            { "捣蛋鬼|糖果池", ("candyPool", "[Sugar] Candy item pool (comma-separated prefab names, weights set by the three entries below). Default: TrailMix / Marshmallow / Lollipop. If invalid or empty it falls back to these three.") },
            { "捣蛋鬼|糖果权重-混合坚果", ("candyWeightTrailMix", "[Sugar] Draw weight of TrailMix (mixed nuts). Default 5.") },
            { "捣蛋鬼|糖果权重-棉花糖", ("candyWeightMarshmallow", "[Sugar] Draw weight of Marshmallow. Default 3.") },
            { "捣蛋鬼|糖果权重-大棒棒糖", ("candyWeightLollipop", "[Sugar] Draw weight of Lollipop (big lollipop). Default 1.") },
            { "捣蛋鬼|拾取变糖概率", ("pickupCandyChance", "Chance that a picked-up edible item is replaced by a random candy. Default 1 (always), set to 0 to disable. The candy is drawn from the same pool with the same weights; items in the pickup blacklist are unaffected.") },
            { "捣蛋鬼|拾取变糖黑名单", ("pickupCandyBlacklist", "Items that are never replaced by candy when picked up (comma-separated prefab names). Default: glow mushroom / TrailMix / Marshmallow / Lollipop / Cure-All / Pandora's lunchbox. The first four are the reclass trigger and the candy themselves; the last two are the potion and the box.") },
            { "捣蛋鬼|捣蛋-困倦", ("trickDrowsy", "[Trick] Drowsiness added to a player whose inventory is full (0.15 = 15 points). Default 0.15.") },
            { "捣蛋鬼|捣蛋-转移概率", ("trickTransferChance", "[Trick] Chance of the 'transfer an item' outcome; the rest goes to the 'repeated Pandora' outcome. Default 0.70.") },
            { "捣蛋鬼|捣蛋-潘多拉次数", ("trickPandoraCount", "[Trick] How many Pandora's Box effects are applied in a row in the Pandora branch. Default 3. Set to 0 to disable that branch.") },
            { "捣蛋鬼|捣蛋-潘多拉间隔", ("trickPandoraIntervalSeconds", "[Trick] Interval (seconds) between two Pandora applications. Default 1.") },
            { "捣蛋鬼|捣蛋-转移间隔", ("trickTransferIntervalSeconds", "[Trick] Minimum interval (seconds) between two item transfers. Default 1. A single sugar tick can trick several players at once; transferring them in the same frame can lose items because the inventory/backpack sync has not finished, so transfers are queued at this interval.") },
            { "捣蛋鬼|捣蛋-自身困倦", ("trickSelfDrowsy", "[Trick] Drowsiness you gain for each affected player (both branches) (0.05 = 5 points). Default 0.05.") },
            { "捣蛋鬼|蛀牙-物品", ("cavityItems", "[Cavity] Items that hurt you when eaten (comma-separated prefab names). Default: Marshmallow / Lollipop.") },
            { "捣蛋鬼|蛀牙-损伤", ("cavityInjury", "[Cavity] Injury added to yourself each time one of those items is eaten (0.025 = 2.5 points). Default 0.025.") },
        };

        /// <summary>
        /// 依据游戏语言决定用中文还是英文配置。
        /// 优先读游戏的 <c>LocalizedText.CURRENT_LANGUAGE</c>；若其仍为默认 English（说明尚未套用玩家设置），
        /// 再退回读系统语言 <c>Application.systemLanguage</c>。
        /// </summary>
        internal static void DetectLanguage()
        {
            bool chinese;
            try
            {
                var current = LocalizedText.CURRENT_LANGUAGE;
                if (current == LocalizedText.Language.SimplifiedChinese || current == LocalizedText.Language.TraditionalChinese)
                {
                    chinese = true;
                }
                else if (current != LocalizedText.Language.English)
                {
                    chinese = false;   // 游戏内已显式设为其它语言 → 视为非中文
                }
                else
                {
                    chinese = IsSystemChinese();   // 仍是默认值 English → 以系统语言为准
                }
            }
            catch
            {
                chinese = IsSystemChinese();
            }

            UseEnglish = !chinese;
        }

        private static bool IsSystemChinese()
        {
            var sys = UnityEngine.Application.systemLanguage;
            return sys == UnityEngine.SystemLanguage.ChineseSimplified
                || sys == UnityEngine.SystemLanguage.ChineseTraditional;
        }

        /// <summary>中文 Section → **固定双语** Section：英文在前、中文在后（如 General通用）。</summary>
        internal static string Section(string zhSection)
        {
            if (Sections.TryGetValue(zhSection, out string en)
                && !string.IsNullOrEmpty(en)
                && !string.Equals(en, zhSection, StringComparison.Ordinal))
                return en + zhSection;
            return zhSection;
        }

        /// <summary>
        /// 中文 Key → **固定双语** Key：英文在前、中文在后。
        ///
        /// 英文部分按中文键的 '-' 段数分段，每段首字母大写，例如：
        ///   高代谢-饥饿间隔 + hypermetabolismHungerIntervalSeconds → Hypermetabolism-HungerIntervalSeconds
        /// （英文说明开头的 [Tag] 用作第一段的英文名，剩余单词归入后续段）。
        /// 单段中文键则只把英文首字母大写（modEnabled → ModEnabled）。
        /// </summary>
        internal static string Key(string zhSection, string zhKey)
        {
            if (!Entries.TryGetValue(Index(zhSection, zhKey), out var e) || string.IsNullOrEmpty(e.Key)) return zhKey;
            if (string.Equals(e.Key, zhKey, StringComparison.OrdinalIgnoreCase)) return zhKey;
            // 英文（按中文分段、每段首字母大写）在前，**中文键名完整保留在后**
            return BuildBilingualKey(zhKey, e.Key, e.Desc) + zhKey;
        }

        /// <summary>英文键名 → 与中文键分段一致的英文（每段首字母大写，段间用 '-'）。</summary>
        private static string BuildBilingualKey(string zhKey, string enKey, string enDesc)
        {
            int segCount = zhKey.Split('-').Length;
            var words = SplitCamelWords(enKey);
            if (segCount <= 1 || words.Count <= 1) return Capitalize(enKey);

            // ① 英文说明开头的 [Tag] 即「第一段中文」的英文名（配置表惯例）。
            int consumed = 0;
            string tag = ExtractTag(enDesc);
            if (!string.IsNullOrEmpty(tag))
            {
                string tagNorm = NormalizeLetters(tag);
                string acc = string.Empty;
                for (int i = 0; i < words.Count; i++)
                {
                    acc += words[i].ToLowerInvariant();
                    if (acc.Length >= tagNorm.Length)
                    {
                        if (tagNorm.StartsWith(acc, StringComparison.Ordinal)) consumed = i + 1;
                        break;
                    }
                    if (!tagNorm.StartsWith(acc, StringComparison.Ordinal)) break;
                }

                if (consumed > 0)
                {
                    string acc2 = string.Empty;
                    for (int i = 0; i < consumed; i++) acc2 += words[i].ToLowerInvariant();
                    if (!string.Equals(acc2, tagNorm, StringComparison.Ordinal)) consumed = 0;
                }
            }

            var segments = new List<string>(segCount);
            int start = 0;
            if (consumed > 0)
            {
                segments.Add(Capitalize(string.Concat(words.GetRange(0, consumed))));
                start = consumed;
            }

            int remainingSegs = segCount - segments.Count;
            int remainingWords = words.Count - start;
            if (remainingSegs <= 0 || remainingWords <= 0)
            {
                // 极端情况（Tag 吃掉了所有单词）：退回「按段数均分全部单词」
                segments.Clear();
                start = 0;
                remainingSegs = segCount;
                remainingWords = words.Count;
            }

            if (remainingSegs == 1)
            {
                segments.Add(Capitalize(string.Concat(words.GetRange(start, remainingWords))));
            }
            else
            {
                int per = (int)Math.Ceiling(remainingWords / (float)remainingSegs);
                int idx = start;
                for (int s = 0; s < remainingSegs && idx < words.Count; s++)
                {
                    int take = Math.Min(per, words.Count - idx);
                    segments.Add(Capitalize(string.Concat(words.GetRange(idx, take))));
                    idx += take;
                }
            }

            return string.Join("-", segments.ToArray());
        }

        private static string Capitalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        /// <summary>按驼峰 / 数字边界拆分英文键（保留每个单词的首字母大小写）。</summary>
        private static List<string> SplitCamelWords(string s)
        {
            var list = new List<string>();
            if (string.IsNullOrEmpty(s)) return list;

            int start = 0;
            for (int i = 1; i < s.Length; i++)
            {
                char c = s[i];
                char p = s[i - 1];
                bool boundary = char.IsUpper(c) && (char.IsLower(p) || char.IsDigit(p));
                if (!boundary && char.IsDigit(c) && !char.IsDigit(p)) boundary = true;
                if (!boundary && char.IsUpper(c) && char.IsUpper(p)
                    && i + 1 < s.Length && char.IsLower(s[i + 1])) boundary = true;
                if (!boundary) continue;

                list.Add(s.Substring(start, i - start));
                start = i;
            }
            list.Add(s.Substring(start));
            return list;
        }

        /// <summary>取英文说明第一个方括号里的词（如 "[Hypermetabolism] ..." → "Hypermetabolism"）。</summary>
        private static string ExtractTag(string desc)
        {
            if (string.IsNullOrEmpty(desc)) return null;
            int l = desc.IndexOf('[');
            if (l < 0) return null;
            int r = desc.IndexOf(']', l + 1);
            if (r <= l) return null;
            return desc.Substring(l + 1, r - l - 1);
        }

        /// <summary>只保留字母 / 数字并转小写（用于 Tag 与键名的匹配）。</summary>
        private static string NormalizeLetters(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        /// <summary>Description → **固定双语**：英文说明在前、中文说明在后（两行）。</summary>
        internal static string Desc(string zhSection, string zhKey, string zhDescription)
        {
            if (!Entries.TryGetValue(Index(zhSection, zhKey), out var e) || string.IsNullOrEmpty(e.Desc)) return zhDescription;
            return e.Desc + "\n" + zhDescription;
        }

        private static string Index(string zhSection, string zhKey) => zhSection + "|" + zhKey;
    }
}
