namespace AionMeter.App.Services;

/// <summary>
/// All interface wording, in English (default) or Russian. Plain properties so XAML binds to them:
/// <c>{Binding TabDps, Source={x:Static s:UiText.Current}}</c> in windows, <c>{Binding T.ColDps}</c> in the overlay.
/// Switching language swaps <see cref="Current"/>; the overlay re-binds, other windows are reopened.
/// </summary>
public sealed partial class UiText
{
    // 1 HP: Ukrainian first (UiText.Uk.cs); the overlay's language chip cycles through this order
    public static readonly string[] Languages = ["uk", "en", "ru"];

    public static UiText Current { get; private set; } = new();

    public static string Normalize(string? language) => language is "ru" or "en" ? language : "uk";

    public static void Use(string? language) => Current = Normalize(language) switch { "ru" => Ru, "en" => new UiText(), _ => Uk };

    public string Code { get; init; } = "en";
    public string LanguageName { get; init; } = "English";

    /// <summary>Dates in the interface language ("06 Oct"), not in the Windows one.</summary>
    public System.Globalization.CultureInfo Culture => System.Globalization.CultureInfo.GetCultureInfo(Code switch { "ru" => "ru-RU", "uk" => "uk-UA", _ => "en-US" });

    public IReadOnlyDictionary<Core.Events.GameClass, string> ClassNames { get; init; } = new Dictionary<Core.Events.GameClass, string>
    {
        [Core.Events.GameClass.Gladiator] = "Gladiator",
        [Core.Events.GameClass.Templar] = "Templar",
        [Core.Events.GameClass.Ranger] = "Ranger",
        [Core.Events.GameClass.Assassin] = "Assassin",
        [Core.Events.GameClass.Sorcerer] = "Sorcerer",
        [Core.Events.GameClass.Elementalist] = "Elementalist",
        [Core.Events.GameClass.Cleric] = "Cleric",
        [Core.Events.GameClass.Chanter] = "Chanter",
        [Core.Events.GameClass.Brawler] = "Brawler",
    };

    public string ClassName(Core.Events.GameClass c) => ClassNames.TryGetValue(c, out var n) ? n : "";

    public IReadOnlyDictionary<Core.Events.HitFlags, string> FlagNames { get; init; } = new Dictionary<Core.Events.HitFlags, string>
    {
        [Core.Events.HitFlags.Critical] = "Critical",
        [Core.Events.HitFlags.Back] = "Back",
        [Core.Events.HitFlags.Front] = "Front",
        [Core.Events.HitFlags.Perfect] = "Perfect",
        [Core.Events.HitFlags.Heavy] = "Smite",
        [Core.Events.HitFlags.Multi] = "Multi-hit",
        [Core.Events.HitFlags.Double] = "Double",
        [Core.Events.HitFlags.Block] = "Block",
        [Core.Events.HitFlags.Parry] = "Parry",
        [Core.Events.HitFlags.Endure] = "Endure",
        [Core.Events.HitFlags.Evade] = "Evade",
        [Core.Events.HitFlags.Dot] = "DoT",
    };

    /// <summary>"Critical · Back" in the current language.</summary>
    public string FlagsText(Core.Events.HitFlags flags) =>
        string.Join(" · ", FlagNames.Where(kv => (flags & kv.Key) != 0).Select(kv => kv.Value));

    // Skill row tooltip in the breakdown
    public string TipSkillDamage { get; init; } = "Damage";
    public string TipSkillHits { get; init; } = "Hits";
    public string TipSkillDotTicks { get; init; } = "DoT ticks";
    public string TipSkillMin { get; init; } = "Min";
    public string TipSkillAvg { get; init; } = "Avg";
    public string TipSkillMax { get; init; } = "Max";

    /// <summary>
    /// Players whose name the server has not sent yet are "#id": show them as "Templar #10388" so the class is
    /// readable at a glance.
    /// </summary>
    public string PlayerLabel(string name, Core.Events.GameClass cls) =>
        name.StartsWith('#') && ClassName(cls) is { Length: > 0 } c ? $"{c} {name}" : name;

    /// <summary>A row of the ranking: a player, or the pseudo-row of pets whose owner is unknown.</summary>
    public string CombatantLabel(uint actorId, string name, Core.Events.GameClass cls) =>
        actorId == Core.Combat.Combatant.UnknownSummonsId ? UnknownSummons : PlayerLabel(name, cls);

    public string UnknownSummons { get; init; } = "Summons (owner unknown)";
    public string UnknownSummonsTip { get; init; } =
        "Pets, spirits and skill effects (Bittercold Wind, Fire Wall …) whose caster could not be identified. Not a player: not counted in places or the player total.";

    // ---------------------------------------------------------------- boss timers
    public string TimersTitle { get; init; } = "Boss timers";
    public string TimersButton { get; init; } = "Boss timers";
    public string HkTimers { get; init; } = "Boss timers";
    public string TipTimers { get; init; } = "Boss respawn timers";
    public string TrayTimers { get; init; } = "⏱ Boss timers…";
    public string TimersHint { get; init; } =
        "Open a map's field boss list in the game (map → Exploration → field monsters) and its timers come in straight from the server. Field bosses you see die restart their countdown. Bosses of quest and sealed-area instances have no world timer and are not listed. 🔔 = notify before respawn.";
    public string FilterWatched { get; init; } = "🔔 Watched";
    public string TipWatch { get; init; } = "Notify before this boss respawns";
    public string UnknownSlotBoss { get; init; } = "Field boss #{0}";
    public string SourceGame { get; init; } = "From the in-game boss list (read at {0})";
    public string SourceMeter { get; init; } = "Measured by the meter (kills it saw)";
    public string RespawnFromGame { get; init; } = "from game";
    public string TimerAliveSince { get; init; } = "up since {0}";
    public string TimerNoTime { get; init; } = "no timer in the game";
    public string TipServer { get; init; } = "Every server runs its own bosses: these are the timers of this server (your character's, unless picked)";
    public string ServerUnknown { get; init; } = "server ?";
    public string ServerYours { get; init; } = "your character";
    public string MapNumber { get; init; } = "Map {0}";
    public string TimersEmpty { get; init; } = "No timers yet. Kill a world boss (or watch one die) and its countdown starts here.";
    public string TimerAlive { get; init; } = "ALIVE";
    public string TimerDue { get; init; } = "SHOULD BE UP";
    public string TimerSeen { get; init; } = "seen {0}";
    public string TimerSince { get; init; } = "since {0}";
    public string TimerAt { get; init; } = "at {0}";
    public string TimerKilled { get; init; } = "killed {0}";
    public string TimerFoundDead { get; init; } = "found dead {0}";
    public string TimerNeedsInterval { get; init; } = "set respawn time";
    public string TimerLearned { get; init; } = "Measured by the meter: the shortest time from a kill to the boss showing up again";
    public string TipRespawn { get; init; } = "Respawn time after a kill";
    public string RespawnUnknown { get; init; } = "respawn ?";
    public string BtnKilled { get; init; } = "Killed";
    public string TipKilled { get; init; } = "Killed just now — start the countdown";
    public string TipRemoveTimer { get; init; } = "Remove from the list";
    public string AlertLabel { get; init; } = "Notify before respawn";
    public string AlertOff { get; init; } = "off";
    public string AlertSoon { get; init; } = "{0} respawns in about {1} min ({2})";
    public string AlertNow { get; init; } = "{0} should be up now ({1})";
    public string HoursShort { get; init; } = "h";
    public string MinutesShort { get; init; } = "min";

    /// <summary>"1 h 30 min", "45 min".</summary>
    public string Duration(int minutes)
    {
        var h = minutes / 60;
        var m = minutes % 60;
        if (h == 0) return $"{m} {MinutesShort}";
        return m == 0 ? $"{h} {HoursShort}" : $"{h} {HoursShort} {m} {MinutesShort}";
    }

    // ---------------------------------------------------------------- automatic show / hide
    public string AutoShow { get; init; } = "Show by itself when a fight starts";
    public string AutoShowHint { get; init; } =
        "When a boss is fought nearby or you hit any monster. Hide it during a fight and it waits for the next one.";
    public string AutoHide { get; init; } = "Hide again after combat (s, 0 = never)";
    public string ShowOnStart { get; init; } = "Show the overlay when the meter or the game starts";

    // ---------------------------------------------------------------- overlay: columns
    public string ColPlayer { get; init; } = "PLAYER";
    public string ColDps { get; init; } = "DPS";
    public string ColDamage { get; init; } = "DAMAGE";
    public string ColShare { get; init; } = "SHARE";
    public string TipPlace { get; init; } = "Place in this fight by damage dealt";
    public string TipDps { get; init; } = "Damage per second over the fight";
    public string TipDamage { get; init; } = "Total damage dealt in this fight";
    public string TipShare { get; init; } = "Share of the whole group's damage";

    // ---------------------------------------------------------------- overlay: card
    public string LiveFight { get; init; } = "live fight";
    public string LastFight { get; init; } = "last fight";
    public string SavedFight { get; init; } = "saved fight";
    public string ThisSession { get; init; } = "this session";
    public string WaitingLabel { get; init; } = "waiting for combat";
    public string WaitingTitle { get; init; } = "Waiting for combat";
    public string WaitingDetail { get; init; } = "Hit something — the meter starts on its own";
    public string EmptyParty { get; init; } = "Your party appears here as soon as someone lands a hit.";
    public string TopHit { get; init; } = "TOP HIT";
    public string TopHitBy { get; init; } = "Biggest single hit — {0}";
    public string Defeated { get; init; } = "Defeated";
    public string UnknownBoss { get; init; } = "Unknown boss";
    /// <summary>"counted from 82% HP": the meter started (or restarted) after the boss had already lost the rest.</summary>
    public string CountedFrom { get; init; } = "counted from {0} HP";
    public string HpUnknown { get; init; } = "max HP unknown";
    public string TipRestart { get; init; } = "Restart the meter ({0}): the fight so far is saved, counting starts over";
    public string InProgress { get; init; } = "In progress";
    public string Kill { get; init; } = "Kill";
    public string Wipe { get; init; } = "Wipe";
    public string Ended { get; init; } = "Ended";
    public string OpenWorld { get; init; } = "Open world";
    public string OpenFight { get; init; } = "Open the fight";
    public string Fights { get; init; } = "Fights";
    public string NamesLater { get; init; } = "names after next loading screen";
    public string YourPlace { get; init; } = "Your place in this fight";
    public string Party { get; init; } = "party";
    public string Seconds { get; init; } = "s";
    public string SwitchLanguage { get; init; } = "Language: English → Русский";

    // ---------------------------------------------------------------- tray
    public string TrayHide { get; init; } = "Hide overlay";
    public string TrayShow { get; init; } = "Show overlay";
    public string TrayHistory { get; init; } = "📜 Fight history…";
    public string TraySettings { get; init; } = "⚙ Settings…";
    public string TrayDemo { get; init; } = "Run demo fight";
    public string TrayReplay { get; init; } = "Replay capture file…";
    public string TrayExit { get; init; } = "Exit";
    public string ClickThroughOn { get; init; } = "Click-through ON — the overlay ignores the mouse. {0} to turn it off.";
    public string ClickThroughOff { get; init; } = "Click-through OFF";

    // ---------------------------------------------------------------- overlay: menus
    public string Live { get; init; } = "Live";
    public string LiveHint { get; init; } = "follows the current fight";
    public string SessionSection { get; init; } = "THIS SESSION";
    public string SavedToday { get; init; } = "SAVED · TODAY";
    public string SavedYesterday { get; init; } = "SAVED · YESTERDAY";
    public string SavedOn { get; init; } = "SAVED · {0}";
    public string AllSaved { get; init; } = "All saved fights ({0})…";
    public string NoFights { get; init; } = "No fights yet — they are saved automatically";
    public string OpenBreakdown { get; init; } = "Open breakdown";
    public string CopyPlayer { get; init; } = "Copy {0}'s result to chat";
    public string CopyParty { get; init; } = "Copy party ranking to chat";
    public string PartyAdd { get; init; } = "Add {0} to my party (PARTY filter)";
    public string PartyRemove { get; init; } = "Take {0} out of my party (PARTY filter)";
    public string RowDamage { get; init; } = "Damage";
    public string RowHits { get; init; } = "Hits";
    public string RowCrit { get; init; } = "Crit";
    public string RowMax { get; init; } = "Max";
    public Func<int, string> Players { get; init; } = n => n == 1 ? "1 player" : $"{n} players";

    // ---------------------------------------------------------------- breakdown window
    public string TabDps { get; init; } = "DPS";
    public string TabAccuracy { get; init; } = "Accuracy";
    public string TabRotation { get; init; } = "Rotation";
    public string TabDefense { get; init; } = "Defense";
    public string TilePlace { get; init; } = "PLACE";
    public string TileDamage { get; init; } = "DMG";
    public string TileDps { get; init; } = "DPS";
    public string TileContrib { get; init; } = "CONTRIB";
    public string TileTime { get; init; } = "TIME";
    public string DpsTimeline { get; init; } = "DPS TIMELINE";
    public string ThSkill { get; init; } = "SKILL";
    public string ThHits { get; init; } = "HITS";
    public string ThDamage { get; init; } = "DAMAGE";
    public string ThDps { get; init; } = "DPS";
    public string ThAvg { get; init; } = "AVG";
    public string ThMax { get; init; } = "MAX";
    public string ThCrit { get; init; } = "CRIT";
    public string ThShare { get; init; } = "SHARE";
    public string ThBack { get; init; } = "BACK";
    public string ThFront { get; init; } = "FRONT";
    public string ThPerfect { get; init; } = "PERFECT";
    public string ThSmite { get; init; } = "SMITE";
    public string ThMulti { get; init; } = "MULTI";
    public string SortTip { get; init; } = "Sort by this column · click again to reverse";
    public string QHitsMeasured { get; init; } = "{0} hits measured";
    public string QPositional { get; init; } = "positional";
    public string QExtraHits { get; init; } = "extra hits";
    public string QBiggestHit { get; init; } = "BIGGEST HIT";
    public string DefTaken { get; init; } = "DAMAGE TAKEN";
    public string DefTakenPerSec { get; init; } = "TAKEN / S";
    public string DefDotTicks { get; init; } = "DOT TICKS";
    public string DefHits { get; init; } = "{0} hits";
    public string DefDot { get; init; } = "damage over time";
    public string DefNote { get; init; } = "Damage taken counts hits from NPCs while this fight was running. Block / parry / evade details depend on what the server reports.";
    public string RotationHint { get; init; } = "Every cast in order. Gold ring = critical hit · tile size follows damage · DoT ticks hidden.";
    public string You { get; init; } = "you";
    public string PartyDpsSuffix { get; init; } = "party";
    public string TipCopyChat { get; init; } = "Copy result to chat (one line)";
    public string TipCopyImage { get; init; } = "Copy as image";
    public string TipMinimize { get; init; } = "Minimize";
    public string TipClose { get; init; } = "Close";

    // ---------------------------------------------------------------- history window
    public string YourFights { get; init; } = "Your fights";
    public string SavedCount { get; init; } = "{0} saved";
    public string ShownOf { get; init; } = "{0} of {1}";
    public string FilterAll { get; init; } = "All";
    public string FilterBosses { get; init; } = "Bosses";
    public string FilterKills { get; init; } = "Kills";
    public string FilterMobs { get; init; } = "Mobs";
    public string FilterDungeons { get; init; } = "Dungeons";
    public string FilterPvp { get; init; } = "PvP";
    public string PvpOpponentsShort { get; init; } = "opponents";
    public string PvpTakenShort { get; init; } = "taken";
    public string ShowInOverlay { get; init; } = "Show in overlay";
    public string TipShowInOverlay { get; init; } = "Show this fight in the overlay (live returns with the next pull)";
    public string HistoryEmpty { get; init; } = "Kill a boss and it lands here automatically.";
    public string PlayersShort { get; init; } = "pl.";
    public string JustNow { get; init; } = "just now";
    public string MinutesAgo { get; init; } = "{0}m ago";
    public string HoursAgo { get; init; } = "{0}h ago";
    public string DeleteConfirm { get; init; } = "Delete \"{0}\" ({1})?";
    public string TipRefresh { get; init; } = "Refresh";
    public string TipOpenFolder { get; init; } = "Open folder";
    public string TipExport { get; init; } = "Export the fight: CSV for Excel (one row per player) or the JSON file";
    public string CompareLast { get; init; } = "Against the last try ({0}): party DPS {1}, time {2}, your DPS {3}";
    public string TipDelete { get; init; } = "Delete selected fight";
    public string TipOpenBreakdown { get; init; } = "Open the full breakdown";
    public string DamageWord { get; init; } = "damage";

    // ---------------------------------------------------------------- settings window
    public string SettingsTitle { get; init; } = "Settings";
    public string SecLanguage { get; init; } = "LANGUAGE";
    public string LanguageHint { get; init; } = "Interface, skill and monster names. Applied immediately.";
    public string SecOverlay { get; init; } = "OVERLAY";
    public string BarsRelative { get; init; } = "Bars relative to the top player";
    public string BarsRelativeHint { get; init; } = "The leader's bar is full and everyone else is sized against it. Off: bars show share of party damage.";
    public string ShowBossPanel { get; init; } = "Show boss HP bar";
    public string RowsShown { get; init; } = "Rows shown";
    public string BackgroundOpacity { get; init; } = "Background opacity";
    public string RowSize { get; init; } = "Row size";
    public string RowSizeHint { get; init; } = "Also right on the overlay: Ctrl + mouse wheel over the rows.";
    public string SecMeter { get; init; } = "METER";
    public string Measure { get; init; } = "Measure";
    public string MeasureBoss { get; init; } = "Boss only (falls back to all)";
    public string MeasureAll { get; init; } = "Everything you hit";
    public string IdleEnd { get; init; } = "End fight after idle (s)";
    public string IdleBoss { get; init; } = "… while boss alive (s)";
    public string SecHistory { get; init; } = "FIGHT HISTORY";
    public string SaveAuto { get; init; } = "Save fights automatically";
    public string WhichFights { get; init; } = "Which fights";
    public string HistBosses { get; init; } = "Bosses only";
    public string HistBossesLong { get; init; } = "Bosses + longer fights";
    public string HistAll { get; init; } = "Everything (5 s and longer)";
    public string LongerThan { get; init; } = "Longer than (s)";
    public string HistoryHint { get; init; } = "Saved fights stay pickable in the overlay (Fights menu or mouse wheel over the title) and in Fight history.";
    public string HistoryInfo { get; init; } = "{0} fights saved in {1}";
    public string SecCapture { get; init; } = "CAPTURE";
    public string NetworkAdapter { get; init; } = "Network adapter";
    public string AdapterAuto { get; init; } = "Automatic (recommended)";
    public string AdapterHint { get; init; } = "Automatic finds the adapter that carries the AION 2 connection (loopback for ping accelerators). Pick one only if your VPN hides it.";
    public string RecordPackets { get; init; } = "Record game packets to .pcap (for debugging the parser)";
    public string RecordHint { get; init; } = "Recordings contain your own game traffic only, including character names. Keep them private.";
    public string StatusPrefix { get; init; } = "Status: ";
    public string NpcapMissing { get; init; } = "Npcap not installed";
    public string NpcapNeeded { get; init; } =
        "AION2 DPS Meter reads the game's own network traffic through Npcap, a free capture driver — and it is not installed yet.\n\n" +
        "Install it from npcap.com with the default options (ExitLag and other ping boosters work with them too), then start the meter again.\n\n" +
        "Open the download page now?";
    public string SecHotkeys { get; init; } = "HOTKEYS";
    public string HkToggle { get; init; } = "Show / hide overlay";
    public string HkReset { get; init; } = "Restart meter";
    public string HkClick { get; init; } = "Click-through";
    public string HotkeysHint { get; init; } = "Format: Ctrl+Shift+D, Alt+F9 … Applied after saving.";
    public string SecData { get; init; } = "DATA";
    public string DownloadIcons { get; init; } = "Download skill icons and boss portraits";
    public string IconsHint { get; init; } = "Skill icons: official AION 2 CDN (assets.playnccdn.com). Boss portraits: MetaBot.GG (metabot.gg). Each picture is fetched once, then cached.";
    public string DataInfo { get; init; } = "Skill names: {0:#,0} · NPCs: {1:#,0} ({2:#,0} bosses) · DoT list: {3:#,0} · Maps: {4:#,0}\nTables come from GPL-3.0 projects (see data/NOTICE.md). skills.json / npcs.json in the data folder override them.";
    public string OpenDataFolder { get; init; } = "Open data folder";
    public string OpenAppFolder { get; init; } = "Open app folder";
    public string Logs { get; init; } = "Logs";
    public string Disclaimer { get; init; } = "AION2 DPS Meter only listens to your own network connection. It never reads game memory, injects anything or sends a byte to the game. Third-party tools may still be against the game's terms of service — use at your own risk.";
    public string Cancel { get; init; } = "Cancel";
    public string Save { get; init; } = "Save";

    // Updates
    public string UpdateTitle { get; init; } = "Update available";
    public string UpdateHeadline { get; init; } = "AION2 DPS Meter {0} is out";
    public string UpdateYouHave { get; init; } = "You have {0}.";
    public string UpdateReleased { get; init; } = "You have {0}. The new one was released {1}.";
    public string UpdateWhatsNew { get; init; } = "WHAT'S NEW";
    public string UpdateInstalledHint { get; init; } = "The meter closes, the installer updates it and starts it again. Settings, fight history and timers stay.";
    public string UpdatePortableHint { get; init; } = "This copy was unzipped by hand, so it cannot replace itself: download the new zip and unzip it over this folder, or switch to the installer.";
    public string UpdateNow { get; init; } = "Update";
    public string UpdateOpenPage { get; init; } = "Open download page";
    public string UpdateLater { get; init; } = "Later";
    public string UpdateSkip { get; init; } = "Skip this version";
    public string UpdateDownloading { get; init; } = "Downloading the installer… {0:0}%";
    public string UpdateStarting { get; init; } = "Starting the installer…";
    public string UpdateFailed { get; init; } = "Could not update: {0}. The new version can be downloaded from the release page.";
    public string UpdateBanner { get; init; } = "Version {0} is out — click to update";
    public string TipUpdate { get; init; } = "What's new, and update in one click";
    public string UpdateBalloon { get; init; } = "Version {0} is out. Click here to update.";
    public string UpdatedBalloon { get; init; } = "Updated to version {0}.";
    public string TrayUpdate { get; init; } = "Update to {0}…";
    public string TrayCheckUpdates { get; init; } = "Check for updates";
    public string SecUpdates { get; init; } = "UPDATES";
    public string CheckUpdatesAuto { get; init; } = "Check GitHub for new versions";
    public string UpdatesHint { get; init; } = "Shortly after start and every 2 hours. The meter only asks GitHub which version is the newest; nothing about you or your fights is sent.";
    public string AutoInstallUpdates { get; init; } = "Install updates by itself";
    public string AutoInstallHint { get; init; } = "A new version is downloaded in the background and installed when you are not playing (or after 10 minutes without a fight): the meter restarts by itself, without any window. Installed copies only.";
    public string UpdateBannerReady { get; init; } = "Update {0} is ready — it installs itself when you are not playing";
    public string UpdateReadyBalloon { get; init; } = "Version {0} is downloaded and installs itself when you are not playing. Click here to install it now.";
    public string VersionInstalled { get; init; } = "Version {0} · installed";
    public string VersionPortable { get; init; } = "Version {0} · portable (zip)";
    public string CheckNow { get; init; } = "Check now";
    public string UpdateChecking { get; init; } = "Checking…";
    public string UpToDate { get; init; } = "You have the newest version.";
    public string UpdateFound { get; init; } = "Version {0} is out.";
    public string UpdateCheckFailed { get; init; } = "Could not reach GitHub: {0}";

    private static readonly UiText Ru = new()
    {
        Code = "ru",
        LanguageName = "Русский",
        ClassNames = new Dictionary<Core.Events.GameClass, string>
        {
            [Core.Events.GameClass.Gladiator] = "Гладиатор",
            [Core.Events.GameClass.Templar] = "Страж",
            [Core.Events.GameClass.Ranger] = "Стрелок",
            [Core.Events.GameClass.Assassin] = "Убийца",
            [Core.Events.GameClass.Sorcerer] = "Волшебник",
            [Core.Events.GameClass.Elementalist] = "Заклинатель",
            [Core.Events.GameClass.Cleric] = "Целитель",
            [Core.Events.GameClass.Chanter] = "Чародей",
            [Core.Events.GameClass.Brawler] = "Кулачник",
        },
        FlagNames = new Dictionary<Core.Events.HitFlags, string>
        {
            [Core.Events.HitFlags.Critical] = "Крит",
            [Core.Events.HitFlags.Back] = "Со спины",
            [Core.Events.HitFlags.Front] = "Спереди",
            [Core.Events.HitFlags.Perfect] = "Идеальный",
            [Core.Events.HitFlags.Heavy] = "Сокрушение",
            [Core.Events.HitFlags.Multi] = "Доп. удары",
            [Core.Events.HitFlags.Double] = "Двойной",
            [Core.Events.HitFlags.Block] = "Блок",
            [Core.Events.HitFlags.Parry] = "Парирование",
            [Core.Events.HitFlags.Endure] = "Стойкость",
            [Core.Events.HitFlags.Evade] = "Уклонение",
            [Core.Events.HitFlags.Dot] = "DoT",
        },
        UnknownSummons = "Призывы (владелец неизвестен)",
        UnknownSummonsTip = "Питомцы, духи и эффекты умений (Леденящий ветер, Стена огня …), хозяина которых определить не удалось. Это не игрок: в местах и числе игроков не учитывается.",

        TimersTitle = "Таймеры боссов",
        TimersButton = "Таймеры боссов",
        HkTimers = "Таймеры боссов",
        TipTimers = "Таймеры респауна боссов",
        TrayTimers = "⏱ Таймеры боссов…",
        TimersHint = "Откройте в игре список полевых боссов карты (карта → Исследование → полевые монстры) — таймеры придут прямо с сервера. Убийство полевого босса рядом с вами перезапускает его отсчёт. У боссов квестовых и запечатанных инстансов нет общего таймера — их здесь нет. 🔔 — оповещать перед респауном.",
        FilterWatched = "🔔 Отслеживаемые",
        TipWatch = "Оповещать перед респауном этого босса",
        UnknownSlotBoss = "Полевой босс №{0}",
        SourceGame = "По списку боссов в игре (обновлено в {0})",
        SourceMeter = "Посчитано метром (по убийствам, которые он видел)",
        RespawnFromGame = "из игры",
        TimerAliveSince = "с {0}",
        TimerNoTime = "в игре нет таймера",
        TipServer = "На каждом сервере свои боссы: здесь таймеры этого сервера (вашего персонажа, если не выбран другой)",
        ServerUnknown = "сервер ?",
        ServerYours = "ваш персонаж",
        MapNumber = "Карта {0}",
        TimersEmpty = "Таймеров пока нет. Убейте полевого босса (или увидьте, как его убили) — здесь начнётся отсчёт.",
        TimerAlive = "ЖИВ",
        TimerDue = "ДОЛЖЕН БЫТЬ",
        TimerSeen = "замечен {0}",
        TimerSince = "с {0}",
        TimerAt = "в {0}",
        TimerKilled = "убит {0}",
        TimerFoundDead = "найден мёртвым {0}",
        TimerNeedsInterval = "задайте респаун",
        TimerLearned = "Измерено метром: самое короткое время от убийства до появления босса",
        TipRespawn = "Время респауна после убийства",
        RespawnUnknown = "респаун ?",
        BtnKilled = "Убит",
        TipKilled = "Убит только что — запустить отсчёт",
        TipRemoveTimer = "Убрать из списка",
        AlertLabel = "Оповещать до респауна",
        AlertOff = "выкл",
        AlertSoon = "{0} появится примерно через {1} мин ({2})",
        AlertNow = "{0} уже должен появиться ({1})",
        HoursShort = "ч",
        MinutesShort = "мин",

        AutoShow = "Показывать сам, когда начинается бой",
        AutoShowHint = "Когда рядом бьют босса или вы ударили любого моба. Если скрыть его во время боя — появится в следующем.",
        AutoHide = "Скрывать после боя через (с, 0 — нет)",
        ShowOnStart = "Показывать оверлей при запуске метра и игры",

        TipSkillDamage = "Урон",
        TipSkillHits = "Удары",
        TipSkillDotTicks = "Тики DoT",
        TipSkillMin = "Мин",
        TipSkillAvg = "Сред",
        TipSkillMax = "Макс",

        ColPlayer = "ИГРОК",
        ColDps = "УРОН/С",
        ColDamage = "ВСЕГО",
        ColShare = "ДОЛЯ",
        TipPlace = "Место в бою по нанесённому урону",
        TipDps = "Урон в секунду за время боя (DPS)",
        TipDamage = "Весь урон, нанесённый за бой",
        TipShare = "Доля от урона всей группы",

        LiveFight = "идёт бой",
        LastFight = "последний бой",
        SavedFight = "сохранённый бой",
        ThisSession = "этот сеанс",
        WaitingLabel = "ожидание боя",
        WaitingTitle = "Ожидание боя",
        WaitingDetail = "Атакуйте цель — метр запустится сам",
        EmptyParty = "Группа появится здесь после первого удара.",
        TopHit = "МАКС. УДАР",
        TopHitBy = "Самый сильный удар — {0}",
        Defeated = "Повержен",
        UnknownBoss = "Неизвестный босс",
        CountedFrom = "учтено с {0} HP",
        HpUnknown = "макс. HP неизвестен",
        TipRestart = "Перезапустить метр ({0}): бой сохранится, подсчёт начнётся заново",
        InProgress = "Идёт бой",
        Kill = "Убит",
        Wipe = "Вайп",
        Ended = "Завершён",
        OpenWorld = "Открытый мир",
        OpenFight = "Разбор боя",
        Fights = "Бои",
        NamesLater = "ники появятся после загрузки локации",
        YourPlace = "Ваше место в этом бою",
        Party = "группа",
        Seconds = "с",
        SwitchLanguage = "Язык: Русский → Українська",

        TrayHide = "Скрыть оверлей",
        TrayShow = "Показать оверлей",
        TrayHistory = "📜 История боёв…",
        TraySettings = "⚙ Настройки…",
        TrayDemo = "Демо-бой",
        TrayReplay = "Воспроизвести запись…",
        TrayExit = "Выход",
        ClickThroughOn = "Клики сквозь оверлей ВКЛ — он не реагирует на мышь. {0} — выключить.",
        ClickThroughOff = "Клики сквозь оверлей ВЫКЛ",

        Live = "Текущий бой",
        LiveHint = "следит за боем в реальном времени",
        SessionSection = "ЭТОТ СЕАНС",
        SavedToday = "СОХРАНЕНО · СЕГОДНЯ",
        SavedYesterday = "СОХРАНЕНО · ВЧЕРА",
        SavedOn = "СОХРАНЕНО · {0}",
        AllSaved = "Все сохранённые бои ({0})…",
        NoFights = "Боёв пока нет — они сохраняются автоматически",
        OpenBreakdown = "Открыть разбор",
        CopyPlayer = "Скопировать результат {0} в чат",
        CopyParty = "Скопировать рейтинг группы в чат",
        PartyAdd = "Добавить {0} в мою группу (фильтр ГРУППА)",
        PartyRemove = "Убрать {0} из моей группы (фильтр ГРУППА)",
        RowDamage = "Урон",
        RowHits = "Удары",
        RowCrit = "Крит",
        RowMax = "Макс",
        Players = n => $"{n} {RuPlural(n, "игрок", "игрока", "игроков")}",

        TabDps = "Урон",
        TabAccuracy = "Точность",
        TabRotation = "Ротация",
        TabDefense = "Защита",
        TilePlace = "МЕСТО",
        TileDamage = "УРОН",
        TileDps = "DPS",
        TileContrib = "ВКЛАД",
        TileTime = "ВРЕМЯ",
        DpsTimeline = "DPS ПО ВРЕМЕНИ",
        ThSkill = "УМЕНИЕ",
        ThHits = "УДАРЫ",
        ThDamage = "УРОН",
        ThDps = "DPS",
        ThAvg = "СРЕДН.",
        ThMax = "МАКС.",
        ThCrit = "КРИТ",
        ThShare = "ДОЛЯ",
        ThBack = "СПИНА",
        ThFront = "ФРОНТ",
        ThPerfect = "ИДЕАЛ",
        ThSmite = "СОКРУШ.",
        ThMulti = "МУЛЬТИ",
        SortTip = "Сортировать по этой колонке · ещё щелчок — в обратном порядке",
        QHitsMeasured = "ударов учтено: {0}",
        QPositional = "по позиции",
        QExtraHits = "доп. удары",
        QBiggestHit = "МАКС. УДАР",
        DefTaken = "ПОЛУЧЕНО УРОНА",
        DefTakenPerSec = "ПОЛУЧЕНО / С",
        DefDotTicks = "ТИКИ DOT",
        DefHits = "ударов: {0}",
        DefDot = "периодический урон",
        DefNote = "Полученный урон — удары от NPC за время этого боя. Детали блока / парирования / уклонения зависят от того, что присылает сервер.",
        RotationHint = "Все применения по порядку. Золотое кольцо — крит · размер плитки зависит от урона · тики DoT скрыты.",
        You = "вы",
        PartyDpsSuffix = "группа",
        TipCopyChat = "Скопировать результат в чат (одной строкой)",
        TipCopyImage = "Скопировать картинкой",
        TipMinimize = "Свернуть",
        TipClose = "Закрыть",

        YourFights = "Ваши бои",
        SavedCount = "сохранено: {0}",
        ShownOf = "{0} из {1}",
        FilterAll = "Все",
        FilterBosses = "Боссы",
        FilterKills = "Убийства",
        FilterMobs = "Мобы",
        FilterDungeons = "Подземелья",
        FilterPvp = "PvP",
        PvpOpponentsShort = "соперн.",
        PvpTakenShort = "получено",
        ShowInOverlay = "Показать в оверлее",
        TipShowInOverlay = "Показать этот бой в оверлее (с началом нового боя вернётся живой режим)",
        HistoryEmpty = "Убейте босса — бой сохранится здесь автоматически.",
        PlayersShort = "игр.",
        JustNow = "только что",
        MinutesAgo = "{0} мин назад",
        HoursAgo = "{0} ч назад",
        DeleteConfirm = "Удалить «{0}» ({1})?",
        TipRefresh = "Обновить",
        TipOpenFolder = "Открыть папку",
        TipExport = "Экспорт боя: CSV для Excel (строка на игрока) или файл JSON",
        CompareLast = "К прошлой попытке ({0}): DPS группы {1}, время {2}, ваш DPS {3}",
        TipDelete = "Удалить выбранный бой",
        TipOpenBreakdown = "Открыть полный разбор",
        DamageWord = "урона",

        SettingsTitle = "Настройки",
        SecLanguage = "ЯЗЫК",
        LanguageHint = "Интерфейс, названия умений и монстров. Применяется сразу.",
        SecOverlay = "ОВЕРЛЕЙ",
        BarsRelative = "Полосы относительно лидера",
        BarsRelativeHint = "Полоса лидера полная, остальные — пропорционально ему. Выключено: полосы показывают долю урона группы.",
        ShowBossPanel = "Показывать полосу HP босса",
        RowsShown = "Строк в списке",
        BackgroundOpacity = "Плотность фона",
        RowSize = "Размер строк",
        RowSizeHint = "Или прямо на оверлее: Ctrl + колесо мыши над строками.",
        SecMeter = "МЕТР",
        Measure = "Считать",
        MeasureBoss = "Только босса (иначе всё)",
        MeasureAll = "Всё, по чему бьёте",
        IdleEnd = "Конец боя после простоя (с)",
        IdleBoss = "… пока босс жив (с)",
        SecHistory = "ИСТОРИЯ БОЁВ",
        SaveAuto = "Сохранять бои автоматически",
        WhichFights = "Какие бои",
        HistBosses = "Только боссы",
        HistBossesLong = "Боссы + длинные бои",
        HistAll = "Все (от 5 с)",
        LongerThan = "Длиннее (с)",
        HistoryHint = "Сохранённые бои можно выбрать в оверлее (меню «Бои» или колесо мыши над названием) и в окне истории.",
        HistoryInfo = "Сохранено боёв: {0} — {1}",
        SecCapture = "ЗАХВАТ",
        NetworkAdapter = "Сетевой адаптер",
        AdapterAuto = "Автоматически (рекомендуется)",
        AdapterHint = "Автоматически выбирается адаптер с соединением AION 2 (loopback для ускорителей пинга). Выбирайте вручную, только если VPN его скрывает.",
        RecordPackets = "Записывать игровые пакеты в .pcap (для отладки)",
        RecordHint = "В записи только ваш игровой трафик, включая ники. Не публикуйте их.",
        StatusPrefix = "Статус: ",
        NpcapMissing = "Npcap не установлен",
        NpcapNeeded =
            "AION2 DPS Meter читает сетевой трафик игры через Npcap — бесплатный драйвер захвата, а он ещё не установлен.\n\n" +
            "Установите его с npcap.com с настройками по умолчанию (с ними работают и ExitLag, и другие ускорители пинга), затем запустите метр снова.\n\n" +
            "Открыть страницу загрузки?",
        SecHotkeys = "ГОРЯЧИЕ КЛАВИШИ",
        HkToggle = "Показать / скрыть оверлей",
        HkReset = "Перезапустить метр",
        HkClick = "Клики сквозь оверлей",
        HotkeysHint = "Формат: Ctrl+Shift+D, Alt+F9 … Применяется после сохранения.",
        SecData = "ДАННЫЕ",
        DownloadIcons = "Скачивать иконки умений и портреты боссов",
        IconsHint = "Иконки умений — официальный CDN AION 2 (assets.playnccdn.com), портреты боссов — MetaBot.GG (metabot.gg). Каждая картинка скачивается один раз, затем берётся из кэша.",
        DataInfo = "Умений: {0:#,0} · NPC: {1:#,0} (боссов: {2:#,0}) · DoT: {3:#,0} · Карт: {4:#,0}\nТаблицы взяты из проектов под GPL-3.0 (см. data/NOTICE.md). skills.json / npcs.json в папке data их переопределяют.",
        OpenDataFolder = "Папка данных",
        OpenAppFolder = "Папка программы",
        Logs = "Логи",
        Disclaimer = "AION2 DPS Meter только слушает ваше собственное сетевое соединение. Он не читает память игры, ничего не внедряет и не отправляет в игру ни байта. Тем не менее сторонние программы могут нарушать правила игры — используйте на свой риск.",
        Cancel = "Отмена",
        Save = "Сохранить",
        UpdateTitle = "Доступно обновление",
        UpdateHeadline = "Вышла версия AION2 DPS Meter {0}",
        UpdateYouHave = "У вас {0}.",
        UpdateReleased = "У вас {0}. Новая выпущена {1}.",
        UpdateWhatsNew = "ЧТО НОВОГО",
        UpdateInstalledHint = "Метр закроется, установщик обновит его и запустит снова. Настройки, история боёв и таймеры сохранятся.",
        UpdatePortableHint = "Эта копия распакована из zip и не может заменить себя сама: скачайте новый архив и распакуйте его поверх этой папки или перейдите на установщик.",
        UpdateNow = "Обновить",
        UpdateOpenPage = "Открыть страницу загрузки",
        UpdateLater = "Позже",
        UpdateSkip = "Пропустить эту версию",
        UpdateDownloading = "Скачивание установщика… {0:0}%",
        UpdateStarting = "Запуск установщика…",
        UpdateFailed = "Не удалось обновить: {0}. Новую версию можно скачать со страницы релиза.",
        UpdateBanner = "Вышла версия {0} — нажмите, чтобы обновить",
        TipUpdate = "Что нового — и обновление в один клик",
        UpdateBalloon = "Вышла версия {0}. Нажмите сюда, чтобы обновить.",
        UpdatedBalloon = "Метр обновлён до версии {0}.",
        TrayUpdate = "Обновить до {0}…",
        TrayCheckUpdates = "Проверить обновления",
        SecUpdates = "ОБНОВЛЕНИЯ",
        CheckUpdatesAuto = "Проверять новые версии на GitHub",
        UpdatesHint = "Вскоре после запуска и раз в 2 часа. Метр только спрашивает у GitHub номер новой версии — ничего о вас и ваших боях не отправляется.",
        AutoInstallUpdates = "Устанавливать обновления самому",
        AutoInstallHint = "Новая версия скачивается в фоне и ставится, когда вы не в игре (или после 10 минут без боя): метр перезапустится сам, без всяких окон. Только для установленной версии.",
        UpdateBannerReady = "Обновление {0} готово — установится само, когда вы не в игре",
        UpdateReadyBalloon = "Версия {0} скачана и установится сама, когда вы не в игре. Нажмите сюда, чтобы установить сейчас.",
        VersionInstalled = "Версия {0} · установлена",
        VersionPortable = "Версия {0} · без установки (zip)",
        CheckNow = "Проверить сейчас",
        UpdateChecking = "Проверка…",
        UpToDate = "У вас последняя версия.",
        UpdateFound = "Вышла версия {0}.",
        UpdateCheckFailed = "Не удалось связаться с GitHub: {0}",

        // 1 HP
        NetNoGame = "нет соединения с игрой",
        NetGameNotRunning = "игра не найдена",
        NetGameNoConnection = "игра ещё не подключена",
        NetViaAccelerator = "через ускоритель пинга",
        NetTipAccelerator = "Игра идёт через локальный ускоритель пинга (ExitLag, LagoFast …): пинг до сервера видит только он. Потери считаются по потоку игры.",
        NetPing = "пинг {0} мс",
        NetPingNoReply = "сервер не отвечает на ping",
        NetLoss = "потери {0}%",
        NetRouterLoss = "до роутера {0}%",
        NetTipServer = "Сервер игры {0}: {1}",
        NetTipPing = "пинг {0} мс (мин {1}, макс {2}, джиттер {3} мс), потеряно пингов {4}%",
        NetTipNoPing = "не отвечает на ping — потери считаются по потоку игры",
        NetTipStream = "Поток игры за минуту: {0} пакетов, потеряно и переслано {1} ({2}%)",
        NetTipStreamWait = "Поток игры: пока мало трафика для оценки",
        NetTipRouter = "Роутер {0}: {1}",
        NetAdviceHome = "Пакеты теряются ещё до роутера: Wi-Fi или кабель. Попробуйте кабель или 5 ГГц.",
        NetAdviceRoute = "Потери за пределами дома: запустите проверку сети (трей → Проверка сети), чтобы увидеть где.",
        RiftIn = "Разлом через {0}",
        RiftOpenFor = "Разлом открыт ещё {0}",
        ResetIn = "ресет через {0}",
        ScheduleTip = "Разлом: каждые 3 ч с 00:00 UTC, открыт 10 мин (следующий в {0}). Ежедневный ресет в {1}, еженедельный — {2}.",
        TraySite = "Сайт 1 HP",
        TrayNetCheck = "Проверка сети…",
        SendLogTray = "📄 Отправить лог (вылеты, ошибки)",
        LogSent = "Лог отправлен — ссылка в буфере: вставьте её (Ctrl+V) в чат.",
        AnalysisTrayStart = "● Записать для анализа",
        AnalysisTrayStop = "■ Остановить запись и отправить",
        AnalysisStartTip = "Записать для анализа: пакеты и события боя, отправляются ещё одним нажатием",
        AnalysisStopTip = "Запись {0}:{1:00} — нажмите, чтобы остановить и отправить",
        AnalysisStarted = "Идёт запись для анализа. Играйте (бой, смена пати, телепорт), потом нажмите ● ещё раз — запись уйдёт. Сама остановится через 20 мин.",
        AnalysisPacking = "Упаковываю запись…",
        AnalysisSending = "Отправляю запись",
        AnalysisSent = "Запись отправлена — ссылка в буфере: вставьте её (Ctrl+V) в чат.",
        AnalysisNoKey = "Нет ключа 1 HP (Настройки → 1 HP): zip на Рабочем столе — перетащите его в чат.",
        AnalysisFailed = "Не отправлено ({0}): zip на Рабочем столе — перетащите его в чат.",
        RecordBest = "рекорд {0}",
        RecordTip = "Ваш лучший DPS на этом боссе: {0}/с ({1}). В этом бою: {2}/с, {3}.",
        RecordNew = "новый рекорд!",
        GuildBadge = "1 HP {0}/{1}",
        GuildTip = "Ваше место среди участников 1 HP на этом боссе (лучшее убийство каждого): {0} из {1}.",
        GuildTop = " Топ {0}%.",
        GuildPersonalBest = " Новый личный рекорд на этом боссе!",
        GuildError = "Не отправлено в рейтинг 1 HP: {0}",
        GearTip = "Уровень предметов {0} · боевая мощь {1}",
        SecOneHp = "1 HP",
        OneHpKeyLabel = "Ключ оверлея",
        OneHpKeyHint = "Создайте его на guide.sulaslova.com → Рейтинг DPS и вставьте сюда. Отправляются только ваши убийства боссов: персонаж, класс, DPS, урон, длительность боя и ваше место в группе.",
        OneHpUpload = "Отправлять мои убийства боссов в рейтинг DPS 1 HP",
        OneHpGear = "Показывать уровень предметов игроков (поиск на сайте 1 HP по нику)",
        OneHpCheck = "Проверить ключ",
        OneHpKeyOk = "Ключ работает.",
        OneHpKeyBad = "Сайт не знает этот ключ: создайте новый.",
        OneHpKeyOffline = "Не удалось связаться с сайтом.",
        OneHpWithGame = "Запускать вместе с AION 2 и закрывать после игры",
        OneHpWithGameHint = "Маленький помощник стартует с Windows и открывает оверлей, когда запускается игра; оверлей закрывается примерно через 15 секунд после игры.",
        UpdateZipHint = "Оверлей закроется, его файлы заменятся новой версией, и он запустится снова. Настройки, история боёв и таймеры сохранятся.",
        NetLossBoth = "потери ↓{0}% ↑{1}%",
        NetStalls = "фризы {0}",
        NetTipUpstream = "Ваши пакеты к серверу за минуту: {0}, отправлено повторно {1} ({2}%): умения доходят до сервера с опозданием",
        NetTipStalls = "Поток от сервера замирал {0} раз(а) на 0,5 с и дольше (всего {1} с) за последнюю минуту",
        NetTipNoStalls = "За последнюю минуту поток от сервера не замирал",
        NetAdviceStalls = "Фризы без потерь пакетов: скачок задержки на маршруте или загружен сам сервер. Запустите проверку сети именно во время лага: пинг-тест покажет скачки задержки по узлам.",
        NetAdviceUpstream = "Теряются ваши пакеты к серверу: чаще всего Wi-Fi или забитый канал отдачи (синхронизация облака, стрим). Попробуйте кабель и приостановите выгрузку.",
        OneHpBossSync = "Отправлять время полевых боссов из игры на сайт 1 HP (только ваш сервер)",
        OneHpPriorityBosses = "Оповещать о приоритетных полевых боссах (★) за 10 минут, без колокольчика",
        PriorityLoot = "★ Приоритетный: полевой босс 48–51 уровня со своим Unique-сетом, в среднем ~1 предмет за убийство.",
        OneHpPartyOnly = "Только я и моя группа (игроки рядом, не состоящие в ней, скрыты)",
        TipPartyOnly = "Вне подземелий показываются только вы и ваша группа: игроки рядом, бьющие того же монстра, не попадают ни в строки, ни в общий DPS, ни в места. В подземельях и рейдах и так только ваша группа. Кого-то из группы не видно (пригласили посреди боя)? Переключите на ВСЕ, правый клик по нему → «Добавить в мою группу».",
        PartyStateOff = "Сейчас: показываются все игроки рядом (ВСЕ).",
        PartyStateSelfUnknown = "Сейчас: фильтр ещё не действует — метр не знает вашего персонажа. Смените локацию или телепортируйтесь один раз.",
        PartyStateInstance = "Сейчас: вы в подземелье, здесь и так только ваша группа.",
        PartyStateSolo = "Сейчас: вы соло — показываетесь только вы.",
        PartyStateParty = "Сейчас: ваша группа — {0}.",
        PartyOnlyChip = "ГРУППА",
        EveryoneChip = "ВСЕ",
        OneHpCompact = "Компактный оверлей (меньше шапка и строки)",
        OneHpDynamic = "Динамическое окно: вне боя — одна строка, в бою — строка на каждого, кто бьёт",
        OneHpDynamicHint = "Вне боя карточка — одна строка: ваш ник, боевая мощь и пинг. Когда вы или ваша группа бьёте моба, она раскрывается на столько строк, сколько вас, и сворачивается через 15 с после боя.",
        MiniWaiting = "Жду игру…",
        DummyRun = "Забег {0}",
        SecEvents = "ОПОВЕЩЕНИЯ О СОБЫТИЯХ",
        RunDetail = "{0} · боссы {1}/{2} · смертей {3}",
        RunCleared = "пройдено",
        RunRowTip = "{0} за весь забег\nурон {1} · {2}/с в боях\nлечение {3}\nсмертей {4}",
        PvpTitle = "⚔ PvP · убийств {0} · смертей {1}",
        PvpDetail = "ваш урон {0} · по вам {1} · всплеск {2}",
        PvpDealt = "ВАШ УРОН",
        PvpTaken = "ПО ВАМ",
        PvpRowTip = "{0}\nвы нанесли {1} ({2} ударов)\nвам нанесли {3} ({4} ударов)",
        PvpDefeated = "☠ побеждён",
        PvpKilledYou = "⚔ убил вас",
        PvpOverlayOn = "PvP-карточка: ваши соперники, пока бьётесь с игроками (Бездна)",
        SourceShared = "Из списка боссов в игре участника гильдии ({0}) — общие таймеры 1 HP",
        EventsHint = "Уведомление со звуком поверх игры (и в трее) перед началом события. Время — серверов Global.",
        EventLead = "Оповещать за (мин)",
        EventSoon = "{0} через {1} мин ({2})",
        EventNow = "{0} — начинается ({1})",
        EventsTitle = "1 HP · события",
        DeathDetail = "убил(а) вас за {0} с · {1} урона",
        DeathBadge = "разбор смерти",
        GearScoreInspect = "Осмотрите игрока в игре — здесь появится его гир скор.",
        DeathTip = "Кто бил вас за 15 с до смерти и сколько урона нанёс (петы и эффекты скиллов — вместе с владельцем). Наведите на строку — скиллы. Гир скор (GS) виден для игроков, которых вы осмотрели в игре.",
        TimerStale = "с {0} · откройте карту в игре",
        TimerStaleTip = "Это время старое: босса могли уже убить. Откройте в игре карту мира (список полевых боссов) — оверлей возьмёт из неё точное время.",
        OpenBossListHint = "Время боссов нужно обновить: в игре откройте карту → Exploration → полевые монстры на несколько секунд. Оверлей прочитает из неё точное время появления боссов вашего сервера.",
        OpenBossListShort = "📍 Откройте карту → полевые монстры: время боссов",
        TipBossMap = "На онлайн-карте (interactivemap.app): зона босса, включите «Named Bosses»",
        DummyVsBest = "рекорд {0}",
        DummyVsLast = "пред. {0}",
        DummyTip = "Манекен, забег {0}: ваш DPS {1}.\nК вашему лучшему забегу на этом манекене: {2}; к предыдущему: {3}.\nНе бейте 5 с — и следующий удар начнёт новый забег (забеги короче 10 с не считаются).",
        ThreatDanger = "Беги",
        ThreatCaution = "Сильнее",
        ThreatWeak = "Слабее",
        ThreatEven = "Равный",
        ThreatYou = "вы",
        ThreatRun = "Беги! {0} ({1}) намного сильнее: {2}",
        ThreatRunVoice = "Беги, {0} намного сильнее",
        PvpThreatOn = "PvP-цвета: красный — беги, оранжевый — сильнее, зелёный — слабее; уведомление, когда бьёт красный",
        PvpThreatHint = "Разница (его минус ваш) для красного / оранжевого / зелёного: по ГС, когда оба осмотрены, иначе по боевой мощи (она приходит для всех рядом).",
        PvpGearGaps = "ГС",
        PvpPowerGaps = "Боевая мощь",
        BuffsOn = "Ваши долгие бафы на карточке (от 10 с)",
        FramelessOn = "Без рамки: тёмная шапка и строки прямо поверх игры",
        AnimatedNamesOn = "Ники переливаются цветами класса",
        DiagTitle = "Тест вылетов (выключите одно, перезапустите метр, играйте 20 мин)",
        DiagNoOverlayOn = "Без окна поверх игры (карточка и бар босса не показываются)",
        DiagNoCaptureOn = "Без захвата трафика (Npcap не открывается, метр ничего не считает)",
        DiagNoGameScanOn = "Не искать игру и не пинговать (список процессов, соединения)",
        DiagSilentOn = "Полная тишина: только значок в трее (без горячих клавиш, интернета и запуска с игрой)",
        DiagCaptureOff = "Захват трафика выключен (тест вылетов в Настройках)",
        TabAnalysis = "Анализ скиллов",
        ThUses = "Примен.",
        ThPerUse = "За раз",
        ThBestUse = "Лучшее",
        ThPerMinute = "В мин",
        ThWhen = "Когда в бою",
        AnActiveDps = "АКТИВНЫЙ DPS",
        AnActiveTime = "наносили урон {0} ({1} боя)",
        AnPeak5 = "ПИК 5 С",
        AnPeak10 = "ПИК 10 С",
        AnPeakAt = "с {0}",
        AnSkills = "СКИЛЛОВ",
        AnUsesTotal = "~{0} применений",
        AnalysisNote = "Применения — оценка: игра присылает удары, а не касты, поэтому удары одного скилла с промежутком меньше 1,2 с считаются одним применением. Урон со временем (DoT) входит в урон скилла, но не в применения.",
        UiScale = "Масштаб интерфейса",
        TrayGroupMeter = "МЕТР",
        TrayGroupWindows = "ОКНА",
        TrayGroupTools = "🛠 Инструменты",
        TrayGroupWeb = "🌐 Сайт гильдии",
        EarningsTitle = "ДОБЫЧА",
        EarningsTray = "💰 Добыча (Ctrl+Shift+E)",
        EarningsTip = "Что вы заработали: за сессию, за последний час, за день (от сброса в 07:00 UTC). Игра сообщает кинары и другие валюты, когда они меняются. Перетащите, чтобы переместить.",
        EarningsEmpty = "Пока ничего: цифры появятся, когда игра изменит ваши кинары или другую валюту (первое изменение после запуска — точка отсчёта).",
        EarningsCurrency = "валюта",
        EarningsSession = "сессия",
        EarningsHour = "час",
        EarningsToday = "день",
        EarningsKinah = "Кинары",
        EarningsOther = "Валюта #{0}",
        EarningsBalance = "сейчас",
        EarningsSpent = "потрачено за день",
        DeathNoteTitle = "Тетрадь смерти",
        DeathNoteTray = "💀 Тетрадь смерти (Ctrl+Shift+K)",
        DeathNoteShowAll = "все, кто меня убивал (не только 2+)",
        DeathNoteEmpty = "Смертей в PvP ещё нет. Когда вас убьёт игрок, метр запишет кто, откуда и когда.",
        DeathNoteSummary = "Смертей от игроков: {0} · убийц: {1} · убивали дважды и больше: {2}",
        DeathNoteNoRepeat = "Дважды вас ещё никто не убивал. Поставьте галочку вверху, чтобы видеть всех.",
        DeathNoteLast = "последний раз {0}",
        DeathNoteWhere = "где: {0}",
        DeathNoteVictims = "убивал: {0}",
        DeathNoteKills = "убийств",
        OneHpDeathNoteOn = "Отправлять мои смерти в PvP (кто убил, где) в тетрадь смерти гильдии на сайте 1 HP",
        PartyWindowTitle = "ГРУППА",
        PartyTray = "👥 Окно группы (Ctrl+Shift+G)",
        PartyWindowEmpty = "Метр ещё не знает вас: группа появится, как только игра назовёт вашего персонажа.",
        PartyWindowFar = "далеко",
        PartyWindowTip = "Вы и ваша группа: HP, баффы и дебаффы (красная рамка), откаты под каждой строкой (ваши все, других — долгие).\nБледная строка — игра давно не присылала его HP (далеко). Перетащите, чтобы переместить.\nДля стрима: http://localhost:7799/party",
        StreamPartyHint = "Окно группы для стрима:",
        ChecklistTitle = "Чек-лист",
        ChecklistTray = "✅ Чек-лист (Ctrl+Shift+J)",
        ChecklistNoData = "Нет таблицы чек-листа (data/checklist.json).",
        ChecklistNoCharacter = "Персонаж ещё неизвестен",
        ChecklistInGame = "В игре",
        ChecklistNotInGame = "Метр ещё не видел игру — отметки для последнего персонажа",
        ChecklistFromGame = "Из игры",
        ChecklistNoResources = "Игра присылает билеты, ключи и энергию, когда вы входите персонажем (с включённым метром).",
        ChecklistDaily = "Ежедневно",
        ChecklistWeekly = "Еженедельно",
        ChecklistDoneOf = "выполнено {0} из {1}",
        ChecklistResetsIn = "сброс через {0}",
        ChecklistDone = "Готово",
        ChecklistGameHas = "в игре: {0} {1}",
        ChecklistRunsSeen = "метр видел прохождений: {0}",
        ChecklistFooter = "Считается только то, что прислала игра или что вы отметили; отметки хранятся для каждого персонажа на этом компьютере. Ежедневные сбрасываются в 07:00 UTC, еженедельные — в среду.",
        DaysShort = "д",
        MapTitle = "Карта мира",
        MapTray = "🗺 Карта мира (Ctrl+Shift+M)",
        MapCredit = "Карты и места: Aion2Data",
        MapHint = "{0} · {1} м в ширину · колёсико — зум, перетащите — сдвинуть, наведите на точку — название",
        MapTip = "Колёсико — зум, перетащите — сдвинуть. Питомцы, которые у вас есть (отмечены на карточке), бледные. Золотая точка — вы (пунктирное кольцо: примерно, по мобам вокруг).",
        MapLoading = "Загружаю картинку карты…",
        MapNoPicture = "Картинку карты не удалось загрузить (интернет?). Места показаны без неё.",
        MapNoCodec = "Windows не открывает картинку карты (WebP): установите бесплатное «Расширения для изображений WebP» из Microsoft Store. Места показаны без неё.",
        MapWhereAmI = "◎ Где я",
        MiniMapTray = "🧭 Мини-карта поверх игры (Ctrl+Shift+N)",
        MiniMapButton = "🧭 Мини-карта",
        MiniMapUnknown = "Пока неизвестно, где вы: откройте карту в игре или пролетите кибелиском (пока — Вертерон).",
        MiniMapTip = "Вы в центре, слои большой карты. Колёсико — зум, перетащите — сдвинуть, правый клик — размер и прозрачность.",
        MiniMapSize = "Размер",
        MiniMapSmall = "Маленький",
        MiniMapMedium = "Средний",
        MiniMapLarge = "Большой",
        MiniMapHuge = "Очень большой",
        MiniMapOpacity = "Прозрачность",
        MiniMapHide = "Скрыть мини-карту",
        MapPetList = "Питомцы этого семейства на этой карте — выберите одного, чтобы видеть только его точки",
        MapPetAll = "✕ Показать всех",
        MapListSearch = "Пишите, чтобы найти по названию",
        MapListSpots = "точек: {0}",
        MapGatherList = "Ресурсы этой карты — выберите один, чтобы видеть только его точки",
        MapPetShown = "{0} — {1} · точек: {2} (золотые кольца). «✕ Показать всех» — вернуть все.",
        MapNoData = "Нет таблицы карт (data/world_maps.json).",
        LayerBosses = "Полевые боссы",
        LayerDungeons = "Подземелья",
        LayerRifts = "Разломы",
        LayerKibelisks = "Кибелиски",
        LayerMonoliths = "Монолиты",
        LayerGather = "Сбор",
        LayerPets = "Души питомцев",
        LayerCubes = "Места скрытых кубов",
        UiScaleHint = "Оверлей, бар босса и радар петов; над строками: Ctrl + Shift + колёсико",
        ClickToGame = "Нажмите, чтобы вернуться в игру",
        HideBehindOn = "Скрывать метр, когда поверх игры другая программа (браузер, Discord, рабочий стол)",
        MechAlertsOn = "Большие предупреждения о механиках поверх игры (рейд Лудры: значок, что делать, что дальше)",
        MechNowStage = "СЕЙЧАС",
        MechSoonStage = "СКОРО",
        MechSoonHp = "СКОРО · при {0}%",
        MechSoonSec = "ЧЕРЕЗ {0} с",
        MechThen = "Дальше: {0}",
        MechanicsOn = "Механики боссов в бою: касты босса, что будет дальше (учится по вашим боям) и советы из гайда",
        MechNext = "Дальше: {0}",
        MechNow = "сейчас",
        MechTips = "Механики · {0}",
        MechLearning = "Учу ритм босса: после одного-двух боёв карточка подскажет, что будет дальше",
        NetPingOn = "Пинговать сервер игры и роутер (для полоски сети); обрывы соединения с игрой пишутся в лог в любом случае",
        TwoLineRowsOn = "Строки в две линии: смерти и тренд у ника, крит, GS и сервер ниже; плитки DPS / время / всего",
        ThemeLabel = "Цвета карточки",
        ThemeNames = ["Графит", "Багровая", "Изумрудная", "Фиолетовая", "Янтарная"],
        TabTaken = "Получено",
        TileTakenPs = "Получено/с",
        TileDuration = "Длительность",
        TileTotal = "Всего",
        TileHits = "Ударов",
        TabApsTip = "APS — удары в секунду: как часто каждый игрок попадает",
        DeathsTip = "Смертей в этом бою",
        TrendTip = "DPS за последние 5 секунд",
        PetRadarOn = "Пет-радар: мобы рядом, с которых падает душа питомца (данные: Aion2Data)",
        PetRadarReset = "Сбросить отметки «есть» ({0})",
        PetRadarTitle = "ДУШИ РЯДОМ",
        PetRadarTip = "{0} ({1}) — душа с {2}\nРядом: {3}\nГде водится: {4}\n\nЩёлкните: есть / нет в коллекции",
        PetRadarTray = "🐾 Пет-радар (Ctrl+Shift+P)",
        PetRadarNoCenter = "ударьте моба — радар встанет на вас",
        PetRadarWindowTip = "Мобы с душами вокруг: яркие — питомцев ещё нет, серые — уже есть.\nЦентр — моб, которого вы били последним.\nКолесо — дальность, правый клик — повернуть на четверть (под карту игры), перетащите — переместить.",
        PetRadarCount = "нет {0} · есть {1}",
        CubeRadarOn = "Скрытый куб: «Куб рядом», пока рядом скрытый куб",
        PetHave = "✓ есть",
        PetMissing = "нет",
        PetHideOwnedOn = "Пет-радар: не показывать тех, что уже есть",
        BuffEndOn = "Уведомление за 10 с до конца бафа от минуты",
        BuffEnding = "{0} заканчивается через {1} с",
        CooldownsOn = "Откаты на карточке в бою с боссом: ваши умения (от 8 с) и долгие откаты группы",
        CooldownYou = "вы",
        PartyRequestOn = "Уведомление, когда кто-то просится в группу (класс, уровень, боевая мощь)",
        PartyRequest = "Просится в группу: {0}",
        LevelShort = "ур. {0}",
        ResourcesOn = "Эфир, ключи Шуго и билеты на карточке (вне боя; подсказка — все персонажи)",
        DefHealingDone = "Лечение",
        DefHealingReceived = "Получено лечения",
        DefTakenFrom = "Урон от",
        DefHealedBy = "Лечили",
        BossBarOn = "Большая полоса HP босса вверху экрана (бои с боссами)",
        PartyDeathOn = "Звук и уведомление, когда погибает участник группы",
        VoiceOn = "Озвучивать уведомления (голос Windows)",
        PartyDied = "☠ {0} погиб",
        BusCount = "🚌 {0} убит · {1} боссов за сессию",
        ForecastEnrage = "ярость {0}",
        ForecastMissing = "+{0} DPS",
        ForecastTip = "По темпу последних 30 с ({0} DPS по боссу) он упадёт через ⏱. Ярость — от первого удара; чтобы убить до неё, нужно {1} DPS. Красное: ярость наступит раньше.",
        StreamOn = "Страница для стрима в OBS (источник «Браузер»)",
        StreamHint = "В OBS добавьте источник «Браузер» с адресом ниже (ширина 480, высота 600). Там оверлей точно такой же, как на вашем экране, прозрачный вокруг карточки. Лёгкая карточка вместо него: адрес + card (…/card, с ?idle=1 вне боя остаются ник, боевая мощь и пинг).",
        StateApiOn = "Отдавать состояние в /state (для AutoHotkey)",
        StateApiHint = "Локальный JSON-адрес с вашим персонажем и группой — здоровье, откаты, заряды, эффекты, цель — для другой программы на этом компьютере. Открывается только с 127.0.0.1, без пароля. Порт общий со страницей стрима.",
        MiniPowerTip = "Боевая мощь (из списка группы в игре или из вашего профиля на сайте 1 HP)",
        PowerTip = "Боевая мощь {0}",
    };

    private static string RuPlural(int n, string one, string few, string many)
    {
        var mod100 = n % 100;
        var mod10 = n % 10;
        if (mod100 is >= 11 and <= 14) return many;
        return mod10 switch { 1 => one, >= 2 and <= 4 => few, _ => many };
    }
}
