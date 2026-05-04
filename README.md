# NTE Fishing Bot

A fishing bot for **Neverness To Everness** written in C# using OpenCVSharp and SharpDX for fast frame capture and analysis. The bot fully automates the NTE fishing loop: it casts the line, waits for a fish to bite, engages the hook, plays the centring minigame, and clicks to dismiss the result.

This project is forked from the original [ToF Fishing Bot](https://github.com/mdnpascual/ToF-Fishing-Bot). NTE's reeling minigame is mechanically identical to ToF, so the centring/OpenCV core was kept; only the cast/hook front-half and the dismiss back-half were rewritten for NTE.

> Note: tutorial screenshots/GIFs are pending - replace once you have NTE-specific captures.

# How NTE fishing works (and what the bot does)

1. Press **F** to cast the line. *(Bot does this for you.)*
2. Wait for a fish to bite - a sentence appears on screen indicating the hook is ready. *(Bot watches a configurable region for this prompt.)*
3. Press **F** to engage the hook. *(Bot does this for you.)*
4. Reeling minigame: keep the cursor centred on the moving middle bar with **A** / **D** until the fish's HP runs out. *(Bot does this with OpenCV centring.)*
5. The result dialog auto-shows when the fish is captured. **Click** anywhere to dismiss it. *(Bot left-clicks the centre of the game window.)*
6. Loop back to step 1 automatically.

# Features

- Fully automated cast → hook → reel → dismiss loop. Unlike the ToF version, you do **not** need to manually press the reel-in key once after starting.
- Region-based hook-prompt detection (configurable via the new **Hook Prompt Setup** section in the main window).
- Auto-clicks the result dialog with a single left mouse click on the game window centre - no Esc keybind required.
- Keyboard input is sent to the game in the background, so you can do other things on a second monitor as long as the in-game fishing UI is not occluded.
- Zoom feature when setting up colour/coordinate points.
- Light/Dark mode UI.
- Settings persisted in `settings.json` next to the executable.
- Discord webhook notification when the bot has been waiting for a hook for too long (NTE's equivalent of "out of bait").

# Troubleshooting

### It does not run. Nothing is showing up

Download and install [.NET 6 Desktop Runtime (x64)](https://dotnet.microsoft.com/en-us/download/dotnet/6.0).

### After clicking any of the buttons to setup the colour/position, clicking on the game won't lock/select the position colour

Run the tool as Administrator.

### It says Game not found

Run the game first **or** run the tool as Administrator. The default expected process name is `HTGame` - if NTE uses a different executable on your install, change `GameProcessName` in `settings.json` (see Advanced Customization).

### When setting up the points, the zoom in the circle only shows white pixels

The game must be running on the main monitor.

### Status stuck at `WaitingForHook` and never moves on

The Hook Prompt region or colour is not set up correctly. Re-do the **Hook Prompt Setup** (Upper Left, Hook Color, Lower Right). Make sure:
- The rectangle covers an area where the "fish hooked" sentence appears in-game.
- The Hook Color was eye-dropped from the actual sentence text (not the background).
- Try increasing `HookPromptColorDetectionThreshold` if detection is too strict, or lowering `HookPromptMinPixelMatches` if the sentence is small.

### Status stuck at `Fishing` after the minigame starts. Cursor doesn't move

Make sure the lowest point of the **Fish** and **Player** stamina bars are properly selected in the Stamina Setup section.

### Bot does nothing during the minigame, no black lines at the bottom of the program

Usually the **Middle Bar** rectangle bounds are set up wrong. Re-do the Middle Bar Setup.

### Cursor moves but the fish escapes / the bot doesn't recover the result

Check that the game's cast/hook key is actually `F` (or whatever you've configured). If you've rebound it in NTE, update **Cast / Hook Hotkey** in the Settings window.

### The mouse just lags after opening the tool

Some other program is interfering with mouse/keyboard detection. Unfortunately this is outside the bot's control.

# Discord notification

When the bot has been waiting for a hook for more than 3 minutes (its NTE equivalent of "out of bait"), it can send a webhook notification to a Discord channel and optionally @-mention you.

### `Discord Webhook URL`

You need a Discord server (or permissions to add integrations to one). Create a webhook by following [this tutorial](https://support.discord.com/hc/en-us/articles/228383668). Click "Copy Webhook URL" and paste the value into Settings.

### `Discord User Id`

The user id to be @-mentioned. Follow [this tutorial](https://support.discord.com/hc/vi/articles/206346498-Where-can-I-find-my-User-Server-Message-ID-) to find yours. Make sure it's a **User Id**, not a Message Id or Channel Id.

# Advanced Customization

After running the tool for the first time, a `settings.json` file is created next to the executable. Open it to tweak the entries below.

## Hook Prompt detection

#### `"HookPromptUpperLeft_X" / "_Y"`, `"HookPromptLowerRight_X" / "_Y"`
The screen-space rectangle the bot scans for the "fish hooked" sentence. Set these via **Hook Prompt Setup** in the main window.

#### `"HookPromptColor_R" / "_G" / "_B" / "_A"`
The reference colour for the prompt text (eye-dropped from the brightest part of the sentence). Set via **Hook Prompt Setup → Hook Color**.

#### `"HookPromptColorDetectionThreshold": <double>`
Default: `40.0`. Per-pixel colour-distance tolerance. Lower = stricter match, fewer false positives but more false negatives. Higher = looser match.

#### `"HookPromptMinPixelMatches": <int>`
Default: `30`. How many pixels in the rectangle must match the reference colour before the bot considers the prompt "visible". Lower this if the sentence is short/thin.

## Cast and hook timing

#### `"Delay_AfterCast": <ms>`
Default: `1500`. Delay between pressing F to cast and starting to poll for the hook prompt. Stops the bot from briefly seeing leftover UI from the cast animation.

#### `"Delay_AfterHook": <ms>`
Default: `1000`. Delay between pressing F to engage the hook and starting the reeling minigame detection. Lets the minigame UI fully appear.

## Minimum height on middle bar

#### `"MinimumMiddleBarHeight": <pixel_difference>`
Default: `5`. Y difference allowed before the bot tries to detect the middle bar. The tool is only tested down to 5 pixels; setting it lower may work but isn't guaranteed.

## Zoom window size / factor

#### `"ZoomSize_X": <pixels>`, `"ZoomSize_Y": <pixels>`, `"ZoomFactor": <int>`
Defaults: `300`, `300`, `4`. Size and zoom strength of the magnifier circle that appears when picking points/colours.

## Game process name

#### `"GameProcessName": <exe_name>`
Default: `"HTGame"`. The main executable name (without `.exe`). The bot uses this to find the game window so it can send keystrokes to the right place.

To find the right name: launch NTE, open Task Manager (Ctrl+Shift+Esc) → **Details** tab → look for the running game's process. If it's `Foo.exe`, set this to `"Foo"`.

## Stamina colour threshold

#### `"StaminaColorDetectionThreshold": <double>`
Default: `40.0`. Tolerance for the fish/player stamina pixel match. Lower = stricter, more false negatives. Higher = looser, more false positives.

## Middle bar colour threshold

#### `"MiddlebarColorDetectionThreshold": <double>`
Default: `10.0`. Tolerance for the middle bar centring math.
