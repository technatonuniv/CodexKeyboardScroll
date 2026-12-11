# Codex Keyboard Scroll

An unofficial Windows keyboard navigation and focus utility for the Codex desktop app, with optional support for the Claude desktop app. It restores transcript scrolling and adds configurable controls for switching between the conversation transcript and composer.

The project was originally created in response to [openai/codex#39851](https://github.com/openai/codex/issues/39851). Its focus switching, reading mode, typing handoff, and navigation settings remain useful independently of that upstream regression.

## Download

Download the latest executable and `SHA256SUMS.txt` from [GitHub Releases](https://github.com/technatonuniv/CodexKeyboardScroll/releases/latest).

The executable is unsigned. Review the source, verify the SHA-256 checksum, or build it locally before running it.

## Features

- Restores transcript scrolling with `Up`, `Down`, `Page Up`, and `Page Down`.
- Uses `Space` and `Shift+Space` for page scrolling by default.
- Switches between the transcript and composer with one configurable shortcut.
- Prioritizes the answer field when Codex asks a question during a task.
- Automatically returns focus to the composer when a letter, number, or punctuation key is pressed in reading mode, while preserving the first typed character.
- Locates the composer through Windows UI Automation, with a coordinate-based fallback in Codex.
- Sends mouse-wheel input to the transcript without moving the user's pointer.
- Automatically retries hotkey registration after temporary shortcut conflicts.
- Provides a modern, high-DPI tray menu with a 0.25–10 scroll-speed scale.
- Supports manual and opt-in daily update checks through the Service menu.
- Includes 18 built-in interface languages and follows the Windows display language by default.
- Uses distinct tray icons for active, waiting, and disabled states; the disabled icon has a red slash.
- Can optionally start with Windows; this is disabled by default.
- Can optionally work in Claude's desktop Chats and Code tabs through the `Claude` tray-menu switch; this is disabled by default.
- Can optionally scroll Google Chrome pages with the `Chrome` tray-menu switch, disabled by default.
- Stores settings in a portable INI file next to the executable.

## Requirements

- Windows 10
- ChatGPT/Codex desktop app, or Claude desktop app with the optional `Claude` setting enabled
- .NET Framework 4.8

The current build is an unsigned local executable. Windows SmartScreen may display a warning when it is downloaded from GitHub.

## Usage

1. Run `CodexKeyboardScroll.exe`.
2. Click the central transcript area or press the configured focus shortcut.
3. Use:

   - `Up` / `Down` — small scroll
   - `Page Up` / `Page Down` — page scroll
   - `Space` — page down
   - `Shift+Space` — page up

4. Press the focus shortcut again to return to the composer.
5. Typing a letter, number, or punctuation mark in reading mode automatically focuses the composer and inserts that same character.

The default focus shortcut is `Alt+F`. Available alternatives are `Ctrl+Alt+F` and `Ctrl+Shift+F`.

To use the same controls in the Claude desktop app for Windows, enable `Claude` in
the tray menu. This setting is saved across restarts and can be turned off at any
time. The same switch covers both **Chats** and **Code** inside the native Claude
desktop app. Browser tabs and Claude Code running in an external terminal are
outside its scope.

Press `Alt+G` while Chrome is active to toggle the `Chrome` tray option. The
setting is saved immediately; the shortcut is released when Chrome is not active.
The shortcut takes precedence over Chrome features using the same combination.

Enable `Chrome` in the tray menu to use scrolling in Google Chrome. Click the
scrollable area first to select it, then use the navigation keys. The focus shortcut
uses the central area if no area has been selected. Composer focus is available
for recognizable message fields; other sites may require clicking
their input field manually. The browser shortcut can override its normal action
while Chrome support is enabled.

Enable `Space pauses and plays YouTube Shorts (Chrome)` in the tray menu to use
Space in the Shorts feed. The setting is independent of Chrome scrolling and
leaves Space alone on ordinary videos and in text fields.

When a question is open in Codex, the first shortcut press focuses its answer field, including
the custom response field beneath suggested options. Press it again to return to the
transcript. Typing from the transcript also targets the pending answer. Once the
question is closed, focus switching returns to the ordinary composer.

## Tray menu

Left-click the tray icon to enable or disable the utility. Right-click it to open
the menu, which also contains the enable/disable switch.

The larger high-DPI menu uses modern spacing, colors, and state indicators. Its top line is a compact, read-only summary such as:

```text
Waiting · Alt+F · UIA
```

`Service` contains detailed read-only information about:

- the current mode;
- the registered focus shortcut;
- UI Automation and fallback status;
- the utility version, which links to the project repository.

The same submenu provides a manual update check and an optional automatic check
that runs at most once every 24 hours. Automatic checks are disabled by default.
Manual checks show both progress and the final result as tray notifications, so
the Service menu does not need to remain open. Transient network and server
failures are retried once; persistent failures identify the error category in
both the notification and the Service menu.
When an update is available, a persistent link appears at the top of the main
menu and opens the latest GitHub release.

Other menu items allow you to:

- enable or disable the utility;
- enable or disable optional Claude support with the item named `Claude`;
- choose the focus shortcut;
- select a scroll speed from 0.25 to 10, with 5 as the default; 0.5 is exactly half the level-1 speed and 0.25 is exactly one quarter;
- choose whether `Space` scrolls the transcript or starts typing;
- choose the interface language or follow the Windows display language;
- optionally start the utility with Windows;
- exit the utility.

Opening the tray menu does not display a separate enabled-state notification.

The tray icon is vivid blue while reading mode is capturing navigation keys and muted gray while the utility is waiting. The executable uses the same modern icon at all standard Windows icon sizes.

## Languages

The interface includes Arabic, Chinese (Simplified and Traditional), Dutch, English, French, German, Hindi, Indonesian, Italian, Japanese, Korean, Polish, Portuguese (Brazil), Russian, Spanish, Turkish, and Ukrainian.

`System default` follows the current Windows display language and falls back to English when no matching language pack is available. Language changes are applied immediately without restarting the utility.

## Settings

Settings are stored in `CodexKeyboardScroll.settings.ini` next to the executable:

```ini
FocusShortcut=AltF
ScrollSpeed=5
SpaceScroll=True
ClaudeEnabled=False
ChromeEnabled=False
ChromeShortsSpace=False
Language=system
AutomaticUpdateChecks=False
LastUpdateCheckUtc=
LatestKnownVersion=
```

Changes made through the tray menu are applied immediately and saved atomically.
The last-check timestamp and latest known version are maintained by the utility so
the 24-hour schedule and update notice survive restarts.

The optional startup setting is stored in the current user's standard Windows `Run` registry key instead of the portable INI file. Enabling it requires no administrator privileges, and disabling it removes the entry. The utility never enables startup by itself.

## Focus and scrolling behavior

The utility refreshes the active supported app's accessibility tree on a background worker and caches the preferred input. In Codex, visible answer and response fields take priority over the ordinary composer. The focus shortcut requests a fresh lookup so a newly opened or closed question is detected. Input focus is verified after every UI Automation focus request. If an exposed input cannot be focused through accessibility, its own bounds are used for the click fallback. In Codex, a bottom-of-window fallback remains available when no input can be located.

Claude support requires a recognized, named composer exposed through Windows UI
Automation. In Chats, supported labels include `Напишите запрос для Claude` and
`Reply to Claude`. In the desktop Code tab, `Промпт` and `Prompt` are recognized
in the lower half of the window. Search, editor, terminal, and unrelated settings
fields are excluded. Claude's ordinary `Reply to Claude` field does not receive
Codex's pending-question behavior. If no recognized composer is available, the
utility does not guess its position or enter reading mode in Claude.

The focus shortcut does not send Escape in Claude. The menu-dismissal Escape
workaround remains specific to Alt-based shortcuts in Codex when no question is open.

Scrolling deliberately uses mouse-wheel input. The utility sends `WM_MOUSEWHEEL` directly to the supported app's child window at the transcript coordinates, so the system pointer never moves or flickers.

To reduce pauses during repeated scrolling, the utility caches composer availability
and limits repeated accessibility checks. Regular arrow keys bypass the typing
handoff hook; printable keys and Space retain their existing behavior. These changes
leave the scroll-speed scale and the distance of each scroll step unchanged.

Manual click classification excludes the question card as well as the composer. Focusing an editable field with the mouse or Tab exits reading mode, preserving normal text editing with arrows and Space. If an unusual window layout is not classified correctly, use the focus shortcut.

After the shortcut requests transcript focus, the utility waits for a confirmed
focus change before entering reading mode. This accommodates delayed accessibility
updates in Claude. Navigation pressed during the transition already scrolls the
transcript instead of moving between message cards.

## Hotkey recovery

If all supported focus shortcuts are temporarily occupied, registration is retried every two seconds. Error notifications are limited to one every 30 seconds. The utility recovers automatically after a shortcut becomes available; restarting is not required.

## Privacy and security

- The utility does not modify Codex or Claude application files or Windows system settings.
- It adds a current-user startup entry only when the user explicitly enables `Start with Windows`.
- It does not require administrator privileges.
- It contacts `api.github.com` after a manual request or, when explicitly enabled, at most once every 24 hours for an automatic update check.
- It installs a low-level keyboard hook to detect the first typing key in reading mode. Key events are not logged, stored, or transmitted.
- Scrolling and focus behavior are activated only while `ChatGPT.exe` or `Codex.exe` is the foreground process, or `Claude.exe` when `Claude` is enabled, or `chrome.exe` when `Chrome` is enabled.
- The source code is included so the executable can be reviewed and rebuilt locally.

## Build from source

The repository includes a classic .NET Framework project and a build script that does not require a separate .NET SDK installation. From PowerShell:

```powershell
.\build.ps1
```

The script compiles with warnings treated as errors, runs the built-in self-tests, and writes the executable to `artifacts\CodexKeyboardScroll.exe`. It also prints the SHA-256 hash.

Visual Studio Build Tools users can build the project directly:

```powershell
msbuild .\CodexKeyboardScroll.csproj /p:Configuration=Release /p:Platform=x64
```

GitHub Actions runs the same build script for every pull request and every push to `main`.

## Project structure

- `App` — application lifecycle, tray menu, and reading-mode coordination.
- `Automation` — background UI Automation lookup and verified composer focus.
- `Configuration` — portable settings loading and atomic persistence.
- `Domain` — commands, settings values, and scroll profiles.
- `Input` — hotkeys, keyboard hook, Win32 input, and window-layout heuristics.
- `Localization` — embedded language packs, culture resolution, and English fallback.
- `Platform` — isolated Windows integrations such as optional current-user startup.
- `Presentation` — the modern tray menu, renderer, and icon resources.
- `Services` — release-update checks, persisted daily scheduling, and result modeling.
- `Assets` — transparent source artwork and multi-size active/waiting icons.
- `Tests` — dependency-free self-tests that run against the release executable.

See [CHANGELOG.md](CHANGELOG.md) for release history and [CONTRIBUTING.md](CONTRIBUTING.md) before submitting a change.

## Removal

If `Start with Windows` is enabled, turn it off first so the utility removes its startup entry. Then choose `Exit` and delete the utility directory.

## Project status

This is an independent community utility. Future Codex updates may allow individual compatibility paths to be simplified or removed, while the broader keyboard focus and navigation features can continue to evolve.

This project is not affiliated with or endorsed by OpenAI or Anthropic.

## License

[MIT](LICENSE)
