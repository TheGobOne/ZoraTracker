# ZORATracker review findings (open)

Latest pass (2026-11-30): six read-only agents over the whole repo including the uncommitted changes. All six reports are merged as 152 to 189. "Confirmed" means the cited lines were read again during the merge; what happens at runtime was not tried unless an entry says so.

Previous pass (2026-11-27): the unreleased 3.3.1 changes, v3.3..c375297, six read-only agents. Findings 131 and up and the 106, 107 and 111 rechecks come from it. "Confirmed" there means the lines were read again during the merge. Findings from this pass without that word were read only by an agent.

Earlier pass scope: whole repo, with the changes in v3.2..90ddeba checked first. Pass of 2026-11-27, six read-only agents, not every older file section reread (see "Not reviewed"). Line numbers are from 90ddeba and have shifted in files fixed since. "Confirmed" means the lines were read a second time during the merge. "Not rechecked" means only the agent read that code. Nothing was run in the app. 103 and up are new. Co-op is open to all severities (rule lifted 2026-11-27).

## Critical (ordinary desktop use)

None open.

## High (needs a partner, the web build or mixed settings)

None open.


## Medium

None open.

## Low and cleanup

- [x] 191: Equations' report, level 7. After a triforce goes in a stair slot, the side panel's floor item box showed a faint triangle (the covered Triforce Piece showing through). Fixed in `Z1R_Avalonia/DungeonUI.cs` (`refreshTriforceHeaderOrSlot`): the covered item view is hidden under the floor box. Confirmed in a repro: the slot is now empty. Not yet checked: the main tracker column, and a real run of the app.

- [ ] 78: `Z1R_Avalonia/Popouts.cs:393`, `:442`, `:878` (the last has moved up by about 24 lines): low confidence, not run. On Mac or Linux the popout may drop behind the main window. Not changed: needs a Mac or Linux machine to see the behavior and test a fix. To close: on Mac or Linux, open the Shop or M/C/Tri popout, click the map, and report whether the popout stays in front.

## Before the next release

None open.

## Applied, needs a live check

Avalonia self-test (`selftest.ps1 -Port`, quests 0 to 3) passed on 2026-11-30 after the pushed commits (157, 169, 188, 190, 191). Items below still need a live check unless marked otherwise.

- 190 (2026-11-30, Equations' report, uncommitted): with both stair slots filled, the stair-room hotkey opened the bottom slot even when collected, and picking the other slot's item lost it. `DungeonUI.cs` now opens the bottom uncollected stair slot; the floor-item hotkey's last fallback prefers an uncollected floor slot. Release desktop build only; no self-test case, not run in the app. To check: arrows collected in level 8's bottom stair slot, ladder uncollected in the other, press the stair-room hotkey on a room; the ladder slot should open. WPF has the same stair-room code, unchanged.

- 157 (2026-11-30, owner approved, uncommitted): `ShuffleCredits` counts tagged boxes in every mode, so a partner's tagged triforce lights its tagged level on a tracker not on Anywhere. `TrackerModel.fs` is shared with WPF. Release desktop build only; self-test case added, not run. Check live with one tracker on Anywhere and one not.

Fixed 2026-11-30, uncommitted. Release desktop and web Debug builds have 0 errors. Self-test, app, browser, live co-op, CI and WPF not run. `TrackerModel.fs` and `SaveAndLoad.fs` are shared with WPF.

Co-op (`CoopSync.cs`): check with a partner, one on Anywhere and one not.
- 152, 153: an item allowed once is kept when its new home is a refused box or a spot this tracker cannot show. Multi-use items such as heart containers are not covered. Self-test cases added.
- 154: a refused box now sends our value under the partner's version (not in hello snapshots), so they stop resending. Reads correctly for two trackers, unchecked for three. No test of the outgoing versions.
- 127: `CoopTest.cs` has shuffle steps.
- 155, 156: self-test shuffle guards repaired.

4th sword, items and saves:
- 158: saves record `FourthSwordOn`; a ZORA-made file takes the 4th sword and Progressive Items from its ZORA flags (Random keeps the slot guess); a very old save leaves 4th Sword off (owner's call). Check with a real ZORA 4th sword file.
- 159, 160, 170: one sword or family item is counted once. A hand-ticked "acquired magical sword" still gives sword level 3. Check Item Progress with Progressive Items on. Older saves with a flag then a box still count one.
- 161: a save without a level 9 triforce count keeps a pasted count.
- 171: go time counts Hidden Dungeon Numbers starting triforce pieces.
- 172: a Meat or Letter level 9 entry item counts the Item Progress flags.
- 174: level 2's second box shows as a basement in 2nd quest (owner's call).
- 169: `show_item_pickups` and `retry_only` added (flag version 24), `specZoraVersion` 2.0.3. All 51 fields match `test/flags/latest.json` in ZORA's 2.0.3 test build (upstream gh-pages `8aa0583`). 2.0.3 has no release tag yet, so recheck before a tracker release. The one renamed Z1R value (C03 value 6, Random to Tutorial) needs nothing: the tracker does not read C03. Release desktop build only; self-test cases added, not run. Rechecked 2026-11-30 for 3.3.2: gh-pages still at 8aa0583.
- 188: the "Copy bug report info" block now pastes like race info (`FlagPaste.parseRaceInfo`). The Paste Flags result calls it "Race info". Release desktop build only; self-test case added, not run.
- 173: a tile that stops being a shop drops its price. Cancelling a cave accelerator that put a shop back loses the price.
- 179: "remove inventory" also unticks map icons and all 18 starting item flags, including ones set as real starting items (owner approved map icons and the white sword).
- 187, 189: paste splice is a tested helper; race info needs a "ZORA <version>" or "Seed:" line.

UI:
- 162: dropping moved rooms keeps a partner's edits made while they were carried.
- 163: the Hidden Dungeon Numbers box swap keeps the level tag and progressive tier.
- 164: a circle toggled off no longer blocks scrolling on that tile.
- 165: Ctrl+Z gives back the cave heart or sword.
- 166: closing the app keeps the Item Progress window open for next launch.
- 176: an off-screen broadcast window position is ignored.
- 177: a corrected door repair mark is announced again.
- 180: placing vanilla any roads and the "Don't Care" buttons give cave items back.
- 181: recorder numbers read correctly on a mirrored map.
- 184: the shortcut icon path is fixed.
- 168: web room drag redraws after the drag (not opened in a browser).
- 182: web skips the Race Mode notice (not opened in a browser).
- 183: web removes the right-click dungeon name box (not opened in a browser).
- 178: the HotKeys.txt GLOBAL comment now matches the conflict check (comment only).

Build and release:
- 167: the Windows publish includes the co-op host. Fixed again 2026-11-30: the host went to a wrong folder (trailing backslash in PublishDir); a full win-x64 publish now puts Z1R_SignalRHost.exe beside the app. Host not started from the published copy.
- 185: version check job, not run on GitHub. 186: `dist/` ignored.

Closed: 175 (owner keeps the hotkey toggle).

Earlier:


- 50 (2026-11-30, `CoopSync.sendsRealLevel9Count`, uncommitted): a level 9 count of 8 from a 3.2 or later partner without a version is now taken as real. 3.1 and WPF partners are treated as before. Only this side is fixed: a released 3.2 to 3.3.1 partner still drops our 8. Release desktop build only; self-test and live co-op not run.

- 106 and 107 (2026-11-30, `CoopSync.keepOurShuffleItems`, uncommitted): a partner without spots (3.2 and older, web, Anywhere off) no longer clears our map or compass box or drops our triforce's level, and a tracker that cannot hold a map or compass empties that box and sends nothing back. The two trackers still differ on that box, with no on-screen notice, and such a partner's real edit of it is ignored. Release desktop build 0 errors; self-test and live co-op not run; web not rebuilt. Check live with a 3.2 partner and with one tracker on Anywhere and one not. Known limit, read only: a 3.2 partner counts our tagged triforce as its box's own level and may send that level as collected (`Program.cs`, DungeonTriforce case), which we would take. Released 3.3.1 and the live web build still have 106 and 107. The item-losing case (152) is fixed, see below.

- GitHub issue 44 (Intra heart not inferred after a triforce goes in the basement): a 3-slot level now counts placed items even if uncollected (`WPFUI.cs`, `othersFilled`; owner's call). Desktop build 0 errors, self-test passed for all four quests on 2026-11-28. Not reproduced in the app. Committed in dcf8803, issue closed.

Fixed findings are removed from the lists above. The Release desktop build has 0 errors. Fixed 2026-11-28, self-test passed for all four quests, web rebuilt and live at zoratracker.gg (committed in dcf8803):
- 151: the issue 46 go-time branch now also requires no missing triforce from a located dungeon (`TrackerModel.fs:2078`). Build only, not run in the app. Released in v3.3.1 and deployed to zoratracker.gg on 2026-11-28.
- 150: the "except the pinned bottom row" tip shows only on the item box menu (`CustomComboBoxes.cs`, `layoutKey == "ItemBoxAnywhere"`).
- 143: the self-test checks every tour label, not only stops with none found (`OptionsMenu.tourMissingLabels`). Renaming "Popout Windows" now fails.
- 144: the self-test covers the level picker (9 levels, 8 for a triforce), dismiss, a second box refused, the pinned bottom row under a saved layout, and the triforce hotkey.
- 145: the exe reads its version from `GlobalAssemblyInfo.fs` (`Z1R_Avalonia_Desktop.csproj`). The Release exe now shows 3.3.0.0.
The web build was checked only in the local browser pane (start screen, a 1st Quest run, no console errors). The web Debug build passed on 2026-11-30 with the uncommitted changes (0 errors, 68 warnings). The Avalonia self-test passed for quest types 0 to 3 on 2026-11-27 (after the item box change). Nothing else here has been run in the app.

Fixed 2026-11-27, build only (Release desktop, 0 errors), not run in the app:
- 131: the Anywhere item grid saves its layout under its own key (`ItemBoxAnywhere`, `CustomComboBoxes.cs` layoutKey).
- 132: a map or compass used up in another slot of the same dungeon moves from there, keeping its level (`Views.cs`, was: level picker then beep).
- 138: the Shift+drag tip says the pinned bottom row stays put under Anywhere.
- 133: the Anywhere tour text says the Triforce/map/compass row sits above custom icons, not on the bottom row.
- 134: the tour says Jump to mouse is at the top of tile menus and along the bottom of the item menu; uncheck Hide lock and hints to see it.
- 135: the "Triforce in the basement" stop says it does not apply when triforces are shuffled, and its demo is skipped then.
- 136: the tour's version-button anchor is now the prefix "v" (was "v2.", which never matched). Not checked in the app; "v" could match another control that starts with v.
- 139: a level-tagged item in the box beside the sword shows its level tag.
- 140: the shuffle popout asks a level for a Triforce Piece only when triforces are shuffled.
- 141: picking a level that another box already holds for the same item now beeps and changes nothing (item menus, hotkey, popout). Checked in the UI only, so saves and co-op apply as sent.
- 142: closed on reading, no code change. The web build refuses every save with Shuffle Type Anywhere (108), the only way a save carries a tagged triforce. A co-op partner sending one is part of 106.

Accepted without an on-screen check on 2026-11-27: the item box level picker, the triforce hotkey, and the M/C/Tri Shuffle popout with its Overworld row removed.

- c375297, tour button hover: confirmed in a headless run of the tour, not seen in the app. The "Turn Extras on/off" pointer got the same fix and was not exercised.
- ee9eb42, main-screen tour check: never run. The longer "Moving and resizing menus" text box has not been seen on screen.
- 87, 97, 116: level completion and item progress under shuffle.
- 103, 104, 105, 113, 118: item boxes and menus. Check on screen.
- 108: web refuses a desktop save that uses Shuffle Type Anywhere (error box, nothing loaded). Not opened in a browser. Web saves never write Anywhere, so they are unaffected.
- 112: flags that pick different shuffle types clear both Shuffle Type ticks, so Start asks for one.
- 125: a ZORA-made file reads its shuffle settings from its ZORA flags on load (desktop only). Two different types load as Between Levels. Not run in the app.
- 94: under Anywhere, every item box (dungeon and overworld) takes a map, compass or shuffled triforce from the item menu or a hotkey and asks which level it is for (hotkeys: triforce only, as maps and compasses have no binding). The M/C/Tri Shuffle window has no Overworld row. Check on screen.
- 80: the co-op hello and Overworld messages say the sender knows the fairy and shuffle shop markers. A partner that does not is sent none, and its tiles keep ours. Needs a live session with a 3.2 partner. A tile already holding 3 icons of theirs drops ours. An older partner stays flagged until our next reconnect, and while flagged the new markers do not sync to current partners either.
- 115: the header Triforce flag saves only the header flag, not a triforce held in a box. Save files written before this fix keep the old flag, so they still count the level after the box is cleared.
- 114, 119, 121: crash recovery, old save load, guessed heart in a spot.
- 109, 130: web, not opened in a browser.
- 110, 126: co-op, needs a live session.
- 117, 122: Item Locations on the 1Q/2Q toggle (a partner's toggle still does not rebuild it), hotkey descriptions.
- 93: right-click on a header triforce with triforces shuffled now shows the reminder and does not toggle collected.
- 128, 129: self-test code. 128 now also restores level 5's map and triforce toggles after a failure. Self-test passed on 2026-11-27.
- 123: a click in the M/C/Tri Shuffle window that redraws it now hands the keyboard back to the main window. Cause found on reading, not reproduced. Check on screen.
- 124: the 27 Anywhere spots keep their timeline and upper grid links without building hidden box views. Check the timeline in an Anywhere run.
- 60, 101, 52, 81: co-op fixes, hold on reading. Needs live co-op, one Between Levels run and one Anywhere run.
- 68: shuffle window leak, fixed on reading.
- 64, 77, 90: covered by the self-test, which passed on 2026-11-27.
- 72, 88, 91: not run in the app.
- 102: web, not opened in a browser.

Closed: 137 (no tour stop for the M/C/Tri Shuffle popout, level picker or triforce hotkey; the owner decided it is an advanced setting that needs none). 100 (`Directory.Build.Props` casing has no visible effect beyond DLL metadata on Linux). 98 (Item Locations and Anywhere spots): decided no. 120 (Anywhere box scroll): decided intended, the box keeps "?" until a level is picked.

Closed 2026-11-30: shuffle popout on-screen check (owner checked it, good).

Closed 2026-11-30: 111 (a web partner has shuffle off, so it takes no spots and sends nothing back; its map box half was fixed with 106. Read in code; the self-test guard "co-op shuffle sync" covers it, not run yet).

Cleared 2026-11-27: the format 23 flag table recheck. Local `upstream/main` is `9d086e9` "ZORA 2.0.2" and the 49 ZORA fields and `specZoraVersion` match (agent check). Out of date as of 2026-11-30, see 169.

## Not reviewed

2026-11-30 pass: nothing run on screen or in a browser, no self-test, no live co-op, WPF, web Release/AOT, Mac and Linux at runtime, parts of `WPFUI.cs` and `Graphics.cs`, `Z1R_Sync/SyncManager.cs` past the payload path, the SignalR hosts past the payload model, `Z1R_Avalonia_Sync`, and the nested folders under `Z1R_Tracker`. Paste Flags, unchecked: whether the web build raises `PastingFromClipboard` for Ctrl+V (if not, race info keeps only its first line), and the dialog closing before the clipboard read returns.

2026-11-27 pass: nothing run on screen, no self-test, no live co-op, no desktop build by the agents, web Release/AOT, Mac and Linux at runtime, the in-app update end to end, WPF, and files unchanged since v3.3 beyond callers of changed code. The web Debug build passed with 0 errors and 68 warnings, none on changed lines.

Earlier pass:

Running app, live co-op, self-test run, desktop build by the agents, web page in a browser, web Release/AOT, Mac and Linux builds, the web build's 68 warnings, WPF. Not reread in full: `Z1R_Sync`, `Z1R_Avalonia_Sync`, SignalR hosts, `CoopTest.cs`, parts of `CoopSync.cs`, `WPFUI.cs`, `OverworldItemGridUI.cs`, `OverworldMapTileCustomization.cs`, `Graphics.cs`, `PieMenus.cs`, `DrawingLayer.cs`, `Program.cs` and `SelfTest.cs`.
