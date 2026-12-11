# Changelog

All notable changes to Codex Keyboard Scroll are documented here.

## [Unreleased]

## [2.3.1] - 2026-12-11

### Fixed

- Toggle the active Shorts player's Play/Pause button directly when Space is pressed.
- Shorten the tray option to `Shorts in Chrome` and keep the utility checkbox aligned with its label and neighboring checks.

## [2.3.0] - 2026-12-11

### Added

- Add an optional Space shortcut for pausing and resuming YouTube Shorts in Chrome.
- Toggle Chrome support with `Alt+G` while Chrome is active.

### Fixed

- Show a visible checkbox in both states of the tray menu's utility switch.
- Preserve the page focus when toggling Chrome support and align the shortcut in the tray menu.

## [2.2.3] - 2026-11-07

### Added

- Show a red crossed-out tray icon when the utility is disabled.

## [2.2.2] - 2026-11-07

### Added

- Enable or disable the utility with a left-click on its tray icon.

## [2.2.1] - 2026-10-30

### Fixed

- Improved on-screen keyboard support in Chrome.

## [2.2.0] - 2026-10-28

### Added

- Added optional Chrome scrolling with a persistent `Chrome` tray-menu switch and selection of a scroll area by clicking it.
- Recognize message fields and nearby accessible placeholders when switching focus.

## [2.1.1] - 2026-10-21

### Fixed

- Recognized the `Промпт` and `Prompt` input fields in Claude's desktop Code tab, using the existing `Claude` switch for both Chats and Code.
- Kept generic Code input labels restricted to the lower half of the window and excluded search, editor, and terminal fields.
- Stopped sending the Codex-specific menu-dismissal Escape key when switching focus in Claude.
- Reduced repeated accessibility work during scrolling by caching composer availability, checking focus less frequently, and bypassing the typing hook for regular navigation keys, without changing scroll speed or step distance.

## [2.1.0] - 2026-10-20

### Added

- Added optional support for the Claude desktop app on Windows, controlled by the `Claude` tray-menu switch and disabled by default.
- Persisted the Claude setting and limited Claude input discovery to recognized composers, without guessing an input position when accessibility discovery fails.

### Fixed

- Waited for confirmed transcript focus before enabling reading mode, so Claude's delayed accessibility focus update cannot release arrow-key capture and trigger message-card navigation.
- Routed navigation pressed during that focus transition directly to transcript scrolling while preserving modifier keys and the typing handoff.

## [2.0.5] - 2026-10-10

### Fixed

- Made the focus shortcut enter a pending question's answer field immediately; the next press returns to the transcript.
- Prioritized answer and custom response fields for the first-character typing handoff and targeted their own bounds when accessibility focus is unavailable.
- Excluded question cards from reading mode and released navigation-key capture when an editable field gains focus.
- Refreshed input discovery on the focus shortcut and avoided sending Escape to an open question.

## [2.0.4] - 2026-08-23

### Fixed

- Fixed minor reading-mode activation issues.

## [2.0.3] - 2026-08-23

### Fixed

- Fixed minor keyboard scrolling issues.

## [2.0.2] - 2026-08-23

### Changed

- Removed the ineffective manual Reading mode tray item; reading mode remains automatic and available through the focus shortcut.

## [2.0.1] - 2026-08-22

### Fixed

- Declared the .NET Framework 4.8 runtime contract and delegated TLS selection to Windows, preventing standalone builds from attempting GitHub with obsolete TLS 1.0 defaults.
- Distinguished secure-channel failures from general network failures in update-check diagnostics.
- Rebuilt update checks around a fresh HTTP client per attempt and added one retry for transient failures.
- Preserved actionable failure categories instead of collapsing every update error into an unexplained message.
- Added tray notifications for user-initiated update checks so progress and results remain visible after the menu closes.
- Normalized two-component release tags before three-component formatting and persistence.

## [2.0.0] - 2026-08-21

### Added

- Added quarter-speed (`0.25`) and half-speed (`0.5`) scrolling with exact ratios relative to level 1.
- Added a clickable version entry that opens the project repository.
- Added manual and opt-in daily GitHub Releases checks with a persistent, clickable update notice.
- Added 18 embedded interface languages with automatic Windows-language selection, immediate switching, English fallback, and completeness validation.
- Added modern multi-size application icons with visually distinct active and waiting tray states.
- Added optional current-user Windows startup registration, disabled by default.

### Changed

- Renamed `Status and diagnostics` to `Service` and grouped diagnostics, version information, and update tools there.
- Removed enabled-state notifications when opening the tray menu.
- Positioned submenus directly against the parent menu and tightened their internal spacing.
- Simplified the `0.25` and `0.5` speed labels to numeric values only.
- Vertically centered menu text and check indicators with explicit high-DPI-aware rendering.
- Rebuilt the tray menu with larger typography, high-DPI support, modern spacing, colors, and state indicators.
- Replaced the three scroll-speed presets with a monotonic 0.25–10 scale that defaults to level 5 and migrates existing settings.
- Separated localization, presentation, application state, and Windows startup integration into independently testable components.

## [1.4.1] - 2026-08-21

### Fixed

- Eliminated pointer movement and flicker during keyboard scrolling by targeting wheel messages directly at the transcript.

## [1.4.0] - 2026-08-21

### Changed

- Split the original single-file implementation into responsibility-based components.
- Simplified transcript scrolling to the reliable mouse-wheel path; UI Automation is now limited to composer discovery and focus.
- Added a classic .NET Framework project, a reproducible PowerShell build, and pull-request CI.
- Expanded dependency-free self-tests for layout classification, typing-key detection, shortcut labels, and scroll profiles.
- Added contributor guidance and documented the source layout.

### Fixed

- Prevented menu accelerators from remaining active after an Alt-based focus shortcut.

### Preserved

- Windows 10 and .NET Framework 4.8 compatibility.
- Configurable focus shortcut, scroll speed, and Space behavior.
- Automatic typing handoff, portable settings, and hotkey recovery.

## [1.3.0] - 2026-08-21

- First public release.

[Unreleased]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v2.0.4...HEAD
[2.0.4]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v2.0.3...v2.0.4
[2.0.3]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v2.0.2...v2.0.3
[2.0.2]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v2.0.1...v2.0.2
[2.0.1]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v2.0.0...v2.0.1
[2.0.0]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v1.4.1...v2.0.0
[1.4.1]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v1.4.0...v1.4.1
[1.4.0]: https://github.com/technatonuniv/CodexKeyboardScroll/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/technatonuniv/CodexKeyboardScroll/releases/tag/v1.3.0
