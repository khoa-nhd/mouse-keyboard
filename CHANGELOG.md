# Changelog

All notable changes to KeyboardMouse are listed here. Format based on
[Keep a Changelog](https://keepachangelog.com).

## [1.10.3] - 2026-11-29

### Removed
- The MIT licence: the LICENSE file is gone, and the guide window no longer
  mentions a licence in the About page or the footer.

## [1.10.3] - 2026-11-29

### Changed
- Keys: picking an action for a key from the list no longer swaps keys. The
  action that was on that key goes straight to **No key**, and the picked
  action's old key becomes empty. Dragging a key onto another key still swaps.
  Mouse mode always keeps a key, so it still swaps.

### Fixed
- The Grid action was called "Grid key 1" in messages and showed the grid
  key description in the No key list.

## [1.10.2] - 2026-11-29

### Changed
- The tray icons are grey too, matching the app icon and the guide window:
  mid grey while mouse mode is on, light grey while it is off.

## [1.10.1] - 2026-11-29

### Fixed
- Overview: the I J K L keys sit in the middle of the glowing triangle, with
  a lighter outline instead of a heavy black ring.
- Keys: after scrolling, the layout note under the key details no longer
  slides over the action picker. The whole side column now stays in place.

## [1.10.0] - 2026-11-29

### Changed
- **New look for the guide window.** A black-and-white design with hairline
  rules, light and dark modes that follow Windows, and monospace labels.
- **New layout.** The side bar is gone: a top bar holds the status, a search
  box and a power menu (Restart, Check for updates, Shutdown), with tabs for
  Overview, Keys, Power moves, Practice and Settings underneath.
  - Keys: the keyboard spans the page and the key details stay on the right.
    Grid keys, Hint characters and Quick reference have their own sub-tabs.
  - Power moves: the smaller moves are one table instead of six cards.
  - Settings: grouped into General, Grid & hints, Pointer, Screen border,
    Auto clicker, Advanced and About, with a list on the left to jump between
    them. About moved here from its own page.
- **Search** (press `/`): finds pages, settings, power moves and every action
  with the key it is on.
- The logo and app icon are now grey to match.

## [1.9.6] - 2026-11-29

### Fixed
- **G could not close the grid.** G was one of the letters in the cell codes,
  so closing took Ctrl + G. The Grid key is now never used in a code, so
  pressing it alone closes the grid (Ctrl + G still works). The codes are
  written with the other keys, and more keys are borrowed when needed.

## [1.9.5] - 2026-11-27

### Changed
- Settings: the Grid style choices are now just **Recursive** and **Grid**.
  The old "4-letter codes" label was out of date after codes went to three
  letters.

## [1.9.4] - 2026-11-27

(The v1.9.3 tag was pushed by mistake on the 1.9.2 code and has no release.)

### Fixed
- **No key did anything while a keyboard remapper (kanata, AutoHotkey, ...)
  was running.** A remapper swallows every key you type and sends it again,
  so every key reached KeyboardMouse marked as injected, and injected keys
  were all ignored. Now only the app's own output is ignored: it is tagged,
  and keys re-sent by other programs count as typing.

### Changed
- **Codes grid: three letters per cell instead of four**, with the same
  number of cells. The screen is cut into a few blocks: the first letter
  picks the block, the second the column in it, the third the row. When a
  big monitor has more cells than the ten grid keys can reach, extra keys
  (Q W E R ...) join the codes instead of the grid getting coarser.

## [1.9.2] - 2026-11-26

### Fixed
- **Caps Lock and mouse control did nothing while the KeyboardMouse window
  was in front.** The raw keyboard input that the 1.9.0 watchdog listened to
  stopped the keyboard hook from being called whenever the app's own window
  had focus. Raw input is gone; the watchdog now only reads which keys
  Windows reports as held, and reinstalls the hook after three fresh key
  presses that the hook never heard. It still sends no input of its own.
- The Keys page keyboard no longer runs off the edge of a small window: keys
  shrink to fit, and on very small windows the action names hide (hover a
  key to see it).

### Changed
- **No key** sits right under the keyboard, with a Hide / Show button. A
  hidden box opens by itself while you drag.
- Shorter drag hint: drag a key onto another key to move it, drag it off the
  keyboard to remove it.

## [1.9.1] - 2026-11-26

### Fixed
- **Keys stopped working now and then, and mouse mode would not turn on.**
  The 1.9.0 hook watchdog mistook ordinary timing for a dead keyboard hook
  and reinstalled the hook every few seconds while the guide was open. It now
  needs three real key presses in a row that the hook never saw, ignores
  fake keys and elevated windows, and reinstalls at most every 30 s.
- The Start page demo broke once the movement keys were changed.
- The backslash key showed as two backslashes.

### Changed
- **Drag and drop keys.** On the Keys page every action is a tile on its key:
  drag it to another key to move it (two actions swap), drag it off the
  keyboard or into the new **No key** box to take its key away, and drag a
  tile from No key onto a key to give it that key. The action table is gone.
  The keyboard now also shows the number row and `[ ] \`.

### Added
- The log notes slow key handlers and UI-thread stalls, which are what make
  Windows drop a keyboard hook.

## [1.9.0] - 2026-11-26

### Added
- **Edit keys on the Keys page.** Click any key on the keyboard and pick what
  it does from a list (or set it to do nothing). A table under the keyboard
  shows every action, its key, and which actions have no key yet, with
  Assign / reset / unbind buttons. Grid keys and hint characters moved there too.
- **Left-hand layout.** The Keys page switches between *Right hand* (I J K L,
  as before) and *Left hand*: move with W A S D, Q/E back/forward, layers on
  ; L K, right click J, edit keys on Z X C V, and the 3 x 3 grid on
  Q W E / A S D / Z X C. Stored as `keys.hand`.
- **Check for updates** button in the side bar, under Restart app.

### Changed
- The quick reference and the guide texts follow your current keys.
- The per-key list is gone from Settings; keys live on the Keys page.
- The guide is English only; the language switch is gone.

### Fixed
- **Sleep and the screen saver.** The keyboard hook watchdog no longer sends
  any input. It now notices a removed hook by comparing it with raw keyboard
  input, so nothing the app does can reset the Windows idle timer.

## [1.8.2] - 2026-11-26

### Fixed
- **The PC can sleep again while the app runs.** The keyboard hook watchdog
  injected an ignored key every 5 s while the keyboard was idle, and Windows
  counts injected input as activity, so sleep and the screen saver never
  kicked in. The watchdog now pokes only after real input since its last poke.

## [1.8.1] - 2026-11-26

### Added
- **Hint area setting.** Settings > General > *Hint area* picks where H looks:
  the window you are in, the whole screen the pointer is on (default), or every
  screen. Stored as `hint.scanScope`.

### Changed
- Settings files from older versions still held their old default, the window
  in front, and there was no way to change it. They move to the whole screen
  once; choosing *Window* afterwards is kept.

### Fixed
- **Hint labels no longer cover each other.** A label whose spot is taken moves
  to a free spot on or beside its control, and stays put while you type. A row
  and the link filling it get one label instead of two.
- **Hidden controls are really left out now.** The 1.8.0 check for controls a
  window draws over (Chrome's collapsed tab strip, a hidden tab-group bar) never
  took effect; it does now. Window caption buttons are kept.
- **Hover-only buttons** (invisible until the pointer is over their row) no
  longer get labels.
- **A window no longer loses all its labels** when Windows briefly refuses to
  read it; the read is retried.


### Added
- **Hint label and grid looks.** Settings > General has two new pickers with a
  live preview of each style. *Hint label look*: Original yellow (default),
  Blue bubble, Blue outline, White glass, Round badge, Hanging tag, Deep purple
  and Keycap. *Grid look* for the 3 x 3 grid: Original (default), Frosted glass,
  Spotlight, Thin lines, Floating cards, Bubbles, Keyboard pattern and Glow
  border. In settings.json these are `hint.style` and `grid.theme`; an unknown
  value falls back to the original look. The 4-letter code grid keeps its look.
- **H toggles hints.** Pressing H again closes the labels, also while the scan
  is still running. (If your hint alphabet contains the letter, it stays a label
  letter.)

### Fixed
- **No more hints on things you cannot see.** Elements of windows that are
  covered by another window, scrolled out of their own window, or drawn over by
  their own window (such as Chrome's collapsed vertical tab strip) no longer get
  labels. A partly covered control is clicked on its visible part.
- **Every visible control gets a hint.** Large apps (Electron, Chrome, VS Code)
  are read several times faster, so they no longer run past the scan deadline and
  lose all their labels; controls that only toggle, select or expand are labelled
  too.
- **The pixel detector stops labelling text.** Words, letters, math symbols and
  list bullets were taken for buttons; on a document page the false labels drop
  from about 67 to a handful. Big unnamed page sections that report themselves as
  clickable are no longer labelled either.
- The pointer dot, the screen border and the hint labels are left out of the
  screenshot the pixel detector reads (Windows 10 2004 and later).

## [1.7.0] - 2026-11-26

### Added
- **The recursive grid is back, and it is the default.** G lays a 3 x 3 grid over
  the monitor with one key per cell (`U I O / J K L / M , .`). Each key moves the
  pointer to the centre of that cell and splits the cell into the next 3 x 3, so
  three keys reach any spot; after the last level the grid closes with the
  pointer parked there. It never clicks on its own: Space clicks (Shift + Space
  or Enter for a right click), Backspace goes up a level, Tab or G stops here,
  N starts over on the next monitor and Esc puts the pointer back. The overlay
  dims everything outside the current level and shows the levels left as dots.
- **Grid style setting.** Settings > General has a **Grid style** switch between
  *Recursive 3 x 3* and *4-letter codes* (the flat grid of v1.5 - v1.6), plus
  **Grid levels** (2 - 5) for the recursive grid. In settings.json these are
  `grid.style` (`"recursive"` or `"codes"`), `grid.maxDepth` (1 - 5) and
  `grid.recursiveKeys`.
- **The nine cell keys are remappable** in the keymap, on a 3 x 3 pad that shows
  while the recursive style is on (the ten code keys show for the code style).
  The Power moves demo and the help texts follow the chosen style.

### Changed
- Upgrading switches G to the recursive grid. To keep the four-key code grid,
  pick *4-letter codes* under Settings > General > Grid style.

## [1.6.1] - 2026-11-13

### Changed
- **The grid overlay is much more see-through**, so the screen behind it stays
  readable while you pick a cell: the backdrop drops from 46% to 24% opacity, the
  column tints and grid lines fade with it, and the four-letter codes keep their
  drop shadow (a darker one on the cells that still match) so they stay crisp on
  light and dark content alike.

## [1.6.0] - 2026-11-13

### Changed
- **The grid adapts to the monitor.** Instead of always 28 x 18 cells, the
  lattice keeps a cell at about the size of the old default, so a bigger screen
  is divided into more cells: 1920 x 1200 stays 28 x 18, 2560 x 1440 becomes
  37 x 22, 4K becomes 56 x 32, and a small 1280 x 800 screen 19 x 12. Each axis
  tops out at 100, the most a four-key code can address. `grid.adaptToScreen`
  (default on) controls it; with it off, `grid.columns` and `grid.rows` are used
  exactly. The lattice is recomputed per monitor, so `N` re-sizes it too.

## [1.5.3] - 2026-11-10

### Changed
- **Grid mode no longer clicks by itself.** A full four-key code only moves the
  pointer to the centre of that cell and closes the grid; the click is the user's
  own Space in mouse mode, so a mistyped last key can never fire one. `Tab` still
  moves and closes without clicking, and `Shift` on the last key no longer changes
  anything. Guide, keymap notes and README describe the new behaviour.

### Fixed
- **Tab in grid mode is now only the no-click move.** It used to double as the
  monitor switch before anything was typed, so on a single monitor it looked
  dead. Tab now always moves the pointer to the highlighted cell and never
  clicks; with nothing typed it leaves the grid open. Switching monitor is the
  Next monitor key (`keys.nextMonitor`, `N` by default), which the grid ignores
  when it is also one of the ten cell keys. The guide and README say so.

## [1.5.2] - 2026-11-10

### Changed
- **Hints appear while the scan is still reading:** every window reports as soon
  as it answers, so the overlay grows instead of waiting for the slowest window.
  The first hints now land around 0.3–0.7 s and the complete set about 20% sooner,
  while the target set is unchanged (verified against the previous build on the
  same desktop). Labels already on screen keep their letters, and the pixel pass
  no longer holds the accessible targets back.
- Grid mode defaults to a 28 by 18 lattice (was 24 by 16), so cells are smaller.
- **Grid clicks follow the modifier you hold while typing:** Shift turns the
  fourth key into a right click, and Tab moves the pointer to the cell without
  clicking at all. Tab with nothing typed still switches monitor. The guide and
  keymap editor describe the new behaviour, and the guide's grid demo matches the
  new lattice.

## [1.5.1] - 2026-11-10

### Changed
- **Grid mode is one grid with a four-key code printed in every cell, replacing
the level-by-level model from 1.5.0:**
  - The overlay is a single 24 by 16 grid of small cells, and every cell already
    carries the four keys that reach it, so a target is read from the screen
    instead of being discovered one level at a time.
  - A code is `[column band][column][row band][row]` over the ten grid keys, so
    typing narrows band → column → band of rows → cell and the fourth key clicks
    the cell centre. Cells that stop matching fade out; no second grid appears.
  - `grid.actionLevel`, `level2Keys`, `subgridKeys` and `microKeys` are gone.
    `grid.columns` and `grid.rows` size the grid and `grid.keys` holds the ten
    keys every code uses. An older `settings.json` still loads: the removed
    fields are ignored and the new defaults apply.
  - Space clicks, Enter or Shift right-clicks, Backspace erases one letter, Tab
    switches monitor, Ctrl + the Grid key closes in place, Esc restores the
    pointer. The guide, keymap editor and README document the new flow.

## [1.5.0] - 2026-11-10

### Added & Enhanced
- **Grid mode now works like Mouseless:**
  - The overlay opens on the whole ten by thirty lattice and writes the complete key sequence in every cell (`AG`, `SW`, …), so a target's code is readable before typing instead of appearing one column at a time. Cells that stop matching the typed prefix fade out.
  - Typing the two letters of a cell zooms into it as a ten by three subgrid labelled with full three-letter codes, and the third letter zooms into a new three by three micro grid labelled with four-letter codes; the fourth letter clicks.
  - `grid.microKeys` (default `Q W E A S D Z X C`) configures the micro grid; `grid.actionLevel` now defaults to `"micro"`, while `"subgrid"`, `"2"` and `"1"` still stop earlier.

### Fixed
- **Hint mode no longer comes back empty, and the pixel pass actually adds targets:**
  - A scan that finished a little after its budget used to be thrown away: the 400 ms timer fired first, so a 506 ms scan of 27 elements produced no hints at all. The budget is now a soft deadline with a grace period, and the result is shown when it arrives.
  - The pixel pass captures the region up front and runs beside UI Automation on its own budget, instead of receiving whatever automation left over (usually nothing, which is why it reported `0 from pixels`). On a 1280×800 screen it now finds 117 controls besides the accessible ones.
  - Each window's accessibility tree is read on its own thread with its own time slice; one Electron window that took 1.7 s no longer delays or cancels the rest. A full-monitor scan dropped from 3.7 s to 2.2 s.
  - Duplicate suppression is offset-tolerant: two boxes describing one control are one hint (18 duplicate pairs on one screen became 0), and uncertain geometry is dropped instead of hinted.
  - When a scan finds more targets than `hint.maxElements`, the list is sampled across the whole screen instead of keeping only the top-left ones, so the lower part of the screen keeps its hints.
- `hint.visualDetection` now runs at native resolution (no downscaled pass), which is what small icon strokes need to be detected at all.

## [1.4.1] - 2026-11-10

### Fixed
- Hint scans no longer time out on a slow first accessibility pass. The pixel pass now has its own 700 ms budget on top of the automation budget, so `visualDetection` actually runs instead of being skipped whenever automation used the whole window.
- A `settings.json` written before scan scopes existed no longer pins hints to the foreground window: a missing scope now means `activeMonitor`, the new default.

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **Hint mode scans the whole screen, and no longer depends on one accessibility tree:**
  - `hint.scanScope` covers `activeMonitor` (new default: every window, dialog and the taskbar on the pointer's monitor), `foreground` (the old behaviour, now including the menus, dropdowns and dialogs the window owns), `allMonitors` and `virtualDesktop`.
  - `hint.visualDetection` adds a pixel pass over the same area: multi-scale shape detection finds custom drawn controls UI Automation never reports, maps every box back to screen pixels, merges duplicates across scales, and only contributes boxes that do not overlap an accessible target.
  - Detected boxes are trimmed onto their real edges, grown to a hittable size, and given a click point that avoids rounded corners, neighbouring controls and glyph interiors, so a hint no longer lands on empty pixels.
  - Scans are region-aware (targets outside the scope are dropped), de-duplicated by box overlap, and budgeted per scope (400 ms for the foreground window, 1.4 s for monitor-wide scans) so the keyboard hook never waits on a slow app.

- **Grid mode now matches Mouseless's default `position_based_columns` preset:**
  - Ten columns at level 1 (`A S D F G H J K L ;`), thirty rows inside the chosen column (`QWERTYUIOP / ASDFGHJKL; / ZXCVBNM,./`), then a ten-by-three subgrid for the exact click point.
  - Each column label repeats ten times down its column (the faint level-1 letters beside the chosen column too), matching the label lattice Mouseless draws instead of one letter per cell.
  - A virtual cursor follows the selection while the real pointer stays put; the pointer moves only for the final click or when Esc restores it.
  - Space clicks, Enter or Shift right-clicks, Backspace goes back, Tab switches monitor, Ctrl + the Grid key closes in place, and Esc cancels.
  - `grid.actionLevel` can stop at the subgrid (default), the row (`"2"`) or the column (`"1"`).
  - The guide, keymap editor and README document the new flow; level-2 and subgrid keys remain editable in `settings.json`.

## [1.0.9] - 2026-11-03

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **Comet Trail: One Connected Tail Again:**
  - The tail is now capped by real path length (280 px normal, 330 px Turbo) instead of several seconds of history. After a fast U-turn the old pass can no longer re-enter the window as a second, disconnected trail.
  - A large pointer jump (center-screen/monitor jump or a stalled frame) starts a fresh tail instead of drawing a long streak across the screen.
  - The tail is painted as one smooth, tapered ribbon with Chaikin corner cutting and a head-to-tail gradient, removing the dashed/segmented look of the old per-segment strokes.
- **Smoother Overlay Rendering:**
  - The overlay now reuses a top-down 32 bpp DIB section and memory DC instead of creating and copying an HBitmap every frame, cutting GDI churn and stutter during fast movement.
- **README:** Copy / paste / undo / redo are documented as normal, remappable main keys.

## [1.0.8] - 2026-11-03

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **Comet Trail Glitch & Stutter Fix:**
  - Replaced overshooting Catmull-Rom spline interpolation with stable trail sampling and linear aging across slow, normal, and fast/Turbo modes, completely eliminating multi-trail artifacts, loops, and stuttering during high-speed pointer movement.

## [1.0.7] - 2026-11-03

### Added & Updated
- **Copy, Paste, Undo, and Redo as Main Features:**
  - Promoted copy, paste, undo, and added **redo** (`Ctrl+Y`) from optional extras to first-class main features with full remappable key bindings (`KeysSettings`).
  - Updated UI (`guide.html`) to display copy, paste, undo, and redo keys directly in the keys reference and settings UI.

## [1.0.6] - 2026-11-03

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **Comet Head and Trail Position Alignment (v1.0.6):**
  - Restored precise relative positioning between the comet head and trail samples relative to the mouse pointer (`_lastX`, `_lastY` / `cx`, `cy`), ensuring the comet head and tail align perfectly with the original design specs while retaining zero-flicker fixed sliding window rendering and Catmull-Rom smoothing.

## [1.0.5] - 2026-11-03

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **Comet Trail Origin Shift:**
  - Adjusted comet trail history tracking and sliding window anchoring to track directly from the **comet head position** rather than the mouse pointer coordinates, ensuring the trail flows naturally and correctly out from behind the comet head itself across all speeds.

## [1.0.4] - 2026-11-03

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **Comet Trail Architectural Overhaul for Normal & Turbo Modes:**
  - **Zero-Flicker Fixed-Size Window:** Shifted the comet overlay from a dynamic resizing window to a fixed 700x700 window anchored smoothly around the cursor, eliminating all DWM resize/reposition flicker.
  - **Precise Head-Tail Coordinate Alignment:** Synchronized `CometHeadInset` and `PointerGap` across both head drawing and Catmull-Rom interpolated trail samples.
  - **High-Frequency Sampling & Spacing:** Upgraded indicator polling to 125 Hz (8ms) matching `MovementEngine`, with smart distance-based sample filtering (`MinTrailSpacing`) and 10-step Catmull-Rom interpolation for silky-smooth curves in slow, normal, and fast/Turbo modes.

## [1.0.3] - 2026-11-03

## [1.4.0] - 2026-11-10

### Added & Enhanced
- **High-speed Comet trail architecture overhaul (bug-free normal & fast/Turbo mode):**
  - **Dynamic Bounding Box Window:** The overlay window now dynamically sizes and positions itself around the entire active trail history rather than clipping to a fixed radius around the cursor.
  - **Catmull-Rom Spline Interpolation:** High-speed motion (such as Turbo mode) automatically interpolates dense intermediate path points between ticks, preventing polygonal jumps or gaps.
  - **Natural Taper & Smooth Fade:** Smoothstep alpha easing and seamless distance/time aging ensure the comet trail never cuts off abruptly and looks completely natural across all speeds.

## [1.0.2] - 2026-11-03

### Enhanced
- **Silky-smooth comet trail:**
  - Increased Chaikin subdivision to 3 rounds and enabled AntiAlias rendering for ultra-smooth curved comet tails.
  - Denser sample capture (`MinTrailSpacing = 0.5f`) and smoothstep alpha easing for a pristine, flowing visual trail.

## [1.0.1] - 2026-11-03

### Enhanced
- **Longer comet trail (especially in Turbo / fast mode):**
  - Doubled maximum trail samples (up to 300 samples when holding `A` / Turbo mode).
  - Increased trail lifetime duration and smoother point spacing for a much more dramatic, fluid comet tail.
  - Expanded reach bounds so fast-moving trails never get clipped.

## [1.0.0] - 2026-11-02

### Changed
- **Final public release polish pass:**
  - Fixed category filter chips layout on Keys page (`.legend` missing flex display causing 0 px gap).
  - Cleaned dead CSS declarations on `.keyboard`.
  - Added `:focus-visible` styling across all interactive elements for accessible keyboard navigation.
  - Added subtle hover highlights to hero action buttons (light and ghost variants).
  - Fixed duplicate lead description sentence in Vietnamese localization.

## [0.4.7] - 2026-11-02

### Fixed
- **A short guide window could not scroll to the end of a page.** The window
  grid sized its only row from the content, so with a shrunk window the row
  grew past the window and the clipped bottom (including several hundred
  pixels of the Keys and Settings pages) was unreachable: the app grid row is
  pinned now (`minmax(0, 1fr)`), the page list scrolls its full height and the
  bottom padding is always visible.

## [0.4.6] - 2026-11-02

### Changed
- The three sidebar buttons (status, Shutdown, Restart) are now one tight
  group with 6 px between buttons instead of the previous 26-28 px spread:
  the sidebar's 18 px gaps now only separate the brand, the action group and
  the page list, and the same holds in the narrow icon rail.

## [0.4.5] - 2026-11-02

Full code audit; fixes ordered by impact.

### Fixed
- **Auto-off killed the mode at once.** With an auto-off timeout set,
  activating mouse mode after the app had been idle longer than that timeout
  turned the mode off again on the very first poll, because the idle clock was
  stamped when the app started, not when the mode started. It now restarts at
  every activation (tap or hold).
- **The app could vanish after an update.** The install helper that swaps the
  exe on exit did not check whether the install folder is writable, and if the
  swap failed the app was simply never started again. The folder is now probed
  before the app exits, and a failed swap still starts the old exe, so
  "Install" never leaves the taskbar without a tray icon.
- **Split-restart helper.** The restart helper now logs when it fails to start
  the app again (see `%TEMP%\KeyboardMouse\restart.log`) instead of quitting
  silently, and `Restart` returns false if the helper never started.
- **Chords broken with right-side Shift/Alt.** When a chord (Ctrl+key, Alt+key)
  was sent while the user held the *right* Shift or Alt, the batch released the
  *left* scan codes instead: the chord arrived as Ctrl+Shift+C or Alt+C, and
  the right-sided modifier stayed stuck afterwards. Each half (left/right
  Shift, left/right Alt) is now released and restored on its own scan code,
  with Right Alt correctly marked extended.
- **The guide window could open empty after a restart.** When the app restarted
  fast, the WebView2 user-data folder was still held by the closing instance
  and initialization failed once into the "runtime missing" fallback. The
  guide now retries once before falling back.
- **Overlay rendering inside the keyboard hook.** Opening the grid drew a
  full-monitor bitmap layout synchronously in the hook callback, risking the
  low-level hook timeout (Windows then silently unhooks the keyboard). The
  grid overlay is shown through the UI dispatcher now, like the hint layer.
- **Monitor-change handler ran on the SystemEvents worker thread.** It touched
  tray UI and overlays directly; it is marshalled to the UI thread now, like
  the session-lock and suspend handlers.
- **Colour and border changes did not apply live.** Changing cursor colours or
  the screen-border style/thickness on the guide page now re-paints the
  indicator and border immediately instead of waiting for an app restart.
- **Settings could be lost twice.** `settings.json` is now written atomically
  (temp file + replace), so a crash mid-write can no longer truncate it, and a
  file that cannot be parsed is copied to `settings.json.corrupt-<time>`
  before defaults take over, so nothing is silently destroyed.
- **Stuck buttons after failed input injection.** If `SendInput` fails (only
  possible under heavy system pressure), a pressed button no longer stays
  marked as held for an orphan button-up later, a click typed while that very
  button is held no longer breaks a drag, and the failure is logged in the log
  file instead of `Debug.WriteLine`.
- **Keyboard-hook error handler deferred.** An exception inside a key callback
  used to write to the log file synchronously on the hook call stack; the
  write is posted to the UI thread now, so logging cannot throttle keystrokes.
- **Update checks more honest.** A timeout now reports "could not reach
  GitHub" instead of "cancelled"; the last-check stamp is only recorded when a
  check actually succeeds (offline starts can retry), a failed or cancelled
  download no longer leaves a partial zip in the staging folder, and version
  comparison no longer ignores the revision segment (0.4.0.1 > 0.4.0).
- **Duplicate engine instance removed.** A leftover second `MovementEngine`
  allocation (merge artefact) started an extra background thread and leaked a
  waitable timer plus a high-resolution timer period for the app's lifetime.
- **Marks writer shutdown race.** Disposing the marks store disposed its wake
  event while the writer thread could still wait on it; the event is now
  disposed only after the writer has really stopped (the movement engine gets
  the same treatment and guards its wake calls).
- **Stale hint windows released.** Hint overlay windows keep a monitor-sized
  bitmap each; the ones for monitors that disappeared or changed resolution
  are disposed instead of living hidden forever.
- **Guide origin guard hardened.** Navigation is allowed only for the exact
  scheme + host + port of the private origin (a prefix match would have
  admitted `app.keyboardmouse.invalid.evil.com`).
- **Paused pass-through bookkeeping.** A key-up arriving while the app is
  paused now clears the swallowed-key bookkeeping instead of keeping the entry
  forever.

## [0.4.4] - 2026-11-02

### Added
- A **Shutdown** button directly above the sidebar's Restart app button. It
  stops the app completely (the same action as About → Shutdown and the tray
  Exit item), so both app controls are visible on every guide page. Under
  narrow windows it collapses to the icon only, like Restart does.

## [0.4.3] - 2026-11-02

### Fixed
- Every **Restart** button now uses a circular-arrow icon of its own
  (`#i-restart`, a nearly closed ring with a corner arrowhead) instead of the
  refresh glyph on the About tab, which read as a power button at small sizes,
  and instead of the power glyph on the two Settings buttons.

### Changed
- The guide page is served with `Cache-Control: no-cache`, so an app update can
  no longer be masked by an old cached page in the WebView2 user-data folder.

## [0.4.2] - 2026-11-02

### Fixed
- The comet trail now works: samples are recorded along the head's path (not
  the pointer's), carry an age and are smoothed with two rounds of Chaikin
  subdivision before being stroked into one tapered tail. It reaches about
  `5 x size + 24` pixels, keeps samples for 0.9 s, and dissolves when the
  pointer stops instead of freezing on screen.

- The screen frame no longer drops segments: the side strips run the full
  height (so corners are drawn twice, and the Glow band no longer stops short of
  the corner), and every overlay re-asserts its topmost place when it is shown.
- The frame is configurable: **Frame** (clean line with a lighter inner edge),
  **Glow** (soft gradient band) or **Corners** (four corner marks), with its own
  colour and a 2-12 px thickness (`feedback.borderStyle`, `borderColor`,
  `borderThickness`).

- **New icon**: the app icon is now a single clear metaphor, a white keyboard
  key with the pointer cut into it. The "K" letter and the heavy outline are
  gone, the tray icons lost their outline and use the app's indigo/slate
  palette, and every size is drawn for its slot (16 and 20 px drop the key and
  show just the pointer) instead of being scaled down.

- **Restart app** now sits in the sidebar, so it is in view on every page
  instead of buried in Settings → Advanced, and a reminder bar appears after
  every setting change asking for a restart.

- **No frame**: the border look picker gained a **None** option, so the frame
  can be switched off from there instead of only from the switch above it.

- The **Arrow** indicator sits further from the pointer and **Classic dot**
  sits closer, so each one reads clearly next to the system cursor instead of
  touching it or floating away.

- **Restart KeyboardMouse** in the tray menu and **Restart app** in Settings: a
  helper waits for the app to exit, then starts it again, so the handful of
  changes that only apply on a fresh start no longer need a manual close and
  reopen.

- Settings controls no longer apply eagerly: moving a slider, opening the colour
  picker or nudging a value now only edits a draft (shown in the value chip and
  an **Apply** bar), and the app changes when that field loses focus, Enter is
  pressed, or **Apply** is used.

### Changed
- Halo, spotlight and reticle are drawn around the pointer again (only the dot,
  comet and orbit sit beside it), and the halo, spotlight, reticle, arrow and
  comet are redrawn to suit: no rotating arc, no hard inner ring, a solid
  crosshair and a slim dart.
- The shapes that sit beside the pointer (dot, comet, orbit) sit a small,
  even gap below-right of it (15 x 17 px), and the arrow is now the familiar
  upright pointer, drawn further out instead of a tilted wedge.
- The buddy face is gone: that slot is now **Brackets**, four corner marks
  around the pointer. Existing `feedback.cursorStyle: "buddy"` settings load as
  `brackets`.
- The indicator's colours are now yours to pick: **Pointer colour** plus a
  **State colours** row for scroll, precision, turbo, drag lock and auto click
  (`feedback.cursorColor`, `scrollColor`, `precisionColor`, `turboColor`,
  `dragLockColor`, `autoClickColor`). The legend in the window and the live
  pointer both follow your choice.

## [0.4.1] - 2026-11-02

### Added
- **Shutdown** and **Restart** buttons in the About tab. Restart closes the
  app and starts the exe again (the guide reopens); a tiny PowerShell helper
  waits for this process to end first so the single-instance mutex is free.

### Fixed
- The scroll-layer demo in the guide drew its fake document lines outside the
  screen frame, past the border onto the card background. The demo now clips
  the lines inside the frame.

## [0.4.0] - 2026-11-02

### Added
- Eight pointer indicator styles, so mouse mode no longer has to be a plain
  dot: **Classic dot**, **Halo ring**, **Spotlight**, **Reticle**, **Arrow**,
  **Comet trail**, **Orbit** and **Buddy** (a small face that blinks and bobs).
  Pick one in **Settings → Pointer style** or from the tray menu; each tile in
  the window previews the real design. Colour continues to show the active
  layer, auto click and drag lock.
- **Pointer size** slider in Settings, backed by `feedback.dotSize`.
- `feedback.cursorStyle` in `settings.json` (`dot`, `halo`, `spotlight`,
  `reticle`, `arrow`, `comet`, `orbit`, `buddy`); unknown values fall back to
  `dot`.
- Opt-in updates from GitHub Releases, off by default. **Check for updates**
  in the tray menu or Settings asks GitHub for the latest stable release, and
  **Check for updates automatically** repeats the check once a day, silently.
  When a newer version exists it asks first, downloads the zip, verifies the
  published SHA-256, then closes, swaps the exe and starts again.
  `update.checkOnStart` in `settings.json` controls the automatic check;
  settings, marks and autostart are untouched by an update.
- The release workflow now publishes `<zip>.sha256` next to the zip; without it
  the updater refuses to install anything.

### Changed
- The guide's "What the dot means" section is now "What the colours mean",
  since the indicator is not always a dot.
- `PRIVACY.md`, the About tab and the README no longer claim the app never
  touches the network: they now say it stays offline unless you enable update
  checks, and that a check sends nothing about the user.

## [0.3.0] - 2026-11-01

### Added
- A real app window. Launching the exe opens an illustrated guide (English and
  Tiếng Việt, light and dark): quick start, an interactive keyboard that
  lights up the keys you press, animated demos of grid / hints / scroll / auto
  click, a practice range, and settings (autostart, Start menu and desktop
  shortcuts, auto-click speed and button, pointer dot, screen border,
  copy/paste keys). Built on the Edge WebView2 runtime, served from embedded
  files only; falls back to a short message with a download link if the
  runtime is missing.
- New app icon (16–256 px) and matching tray icons.
- Running the exe again reopens the window instead of doing nothing; the
  autostart entry now starts silently with `--background` (existing entries
  are updated on the next launch).
- Auto clicker: `B` in mouse mode starts/stops clicking at the pointer
  position (default left button, every 100 ms). The pointer can keep moving
  while it runs; the dot turns yellow. It stops when mouse mode turns off, on
  panic, session lock and suspend. Configure with
  `autoClick.intervalMs` (10–60000), `autoClick.button` (Left/Right/Middle)
  and `keys.autoClick`.

### Changed
- Double-clicking the tray icon opens the guide; "Show keymap" opens its Keys
  tab. Mouse mode is toggled from the menu or Caps Lock as before.
- Release builds ship only `KeyboardMouse.exe` (no .pdb).

## [0.2.0] - 2026-11-01

### Added
- Editing extras: with `editingExtras` on (default), `Y` sends Ctrl+C, `P`
  sends Ctrl+V and `Z` sends Ctrl+Z while in mouse mode.
- Every binding in `keys` can now be remapped in `settings.json` (movement,
  buttons, layers, jumps, grid/hint openers and marks). Duplicate bindings
  keep the first action; invalid names fall back to the default.
- Auto-off: `activation.autoOffSeconds` (0 = off) leaves mouse mode and
  releases all buttons after that many idle seconds.
- Mouse mode now turns off and releases everything when Windows locks the
  session or the machine suspends.
- Hook watchdog: every 5 s the hook is probed with a system-ignored key and
  reinstalled if Windows silently removed it.

### Fixed
- A physically held Shift or Alt no longer corrupts synthesized chords
  (Ctrl+C stays Ctrl+C): the chord batch temporarily releases and restores
  them.

### Internal
- `NormalController` now routes every key through a settings-built map.
- 128 unit tests (up from 117).

## [0.1.0] - 2026-10

First working build of Phases 0–7:
- Caps Lock tap to toggle mouse mode, hold for momentary mode, Shift+Caps for
  real Caps Lock, Ctrl+Alt+Backspace panic.
- IJKL movement with acceleration, precision (`S`), turbo (`A`) and scroll
  (`D`) layers, smooth scrolling, DPI scaling and TrackPoint re-sync.
- All buttons: Space left, F right, E middle, R double, U/O back/forward,
  V drag lock, T click-and-exit.
- Grid mode (`G`), hint labels (`H`), jumps to screen/window/next monitor
  (X/C/N), saved marks (`M` / `'`).
- Tray app with keymap window, settings reload, autostart toggle, per-monitor
  DPI manifest, cursor dot and screen border feedback.
