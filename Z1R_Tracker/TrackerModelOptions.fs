module TrackerModelOptions

open System.Text.Json
open System.Text.Json.Serialization

type IntentionalApplicationShutdown(msg) =
    inherit System.Exception(msg)

type Bool(init) =
    let mutable v = init
    member this.Value with get() = v and set(x) = v <- x
module Overworld =
    let mutable DrawRoutes = Bool(false)
    let mutable RoutesCanScreenScroll = Bool(false)
    let mutable HighlightNearby = Bool(true)
    let mutable ShowMagnifier = Bool(true)
    let mutable AddCustomIconsToMenus = Bool(false)   // ExtraIcons-folder icons are appended to the bottom of the item-box menu and the overworld tile marker menu
    let mutable UseOldPopups = Bool(false)   // the wood sword and take-any caves show the old picture popups instead of the button boxes
    let mutable Zones = Bool(false)
    let mutable Coords = Bool(false)
    let mutable HoverZonesCoords = Bool(true)   // hovering the Zones / Coords checkboxes shows that overlay for as long as the mouse is over them
    let mutable Gettables = Bool(true)
    let mutable OpenCaves = Bool(false)
module VoiceReminders =
    let mutable DungeonFeedback = Bool(false)
    let mutable SwordHearts = Bool(false)
    let mutable CoastItem = Bool(false)
    let mutable RecorderPBSpotsAndBoomstickBook = Bool(false)  // legacy
    let mutable HaveKeyLadder = Bool(false)                     // legacy
    let mutable Blockers = Bool(false)
    let mutable DoorRepair = Bool(false)
    let mutable OverworldOverwrites = Bool(false)
    let mutable RecorderSpots = Bool(false)
    let mutable PowerBraceletSpots = Bool(false)
    let mutable BoomstickBook = Bool(false)
    let mutable HaveMagicKey = Bool(false)
    let mutable HaveLadder = Bool(false)
    let mutable RandomExtras = Bool(false)
module VisualReminders =
    let mutable DungeonFeedback = Bool(true)
    let mutable SwordHearts = Bool(true)
    let mutable CoastItem = Bool(true)
    let mutable RecorderPBSpotsAndBoomstickBook = Bool(false)  // legacy
    let mutable HaveKeyLadder = Bool(true)                     // legacy
    let mutable Blockers = Bool(true)
    let mutable DoorRepair = Bool(true)
    let mutable OverworldOverwrites = Bool(true)
    let mutable RecorderSpots = Bool(true)
    let mutable PowerBraceletSpots = Bool(true)
    let mutable BoomstickBook = Bool(true)
    let mutable HaveMagicKey = Bool(true)
    let mutable HaveLadder = Bool(true)
    let mutable RandomExtras = Bool(true)
module OverworldTilesToHide =
    let mutable Sword3 = Bool(false)
    let mutable Sword2 = Bool(false)
    let mutable Sword1 = Bool(false)
    let mutable LargeSecret = Bool(false)
    let mutable MediumSecret = Bool(false)
    let mutable SmallSecret = Bool(false)
    let mutable DoorRepair = Bool(false)
    let mutable MoneyMakingGame = Bool(false)
    let mutable TheLetter = Bool(false)
    let mutable Armos = Bool(false)
    let mutable HintShop = Bool(false)
    let mutable TakeAny = Bool(false)
    let mutable Shop = Bool(false)
    let mutable AlwaysHideMeatShops = Bool(false)
//RPT added this to the CoopSyncOptions module to allow for the ability to set the console ID for the local tracker and the target tracker.
module CoopSyncOptions = 
    let mutable MyConsoleId: string = "unspecified"
    let mutable TargetConsoleId : string = "unspecified"
    //let mutable EnableCoop: bool = false
    let mutable FunctionAppBase: string = "unspecified"
    let mutable baseNegotiateUrl: string = "/api/negotiate"
    let mutable baseSyncUpdateUrl: string = "/api/SyncUpdate"

    let NegotiateUrl () = FunctionAppBase + baseNegotiateUrl
    let SyncUpdateUrl () = FunctionAppBase + baseSyncUpdateUrl

    //Event to notify when EnableCoop changes
    let EnableCoopChanged = new Event<bool>()

    //private backing field
    let mutable private enableCoop = false

    let GetEnableCoop () = enableCoop
    //let SetEnableCoop value =
    //    if enableCoop <> value then
    //        enableCoop <- value
    //        EnableCoopChanged.Trigger(value)
    let SetEnableCoop(v: bool) =
        enableCoop <- v
        EnableCoopChanged.Trigger(v)

    let mutable IsBulkDoorInit = false

//RPT added this to support debugging for coop purposes
module DebugConfig =
    let mutable DebugMode: bool = false

    let Log message = 
        if DebugMode then
            printfn "%s" message

let mutable currentSyncSource : string option = None

let isCurrentlyApplyingRemoteUpdate () =
    currentSyncSource.IsSome

//RPT added this to check if the CoopSyncOptions module is enabled.
let isCoopEnabled () = CoopSyncOptions.GetEnableCoop()
let mutable UseBlurEffects = Bool(true)
let mutable AnimateTileChanges = Bool(true)
let mutable AnimateShopHighlights = Bool(true)
let mutable SaveOnCompletion = Bool(false)
let mutable CheckForUpdates = Bool(true)   // look for a newer GitHub release on startup
let mutable SnoopSeedAndFlags = Bool(false)
let mutable DisplaySeedAndFlags = Bool(true)
let mutable ListenForSpeech = Bool(false)
let mutable RequirePTTForSpeech = Bool(false)
let mutable PlaySoundWhenUseSpeech = Bool(true)
let mutable BOARDInsteadOfLEVEL = Bool(false)
let mutable FourthSwordEnabled = false   // per-game start-screen choice (not saved in settings): true = the 4th sword is the max sword level and the level 2 staircase box is enabled; false = magical sword is the max
// custom item-menu layouts made by Shift+dragging icons in the item-box / overworld-tile menus: menu name -> item key in each cell order ('' = empty cell)
let MenuLayouts = new System.Collections.Generic.Dictionary<string,string[]>()
let mutable UseOldPotionLetterIcons = Bool(true)   // the old potion/letter icons are always used now (no longer an option)
let mutable DisplayIconsInDungeonMap = Bool(false)
let mutable ShowDungeonHintIcons = Bool(true)
let mutable BombCandleCornerIcons = Bool(false)   // a dungeon on a bomb / candle tile gets the same corner icon as a raft / bracelet one
let mutable SaveFolder = ""   // where manual and finished-run saves go ("" = the Saves folder next to the program)
let mutable IgnoreHeartsForDungeonDim = Bool(false)   // a dungeon dims as complete without needing its heart containers collected
let mutable ShowOffTileEdges = Bool(true)   // dungeon map: a red 'no bomb' edge on each side of a room that touches an OFF tile
let mutable DungeonMapLocationHintOpacity = 0.3
let mutable ReverseScrollWheelDirection = Bool(false)
let mutable HidePopupHintAndLock = Bool(false)   // hide the tip box and lock bar on the dungeon room type / monster / floor drop menus
let mutable ShowBasementInfo = Bool(true)
let mutable DoDoorInference = Bool(true)
let mutable EnemyInference = Bool(true)
let mutable DefaultRoomPreferNonDescriptToMaybePushBlock = Bool(false)
let mutable GiveDungeonTrackerSunglasses = Bool(true)
let mutable LeftClickDragAutoInverts = Bool(false)
let mutable HintHoverTooltip = Bool(true)   // the Dead Woods / Lost Hills hint buttons show their hint in a big hover box
let mutable JumpMouseToShop = Bool(true)   // the shop flyout puts the mouse on the first shop button
let mutable JumpMouseToTakeHeart = Bool(false)   // the take any box puts the mouse on its Took Heart button
let mutable HoverShopTooltip = Bool(false)   // hovering a shop on the overworld shows its items
let mutable ShopsInMenu = Bool(false)   // the overworld tile menu gets a row of buttons for the 5 shops
let mutable OldStyleGrab = Bool(false)   // the dungeon MOVE button works like the old GRAB (click a room to pick up it and every connected room); middle click on the button switches
let mutable BookForHelpfulHints = Bool(false)
let mutable ShowMouseMagnifierWindow = Bool(false)
let mutable HideTimer = Bool(false)
let mutable RaceModeNoticeHidden = Bool(false)   // "Do not show this again" on the notice that appears at startup when Race Mode is on
let mutable ShowBroadcastWindow = Bool(false)
let mutable BroadcastWindowSize = 3
let mutable BroadcastWindowIncludesOverworldMagnifier = Bool(false)
let mutable ArchipelagoSupport = Bool(false)   // the cross-platform tracker offers the AP Item (an Archipelago multiworld item that belongs to another world) in its item and tile menus
let mutable UseOldSwordIcons = Bool(false)   // the cross-platform tracker draws the plain old sword pictures (wood, white, magical, and a checkered 4th) instead of the numbered overworld sword icons; read at startup
let mutable SmallerAppWindow = Bool(false)
let mutable RememberStartupSelection = Bool(true)   // start screen: remember the Startup Options / ZORA Extras checkboxes between runs
let mutable SavedStartupSelection = ""               // (comma separated keys of the checked ones, written when a game is started)
let mutable SmallerAppWindowScaleFactor = 2.0/3.0
let mutable ShorterAppWindow = Bool(false)
let mutable IsMuted = false
let mutable SuppressAudioForSelfTest = false   // set only by the selftest: reminders still show and log, but make no sound and speak nothing
let mutable Volume = 30
let mutable LastSeenVersionNotes = ""   // version whose About/patch notes the user has opened (version button glows until then)
let mutable GuidedTourSeen = false   // set once the user clicks Guided Tour (the button glows until then)
let mutable HideRandomExtrasHint = false   // set when the user clicks "Don't show again" on the note about Random extras (shown when the overworld comes up)
//How often should reminders fire?  In milliseconds.
let mutable ReminderFrequency = 1000
// Base interval (in minutes) for periodic reminders. Actual intervals scale proportionally.
let mutable ReminderIntervalMinutes = 5
// how often the tracker auto-saves (minutes, 1-10)
let mutable AutoSaveMinutes = 2
let mutable PreferredVoice = ""
let mutable MainWindowLT = ""
let mutable BroadcastWindowLT = ""
let mutable MainWindowScale = 0.0     // the main window's content scale (0 = never resized); the window size is saved as this scale
let mutable BroadcastWindowWH = ""    // the broadcast window's width,height
let mutable HotKeyWindowLTWH = ""
let mutable SavedCustomLevelName = ""   // the last custom LEVEL name typed (start screen or the dungeon header), brought back with Remember startup selection
let mutable ShopPricesWindowLTWH = ""   // "left,top,width,height" of the Shop Prices window
let mutable ShowRunInfoWindowLT = ""   // "left,top" of the ShowRunCustom info/error window
let mutable RemainingItemsIconScale = 1.0   // icon size in the Uncollected Items popout (ctrl+mouse wheel)
let mutable NotesFontSize = 20.0      // font size of the Notes box (the button at its bottom right changes it)
let mutable OverlayLocatorWindowLTWH = ""
let mutable MouseMagnifierWindowLTWH = ""
let mutable SpotSummaryPopout_DisplayedLT = ""
let mutable InventoryAndHeartsPopout_DisplayedLT = ""
let mutable RemainingItemsPoput_DisplayedLT = ""
let mutable ShopsPopout_DisplayedLT = ""
let mutable ShuffleItemsPopout_DisplayedLT = ""
let mutable ItemLocationsWindow_DisplayedLT = ""
let mutable ShowCustomOnStartup = false
let mutable SwapMouseButtons = false   // swap the left and right mouse buttons everywhere in the tracker (Popout Windows menu)
let mutable ItemProgressWindow_DisplayedLT = ""
let mutable DungeonSummaryTabMode = 0
let mutable PortNumber = "5000"
let mutable CoopHostSession = false
let mutable RaceMode = Bool(false)
let mutable AllowItemIconOnNonShopTile = Bool(false)
let mutable PersonalPrefMarkersEnabled = Bool(false)
let mutable AlphabetizeHintZones = Bool(true)
module PerItemReminders =
    let mutable Recorder = Bool(true)
    let mutable PowerBracelet = Bool(true)
    let mutable Boomstick = Bool(true)
    let mutable LadderInDungeon = Bool(true)
    let mutable KeyInDungeon = Bool(true)


type ReadWrite() =
    member val DrawRoutes = false with get,set
    member val RoutesCanScreenScroll = false with get,set
    member val HighlightNearby = true with get,set
    member val ShowMagnifier = true with get,set
    member val AddCustomIconsToMenus = false with get,set
    member val UseOldPopups = false with get,set
    member val MirrorOverworld = false with get,set
    member val Zones = false with get,set
    member val Coords = false with get,set
    member val HoverZonesCoords = true with get,set
    member val Gettables = true with get,set   // (same default as Overworld.Gettables, for settings files written before this key)
    member val OpenCaves = false with get,set

    member val Voice_DungeonFeedback = false with get,set
    member val Voice_SwordHearts = false with get,set
    member val Voice_CoastItem = false with get,set
    member val Voice_RecorderPBSpotsAndBoomstickBook = false with get,set
    member val Voice_HaveKeyLadder = false with get,set
    member val Voice_Blockers = false with get,set
    member val Voice_DoorRepair = false with get,set
    member val Voice_OverworldOverwrites = false with get,set

    member val Visual_DungeonFeedback = true with get,set
    member val Visual_SwordHearts = true with get,set
    member val Visual_CoastItem = true with get,set
    member val Visual_RecorderPBSpotsAndBoomstickBook = true with get,set
    member val Visual_HaveKeyLadder = true with get,set
    member val Visual_Blockers = true with get,set
    member val Visual_DoorRepair = true with get,set
    member val Visual_OverworldOverwrites = true with get,set
    member val Voice_RecorderSpots = false with get,set
    member val Voice_PowerBraceletSpots = false with get,set
    member val Voice_BoomstickBook = false with get,set
    member val Voice_HaveMagicKey = false with get,set
    member val Voice_HaveLadder = false with get,set
    member val Voice_RandomExtras = false with get,set
    member val Visual_RecorderSpots = true with get,set
    member val Visual_PowerBraceletSpots = true with get,set
    member val Visual_BoomstickBook = true with get,set
    member val Visual_HaveMagicKey = true with get,set
    member val Visual_HaveLadder = true with get,set
    member val Visual_RandomExtras = true with get,set

    member val HideOverworldTile_Sword3 = false with get,set
    member val HideOverworldTile_Sword2 = false with get,set
    member val HideOverworldTile_Sword1 = false with get,set
    member val HideOverworldTile_LargeSecret = false with get,set
    member val HideOverworldTile_MediumSecret = false with get,set
    member val HideOverworldTile_SmallSecret = false with get,set
    member val HideOverworldTile_DoorRepair = false with get,set
    member val HideOverworldTile_MoneyMakingGame = false with get,set
    member val HideOverworldTile_TheLetter = false with get,set
    member val HideOverworldTile_Armos = false with get,set
    member val HideOverworldTile_HintShop = false with get,set
    member val HideOverworldTile_TakeAny = false with get,set
    member val HideOverworldTile_Shop = false with get,set
    member val HideOverworldTile_AlwaysHideMeatShops = false with get,set

    member val UseBlurEffects = true with get,set
    member val AnimateTileChanges = true with get,set
    member val AnimateShopHighlights = true with get,set
    member val SaveOnCompletion = false with get,set
    member val CheckForUpdates = true with get,set
    member val SnoopSeedAndFlags = false with get,set
    member val DisplaySeedAndFlags = true with get,set
    member val ListenForSpeech = false with get,set
    member val RequirePTTForSpeech = false with get,set
    member val PlaySoundWhenUseSpeech = true with get,set
    member val BOARDInsteadOfLEVEL = false with get,set
    member val UseOldPotionLetterIcons = true with get,set
    member val MenuLayouts : System.Collections.Generic.Dictionary<string,string[]> = new System.Collections.Generic.Dictionary<string,string[]>() with get,set
    member val DisplayIconsInDungeonMap = false with get,set
    member val ShowDungeonHintIcons = true with get,set
    member val BombCandleCornerIcons = false with get,set
    member val SaveFolder = "" with get,set
    member val IgnoreHeartsForDungeonDim = false with get,set
    member val ShowOffTileEdges = true with get,set
    member val DungeonMapLocationHintOpacity = 0.3 with get,set
    member val ReverseScrollWheelDirection = false with get,set
    member val HidePopupHintAndLock = false with get,set
    member val IsSecondQuestDungeons = false with get,set
    member val ShowBasementInfo = true with get,set
    member val DoDoorInference = true with get,set
    member val EnemyInference = true with get,set
    member val DefaultRoomPreferNonDescriptToMaybePushBlock = false with get,set
    member val GiveDungeonTrackerSunglasses = true with get,set
    member val LeftClickDragAutoInverts = false with get,set
    member val HintHoverTooltip = true with get,set
    member val JumpMouseToShop = true with get,set
    member val JumpMouseToTakeHeart = false with get,set
    member val HoverShopTooltip = false with get,set
    member val ShopsInMenu = false with get,set
    member val OldStyleGrab = false with get,set
    member val BookForHelpfulHints = false with get,set
    member val ShowMouseMagnifierWindow = false with get,set
    member val HideTimer = false with get,set
    member val RaceModeNoticeHidden = false with get,set
    member val ShowBroadcastWindow = false with get,set
    member val BroadcastWindowSize = 3 with get,set
    member val BroadcastWindowIncludesOverworldMagnifier = false with get,set
    member val ArchipelagoSupport = false with get,set
    member val UseOldSwordIcons = false with get,set
    member val SmallerAppWindow = false with get,set
    member val RememberStartupSelection = true with get,set
    member val SavedStartupSelection = "" with get,set
    member val SmallerAppWindowScaleFactor = 2.0/3.0 with get,set
    member val ShorterAppWindow = false with get,set

    member val IsMuted = false with get, set
    member val Volume = 30 with get, set
    member val LastSeenVersionNotes = "" with get, set
    member val GuidedTourSeen = false with get, set
    member val HideRandomExtrasHint = false with get, set
    member val PreferredVoice = "" with get,set
    member val ReminderIntervalMinutes = 5 with get,set
    member val AutoSaveMinutes = 2 with get,set
    member val MainWindowLT = "" with get,set
    member val BroadcastWindowLT = "" with get,set
    member val MainWindowScale = 0.0 with get,set
    member val BroadcastWindowWH = "" with get,set
    member val HotKeyWindowLTWH = "" with get, set
    member val ShowRunInfoWindowLT = "" with get, set
    member val ShopPricesWindowLTWH = "" with get, set
    member val SavedCustomLevelName = "" with get, set
    member val RemainingItemsIconScale = 1.0 with get, set
    member val NotesFontSize = 20.0 with get, set
    member val OverlayLocatorWindowLTWH = "" with get, set
    member val MouseMagnifierWindowLTWH = "" with get, set
    member val SpotSummaryPopout_DisplayedLT = "" with get,set
    member val InventoryAndHeartsPopout_DisplayedLT = "" with get,set
    member val RemainingItemsPoput_DisplayedLT = "" with get,set
    member val ShopsPopout_DisplayedLT = "" with get,set
    member val ShuffleItemsPopout_DisplayedLT = "" with get,set
    member val ItemLocationsWindow_DisplayedLT = "" with get,set
    member val ShowCustomOnStartup = false with get,set
    member val SwapMouseButtons = false with get,set
    member val ItemProgressWindow_DisplayedLT = "" with get,set
    member val DungeonSummaryTabMode = 0 with get,set

    member val MyConsoleId = CoopSyncOptions.MyConsoleId with get,set
    member val TargetConsoleId = CoopSyncOptions.TargetConsoleId with get,set
    member val EnableCoop = CoopSyncOptions.GetEnableCoop() with get,set
    member val FunctionAppBase = CoopSyncOptions.FunctionAppBase with get,set
    member val baseNegotiateUrl = CoopSyncOptions.baseNegotiateUrl with get,set
    member val baseSyncUpdateUrl = CoopSyncOptions.baseSyncUpdateUrl with get,set
    member val NegotiateUrl = (CoopSyncOptions.FunctionAppBase + CoopSyncOptions.baseNegotiateUrl) with get
    member val SyncUpdateUrl = (CoopSyncOptions.FunctionAppBase + CoopSyncOptions.baseSyncUpdateUrl) with get

    member val PortNumber = "5000" with get,set
    member val RaceMode = false with get,set
    member val AllowItemIconOnNonShopTile = false with get,set
    member val PersonalPrefMarkersEnabled = false with get,set
    member val AlphabetizeHintZones = true with get,set
    member val PerItemRemind_Recorder = true with get,set
    member val PerItemRemind_PowerBracelet = true with get,set
    member val PerItemRemind_Boomstick = true with get,set
    member val PerItemRemind_LadderInDungeon = true with get,set
    member val PerItemRemind_KeyInDungeon = true with get,set

let mutable private cachedSettingJson = null

//I don't want to write the settings file every time a setting changes, so I'll cache the json string and only write it when it changes.
//I believe this is how we will set some settings controls to be "live" and others to be "on demand" (like save on completion).
let private writeImpl(filename) =
    let data = ReadWrite()
    data.DrawRoutes <- Overworld.DrawRoutes.Value
    data.RoutesCanScreenScroll <- Overworld.RoutesCanScreenScroll.Value
    data.HighlightNearby <- Overworld.HighlightNearby.Value
    data.ShowMagnifier <- Overworld.ShowMagnifier.Value
    data.AddCustomIconsToMenus <- Overworld.AddCustomIconsToMenus.Value
    data.UseOldPopups <- Overworld.UseOldPopups.Value
    data.Zones <- Overworld.Zones.Value
    data.Coords <- Overworld.Coords.Value
    data.HoverZonesCoords <- Overworld.HoverZonesCoords.Value
    data.Gettables <- Overworld.Gettables.Value
    data.OpenCaves <- Overworld.OpenCaves.Value

    data.Voice_DungeonFeedback <- VoiceReminders.DungeonFeedback.Value
    data.Voice_SwordHearts <-     VoiceReminders.SwordHearts.Value
    data.Voice_CoastItem <-       VoiceReminders.CoastItem.Value
    data.Voice_RecorderPBSpotsAndBoomstickBook <- VoiceReminders.RecorderPBSpotsAndBoomstickBook.Value
    data.Voice_HaveKeyLadder <-   VoiceReminders.HaveKeyLadder.Value
    data.Voice_Blockers <-        VoiceReminders.Blockers.Value
    data.Voice_DoorRepair <-      VoiceReminders.DoorRepair.Value
    data.Voice_OverworldOverwrites <- VoiceReminders.OverworldOverwrites.Value

    data.Visual_DungeonFeedback <- VisualReminders.DungeonFeedback.Value
    data.Visual_SwordHearts <-     VisualReminders.SwordHearts.Value
    data.Visual_CoastItem <-       VisualReminders.CoastItem.Value
    data.Visual_RecorderPBSpotsAndBoomstickBook <- VisualReminders.RecorderPBSpotsAndBoomstickBook.Value
    data.Visual_HaveKeyLadder <-   VisualReminders.HaveKeyLadder.Value
    data.Visual_Blockers <-        VisualReminders.Blockers.Value
    data.Visual_DoorRepair <-      VisualReminders.DoorRepair.Value
    data.Visual_OverworldOverwrites <- VisualReminders.OverworldOverwrites.Value
    data.Voice_RecorderSpots <- VoiceReminders.RecorderSpots.Value
    data.Voice_PowerBraceletSpots <- VoiceReminders.PowerBraceletSpots.Value
    data.Voice_BoomstickBook <- VoiceReminders.BoomstickBook.Value
    data.Voice_HaveMagicKey <- VoiceReminders.HaveMagicKey.Value
    data.Voice_HaveLadder <- VoiceReminders.HaveLadder.Value
    data.Voice_RandomExtras <- VoiceReminders.RandomExtras.Value
    data.Visual_RecorderSpots <- VisualReminders.RecorderSpots.Value
    data.Visual_PowerBraceletSpots <- VisualReminders.PowerBraceletSpots.Value
    data.Visual_BoomstickBook <- VisualReminders.BoomstickBook.Value
    data.Visual_HaveMagicKey <- VisualReminders.HaveMagicKey.Value
    data.Visual_HaveLadder <- VisualReminders.HaveLadder.Value
    data.Visual_RandomExtras <- VisualReminders.RandomExtras.Value

    data.HideOverworldTile_Sword3 <- OverworldTilesToHide.Sword3.Value
    data.HideOverworldTile_Sword2 <- OverworldTilesToHide.Sword2.Value
    data.HideOverworldTile_Sword1 <- OverworldTilesToHide.Sword1.Value
    data.HideOverworldTile_LargeSecret <- OverworldTilesToHide.LargeSecret.Value
    data.HideOverworldTile_MediumSecret <- OverworldTilesToHide.MediumSecret.Value
    data.HideOverworldTile_SmallSecret <- OverworldTilesToHide.SmallSecret.Value
    data.HideOverworldTile_DoorRepair <- OverworldTilesToHide.DoorRepair.Value
    data.HideOverworldTile_MoneyMakingGame <- OverworldTilesToHide.MoneyMakingGame.Value
    data.HideOverworldTile_TheLetter <- OverworldTilesToHide.TheLetter.Value
    data.HideOverworldTile_Armos <- OverworldTilesToHide.Armos.Value
    data.HideOverworldTile_HintShop <- OverworldTilesToHide.HintShop.Value
    data.HideOverworldTile_TakeAny <- OverworldTilesToHide.TakeAny.Value
    data.HideOverworldTile_Shop <- OverworldTilesToHide.Shop.Value
    data.HideOverworldTile_AlwaysHideMeatShops <- OverworldTilesToHide.AlwaysHideMeatShops.Value

    data.UseBlurEffects <- UseBlurEffects.Value
    data.AnimateTileChanges <- AnimateTileChanges.Value
    data.AnimateShopHighlights <- AnimateShopHighlights.Value
    data.SaveOnCompletion <- SaveOnCompletion.Value
    data.CheckForUpdates <- CheckForUpdates.Value
    data.SnoopSeedAndFlags <- SnoopSeedAndFlags.Value
    data.DisplaySeedAndFlags <- DisplaySeedAndFlags.Value
    data.ListenForSpeech <- ListenForSpeech.Value
    data.RequirePTTForSpeech <- RequirePTTForSpeech.Value
    data.PlaySoundWhenUseSpeech <- PlaySoundWhenUseSpeech.Value
    data.BOARDInsteadOfLEVEL <- BOARDInsteadOfLEVEL.Value
    data.UseOldPotionLetterIcons <- UseOldPotionLetterIcons.Value
    data.MenuLayouts <- new System.Collections.Generic.Dictionary<string,string[]>(MenuLayouts)
    data.DisplayIconsInDungeonMap <- DisplayIconsInDungeonMap.Value
    data.ShowDungeonHintIcons <- ShowDungeonHintIcons.Value
    data.BombCandleCornerIcons <- BombCandleCornerIcons.Value
    data.SaveFolder <- SaveFolder
    data.IgnoreHeartsForDungeonDim <- IgnoreHeartsForDungeonDim.Value
    data.ShowOffTileEdges <- ShowOffTileEdges.Value
    data.DungeonMapLocationHintOpacity <- DungeonMapLocationHintOpacity
    data.ReverseScrollWheelDirection <- ReverseScrollWheelDirection.Value
    data.HidePopupHintAndLock <- HidePopupHintAndLock.Value
    data.ShowBasementInfo <- ShowBasementInfo.Value
    data.DoDoorInference <- DoDoorInference.Value
    data.EnemyInference <- EnemyInference.Value
    data.DefaultRoomPreferNonDescriptToMaybePushBlock <- DefaultRoomPreferNonDescriptToMaybePushBlock.Value
    data.GiveDungeonTrackerSunglasses <- GiveDungeonTrackerSunglasses.Value
    data.LeftClickDragAutoInverts <- LeftClickDragAutoInverts.Value
    data.HintHoverTooltip <- HintHoverTooltip.Value
    data.JumpMouseToShop <- JumpMouseToShop.Value
    data.JumpMouseToTakeHeart <- JumpMouseToTakeHeart.Value
    data.HoverShopTooltip <- HoverShopTooltip.Value
    data.ShopsInMenu <- ShopsInMenu.Value
    data.OldStyleGrab <- OldStyleGrab.Value
    data.BookForHelpfulHints <- BookForHelpfulHints.Value
    data.ShowMouseMagnifierWindow <- ShowMouseMagnifierWindow.Value
    data.HideTimer <- HideTimer.Value
    data.RaceModeNoticeHidden <- RaceModeNoticeHidden.Value
    data.ShowBroadcastWindow <- ShowBroadcastWindow.Value
    data.BroadcastWindowSize <- BroadcastWindowSize
    data.BroadcastWindowIncludesOverworldMagnifier <- BroadcastWindowIncludesOverworldMagnifier.Value
    data.ArchipelagoSupport <- ArchipelagoSupport.Value
    data.UseOldSwordIcons <- UseOldSwordIcons.Value
    data.SmallerAppWindow <- SmallerAppWindow.Value
    data.RememberStartupSelection <- RememberStartupSelection.Value
    data.SavedStartupSelection <- SavedStartupSelection
    data.SmallerAppWindowScaleFactor <- SmallerAppWindowScaleFactor
    data.ShorterAppWindow <- ShorterAppWindow.Value
    data.IsMuted <- IsMuted
    data.Volume <- Volume
    data.LastSeenVersionNotes <- LastSeenVersionNotes
    data.GuidedTourSeen <- GuidedTourSeen
    data.HideRandomExtrasHint <- HideRandomExtrasHint
    data.PreferredVoice <- PreferredVoice
    data.ReminderIntervalMinutes <- ReminderIntervalMinutes
    data.AutoSaveMinutes <- AutoSaveMinutes
    data.MainWindowLT <- MainWindowLT
    data.BroadcastWindowLT <- BroadcastWindowLT
    data.MainWindowScale <- MainWindowScale
    data.BroadcastWindowWH <- BroadcastWindowWH
    data.HotKeyWindowLTWH <- HotKeyWindowLTWH
    data.ShowRunInfoWindowLT <- ShowRunInfoWindowLT
    data.ShopPricesWindowLTWH <- ShopPricesWindowLTWH
    data.SavedCustomLevelName <- SavedCustomLevelName
    data.NotesFontSize <- NotesFontSize
    data.RemainingItemsIconScale <- RemainingItemsIconScale
    data.OverlayLocatorWindowLTWH <- OverlayLocatorWindowLTWH
    data.MouseMagnifierWindowLTWH <- MouseMagnifierWindowLTWH
    data.SpotSummaryPopout_DisplayedLT <- SpotSummaryPopout_DisplayedLT
    data.InventoryAndHeartsPopout_DisplayedLT <- InventoryAndHeartsPopout_DisplayedLT
    data.RemainingItemsPoput_DisplayedLT <- RemainingItemsPoput_DisplayedLT
    data.ShopsPopout_DisplayedLT <- ShopsPopout_DisplayedLT
    data.ShuffleItemsPopout_DisplayedLT <- ShuffleItemsPopout_DisplayedLT
    data.ItemLocationsWindow_DisplayedLT <- ItemLocationsWindow_DisplayedLT
    data.ShowCustomOnStartup <- ShowCustomOnStartup
    data.SwapMouseButtons <- SwapMouseButtons
    data.ItemProgressWindow_DisplayedLT <- ItemProgressWindow_DisplayedLT
    data.DungeonSummaryTabMode <- DungeonSummaryTabMode
    data.MyConsoleId <- CoopSyncOptions.MyConsoleId
    data.TargetConsoleId <- CoopSyncOptions.TargetConsoleId
    data.EnableCoop <- CoopSyncOptions.GetEnableCoop()
    data.FunctionAppBase <- CoopSyncOptions.FunctionAppBase
    data.baseNegotiateUrl <- CoopSyncOptions.baseNegotiateUrl
    data.baseSyncUpdateUrl <- CoopSyncOptions.baseSyncUpdateUrl
    data.PortNumber <- PortNumber
    data.RaceMode <- RaceMode.Value
    data.AllowItemIconOnNonShopTile <- AllowItemIconOnNonShopTile.Value
    data.PersonalPrefMarkersEnabled <- PersonalPrefMarkersEnabled.Value
    data.AlphabetizeHintZones <- AlphabetizeHintZones.Value
    data.PerItemRemind_Recorder <- PerItemReminders.Recorder.Value
    data.PerItemRemind_PowerBracelet <- PerItemReminders.PowerBracelet.Value
    data.PerItemRemind_Boomstick <- PerItemReminders.Boomstick.Value
    data.PerItemRemind_LadderInDungeon <- PerItemReminders.LadderInDungeon.Value
    data.PerItemRemind_KeyInDungeon <- PerItemReminders.KeyInDungeon.Value


    let json = JsonSerializer.Serialize<ReadWrite>(data, new JsonSerializerOptions(WriteIndented=true))
    if json <> cachedSettingJson then
        // write a temp file, then swap it in, so a crash or power loss mid-write can never leave a half-written settings file
        let tmp = filename + ".tmp"
        System.IO.File.WriteAllText(tmp, json)
        if System.IO.File.Exists(filename) then System.IO.File.Replace(tmp, filename, null) else System.IO.File.Move(tmp, filename)
        cachedSettingJson <- json

let private write(filename) =
    try
        writeImpl(filename)
    with e ->
        printfn "failed to write settings file '%s':" filename
        printfn "%s" (e.ToString())
        printfn ""

let private read(filename) =
    try
        cachedSettingJson <- System.IO.File.ReadAllText(filename)
        let data = JsonSerializer.Deserialize<ReadWrite>(cachedSettingJson, new JsonSerializerOptions(AllowTrailingCommas=true))
        Overworld.DrawRoutes.Value <- data.DrawRoutes
        Overworld.RoutesCanScreenScroll.Value <- data.RoutesCanScreenScroll
        Overworld.HighlightNearby.Value <- data.HighlightNearby
        Overworld.ShowMagnifier.Value <- data.ShowMagnifier
        Overworld.AddCustomIconsToMenus.Value <- data.AddCustomIconsToMenus
        Overworld.UseOldPopups.Value <- data.UseOldPopups
        Overworld.Zones.Value <- data.Zones
        Overworld.Coords.Value <- data.Coords
        Overworld.HoverZonesCoords.Value <- data.HoverZonesCoords
        Overworld.Gettables.Value <- data.Gettables
        Overworld.OpenCaves.Value <- data.OpenCaves

        VoiceReminders.DungeonFeedback.Value <- data.Voice_DungeonFeedback
        VoiceReminders.SwordHearts.Value <-     data.Voice_SwordHearts
        VoiceReminders.CoastItem.Value <-       data.Voice_CoastItem
        VoiceReminders.RecorderPBSpotsAndBoomstickBook.Value <- data.Voice_RecorderPBSpotsAndBoomstickBook
        VoiceReminders.HaveKeyLadder.Value <-   data.Voice_HaveKeyLadder
        VoiceReminders.Blockers.Value <-        data.Voice_Blockers
        VoiceReminders.DoorRepair.Value <-      data.Voice_DoorRepair
        VoiceReminders.OverworldOverwrites.Value <- data.Voice_OverworldOverwrites

        VisualReminders.DungeonFeedback.Value <- data.Visual_DungeonFeedback
        VisualReminders.SwordHearts.Value <-     data.Visual_SwordHearts
        VisualReminders.CoastItem.Value <-       data.Visual_CoastItem
        VisualReminders.RecorderPBSpotsAndBoomstickBook.Value <- data.Visual_RecorderPBSpotsAndBoomstickBook
        VisualReminders.HaveKeyLadder.Value <-   data.Visual_HaveKeyLadder
        VisualReminders.Blockers.Value <-        data.Visual_Blockers
        VisualReminders.DoorRepair.Value <-      data.Visual_DoorRepair
        VisualReminders.OverworldOverwrites.Value <- data.Visual_OverworldOverwrites
        VoiceReminders.RecorderSpots.Value <- data.Voice_RecorderSpots
        VoiceReminders.PowerBraceletSpots.Value <- data.Voice_PowerBraceletSpots
        VoiceReminders.BoomstickBook.Value <- data.Voice_BoomstickBook
        VoiceReminders.HaveMagicKey.Value <- data.Voice_HaveMagicKey
        VoiceReminders.HaveLadder.Value <- data.Voice_HaveLadder
        VoiceReminders.RandomExtras.Value <- data.Voice_RandomExtras
        VisualReminders.RecorderSpots.Value <- data.Visual_RecorderSpots
        VisualReminders.PowerBraceletSpots.Value <- data.Visual_PowerBraceletSpots
        VisualReminders.BoomstickBook.Value <- data.Visual_BoomstickBook
        VisualReminders.HaveMagicKey.Value <- data.Visual_HaveMagicKey
        VisualReminders.HaveLadder.Value <- data.Visual_HaveLadder
        VisualReminders.RandomExtras.Value <- data.Visual_RandomExtras

        OverworldTilesToHide.Sword3.Value <- data.HideOverworldTile_Sword3
        OverworldTilesToHide.Sword2.Value <- data.HideOverworldTile_Sword2
        OverworldTilesToHide.Sword1.Value <- data.HideOverworldTile_Sword1
        OverworldTilesToHide.LargeSecret.Value <- data.HideOverworldTile_LargeSecret
        OverworldTilesToHide.MediumSecret.Value <- data.HideOverworldTile_MediumSecret
        OverworldTilesToHide.SmallSecret.Value <- data.HideOverworldTile_SmallSecret
        OverworldTilesToHide.DoorRepair.Value <- data.HideOverworldTile_DoorRepair
        OverworldTilesToHide.MoneyMakingGame.Value <- data.HideOverworldTile_MoneyMakingGame
        OverworldTilesToHide.TheLetter.Value <- data.HideOverworldTile_TheLetter
        OverworldTilesToHide.Armos.Value <- data.HideOverworldTile_Armos
        OverworldTilesToHide.HintShop.Value <- data.HideOverworldTile_HintShop
        OverworldTilesToHide.TakeAny.Value <- data.HideOverworldTile_TakeAny
        OverworldTilesToHide.Shop.Value <- data.HideOverworldTile_Shop
        OverworldTilesToHide.AlwaysHideMeatShops.Value <- data.HideOverworldTile_AlwaysHideMeatShops

        UseBlurEffects.Value <- data.UseBlurEffects
        AnimateTileChanges.Value <- data.AnimateTileChanges
        AnimateShopHighlights.Value <- data.AnimateShopHighlights
        SaveOnCompletion.Value <- data.SaveOnCompletion
        CheckForUpdates.Value <- data.CheckForUpdates
        SnoopSeedAndFlags.Value <- data.SnoopSeedAndFlags
        DisplaySeedAndFlags.Value <- data.DisplaySeedAndFlags
        ListenForSpeech.Value <- data.ListenForSpeech
        RequirePTTForSpeech.Value <- data.RequirePTTForSpeech
        PlaySoundWhenUseSpeech.Value <- data.PlaySoundWhenUseSpeech
        BOARDInsteadOfLEVEL.Value <- data.BOARDInsteadOfLEVEL
        UseOldPotionLetterIcons.Value <- true   // always the old icons now; ignore any older saved setting
        MenuLayouts.Clear()
        if not (isNull data.MenuLayouts) then
            for kv in data.MenuLayouts do MenuLayouts.[kv.Key] <- kv.Value
        DisplayIconsInDungeonMap.Value <- data.DisplayIconsInDungeonMap
        ShowDungeonHintIcons.Value <- data.ShowDungeonHintIcons
        BombCandleCornerIcons.Value <- data.BombCandleCornerIcons
        SaveFolder <- (if isNull data.SaveFolder then "" else data.SaveFolder)
        IgnoreHeartsForDungeonDim.Value <- data.IgnoreHeartsForDungeonDim
        ShowOffTileEdges.Value <- data.ShowOffTileEdges
        DungeonMapLocationHintOpacity <- max 0.05 (min 1.0 data.DungeonMapLocationHintOpacity)
        ReverseScrollWheelDirection.Value <- data.ReverseScrollWheelDirection
        HidePopupHintAndLock.Value <- data.HidePopupHintAndLock
        ShowBasementInfo.Value <- data.ShowBasementInfo
        DoDoorInference.Value <- data.DoDoorInference
        EnemyInference.Value <- data.EnemyInference
        DefaultRoomPreferNonDescriptToMaybePushBlock.Value <- data.DefaultRoomPreferNonDescriptToMaybePushBlock
        GiveDungeonTrackerSunglasses.Value <- data.GiveDungeonTrackerSunglasses
        LeftClickDragAutoInverts.Value <- data.LeftClickDragAutoInverts
        HintHoverTooltip.Value <- data.HintHoverTooltip
        JumpMouseToShop.Value <- data.JumpMouseToShop
        JumpMouseToTakeHeart.Value <- data.JumpMouseToTakeHeart
        HoverShopTooltip.Value <- data.HoverShopTooltip
        ShopsInMenu.Value <- data.ShopsInMenu
        OldStyleGrab.Value <- data.OldStyleGrab
        BookForHelpfulHints.Value <- data.BookForHelpfulHints
        ShowMouseMagnifierWindow.Value <- data.ShowMouseMagnifierWindow
        HideTimer.Value <- data.HideTimer
        RaceModeNoticeHidden.Value <- data.RaceModeNoticeHidden
        RaceMode.Value <- data.RaceMode   // (it was saved but never loaded back)
        ShowBroadcastWindow.Value <- data.ShowBroadcastWindow
        BroadcastWindowSize <- max 1 (min 3 data.BroadcastWindowSize)
        BroadcastWindowIncludesOverworldMagnifier.Value <- data.BroadcastWindowIncludesOverworldMagnifier
        ArchipelagoSupport.Value <- data.ArchipelagoSupport
        UseOldSwordIcons.Value <- data.UseOldSwordIcons
        SmallerAppWindow.Value <- data.SmallerAppWindow
        RememberStartupSelection.Value <- data.RememberStartupSelection
        SavedStartupSelection <- (if data.SavedStartupSelection = null then "" else data.SavedStartupSelection)
        SmallerAppWindowScaleFactor <- data.SmallerAppWindowScaleFactor
        ShorterAppWindow.Value <- data.ShorterAppWindow
        IsMuted <- data.IsMuted
        Volume <- max 0 (min 100 data.Volume)
        LastSeenVersionNotes <- (if data.LastSeenVersionNotes = null then "" else data.LastSeenVersionNotes)
        GuidedTourSeen <- data.GuidedTourSeen
        HideRandomExtrasHint <- data.HideRandomExtrasHint
        PreferredVoice <- data.PreferredVoice
        ReminderIntervalMinutes <- max 1 (min 60 data.ReminderIntervalMinutes)
        AutoSaveMinutes <- (if data.AutoSaveMinutes < 1 then 2 else min 10 data.AutoSaveMinutes)
        MainWindowLT <- data.MainWindowLT
        BroadcastWindowLT <- data.BroadcastWindowLT
        MainWindowScale <- (if data.MainWindowScale >= 0.4 && data.MainWindowScale <= 4.0 then data.MainWindowScale else 0.0)
        BroadcastWindowWH <- (if data.BroadcastWindowWH = null then "" else data.BroadcastWindowWH)
        HotKeyWindowLTWH <- data.HotKeyWindowLTWH
        ShowRunInfoWindowLT <- (if isNull data.ShowRunInfoWindowLT then "" else data.ShowRunInfoWindowLT)
        ShopPricesWindowLTWH <- (if isNull data.ShopPricesWindowLTWH then "" else data.ShopPricesWindowLTWH)
        SavedCustomLevelName <- (if isNull data.SavedCustomLevelName then "" else data.SavedCustomLevelName)
        RemainingItemsIconScale <- (if data.RemainingItemsIconScale >= 0.5 && data.RemainingItemsIconScale <= 8.0 then data.RemainingItemsIconScale else 1.0)
        NotesFontSize <- (if data.NotesFontSize >= 8.0 && data.NotesFontSize <= 72.0 then data.NotesFontSize else 20.0)
        OverlayLocatorWindowLTWH <- data.OverlayLocatorWindowLTWH
        MouseMagnifierWindowLTWH <- data.MouseMagnifierWindowLTWH
        SpotSummaryPopout_DisplayedLT <- data.SpotSummaryPopout_DisplayedLT
        InventoryAndHeartsPopout_DisplayedLT <- data.InventoryAndHeartsPopout_DisplayedLT
        RemainingItemsPoput_DisplayedLT <- data.RemainingItemsPoput_DisplayedLT
        ShopsPopout_DisplayedLT <- data.ShopsPopout_DisplayedLT
        ShuffleItemsPopout_DisplayedLT <- (if isNull data.ShuffleItemsPopout_DisplayedLT then "" else data.ShuffleItemsPopout_DisplayedLT)
        ItemLocationsWindow_DisplayedLT <- (if isNull data.ItemLocationsWindow_DisplayedLT then "" else data.ItemLocationsWindow_DisplayedLT)
        ShowCustomOnStartup <- data.ShowCustomOnStartup
        SwapMouseButtons <- data.SwapMouseButtons
        ItemProgressWindow_DisplayedLT <- (if isNull data.ItemProgressWindow_DisplayedLT then "" else data.ItemProgressWindow_DisplayedLT)
        DungeonSummaryTabMode <- data.DungeonSummaryTabMode
        PortNumber <- (if System.String.IsNullOrWhiteSpace(data.PortNumber) then "5000" else data.PortNumber)   // (it was saved but never loaded back)

        AllowItemIconOnNonShopTile.Value <- data.AllowItemIconOnNonShopTile
        PersonalPrefMarkersEnabled.Value <- false   // feature removed; ignore any old saved value
        AlphabetizeHintZones.Value <- data.AlphabetizeHintZones
        PerItemReminders.Recorder.Value <- data.PerItemRemind_Recorder
        PerItemReminders.PowerBracelet.Value <- data.PerItemRemind_PowerBracelet
        PerItemReminders.Boomstick.Value <- data.PerItemRemind_Boomstick
        PerItemReminders.LadderInDungeon.Value <- data.PerItemRemind_LadderInDungeon
        PerItemReminders.KeyInDungeon.Value <- data.PerItemRemind_KeyInDungeon

        CoopSyncOptions.MyConsoleId <- data.MyConsoleId
        CoopSyncOptions.TargetConsoleId <- data.TargetConsoleId
        //CoopSyncOptions.SetEnableCoop(data.EnableCoop)
        CoopSyncOptions.FunctionAppBase <- data.FunctionAppBase
        CoopSyncOptions.baseNegotiateUrl <- data.baseNegotiateUrl
        CoopSyncOptions.baseSyncUpdateUrl <- data.baseSyncUpdateUrl

    with e ->
        cachedSettingJson <- null
        printfn "Unable to read settings file '%s':" filename 
        if System.IO.File.Exists(filename) then
            printfn "That file does exist on disk, but could not be read.  Here is the error detail:"
            printfn "%s" (e.ToString())
            printfn ""
            printfn "If you were intentionally hand-editing the .json settings file, you may have made a mistake."
            printfn ""
            // (a settings file cut short by a crash or power loss used to stop the app from starting at all: keep the broken file as .bad and start with defaults instead)
            let backup = filename + ".bad-" + System.DateTime.Now.ToString("yyyyMMdd-HHmmss")   // (a new name each time, so an earlier backup is never overwritten)
            try
                System.IO.File.Copy(filename, backup, false)
                printfn "The broken settings file was saved as '%s' and %s will start with default settings." backup OverworldData.ProgramNameString
                printfn ""
                writeImpl(filename)
            with e2 ->
                printfn "Could not set the broken settings file aside: %s" (e2.ToString())
                raise <| IntentionalApplicationShutdown "Intentional application shutdown: failed to read settings file data."
        else
            printfn "Perhaps this is your first time using '%s' on this machine?" OverworldData.ProgramNameString
            printfn "A default settings file will be created for you..."
            try
                writeImpl(filename)
                printfn "... The settings file has been successfully created."
            with e ->
                printfn "... Failed to write settings file.  Perhaps there is an issue with the file location?"
                printfn "'Filename'='%s'" filename
                printfn "Here is more information about the problem:"
                printfn "%s" (e.ToString())
                printfn ""

let mutable private settingsFile = null

/// The folder that holds Z1R_Tracker_settings.json. Null (the default, and what the WPF tracker uses) means the program's own folder.
/// A host that cannot write there (a macOS .app bundle, a Linux install under /opt) sets it once at startup, before readSettings.
let mutable settingsDirectory : string = null
let private settingsFilePath() =
    let dir = if System.String.IsNullOrEmpty(settingsDirectory) then System.AppDomain.CurrentDomain.BaseDirectory else settingsDirectory
    System.IO.Path.Combine(dir, "Z1R_Tracker_settings.json")

let readSettings() =
    if settingsFile = null then
        settingsFile <- settingsFilePath()
    read(settingsFile)
let writeSettings() =
    if settingsFile = null then
        settingsFile <- settingsFilePath()
    write(settingsFile)


