using System;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CodexKeyboardScroll
{
    internal static class SelfTests
    {
        internal static int Run()
        {
            int failures = 0;
            TestWindowLayout(ref failures);
            TestForegroundClickRoot(ref failures);
            TestMenuTextAlignment(ref failures);
            TestChromeToggleChord(ref failures);
            TestReplySelection(ref failures);
            TestClaudeComposerSelection(ref failures);
            TestClaudeCodeComposerSelection(ref failures);
            TestApplicationPolicy(ref failures);
            TestFocusToggle(ref failures);
            TestMenuDismissalPolicy(ref failures);
            TestTranscriptFocusSettlement(ref failures);
            TestComposerSnapshotFreshness(ref failures);
            TestTypingKeys(ref failures);
            TestTypingHookScope(ref failures);
            TestSpaceScrolling(ref failures);
            TestNavigationScrolling(ref failures);
            TestNavigationReplay(ref failures);
            TestKeyboardHookFiltering(ref failures);
            TestModifierStateClassification(ref failures);
            TestShortcutLabels(ref failures);
            TestScrollProfile(ref failures);
            TestSettingsMigration(ref failures);
            TestLocalization(ref failures);
            TestUpdateVersionParsing(ref failures);
            TestUpdateRuntime(ref failures);
            TestUpdateCheckResults(ref failures);
            TestUpdateSchedule(ref failures);
            TestDropDownPlacement(ref failures);
            TestTrayMenuEvents(ref failures);
            TestUtilityEnabledCheckbox(ref failures);
            TestClaudeTrayMenu(ref failures);
            TestChromeSupport(ref failures);
            TestChromeShortsSpace(ref failures);
            TestStartupRegistration(ref failures);
            TestIconResources(ref failures);
            TestWheelMessagePacking(ref failures);
            return failures;
        }

        private static void TestChromeToggleChord(ref int failures)
        {
            Check(ref failures, ScrollApplicationContext.IsChromeToggleChord(0x47, 0x20, true, false, false, false, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x47, 0, true, false, false, false, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x46, 0x20, true, false, false, false, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x47, 0x20, false, false, false, false, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x47, 0x20, true, true, false, false, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x47, 0x20, true, false, true, false, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x47, 0x20, true, false, false, true, true));
            Check(ref failures, !ScrollApplicationContext.IsChromeToggleChord(0x47, 0x20, true, false, false, false, false));
        }

        private static void TestMenuTextAlignment(ref int failures)
        {
            TextFormatFlags shortcut = ModernMenuRenderer.MenuTextFlags(TextFormatFlags.Right, false);
            Check(ref failures, (shortcut & TextFormatFlags.Right) == TextFormatFlags.Right);
            Check(ref failures, (shortcut & TextFormatFlags.VerticalCenter) == TextFormatFlags.VerticalCenter);
            TextFormatFlags rtl = ModernMenuRenderer.MenuTextFlags(TextFormatFlags.Right, true);
            Check(ref failures, (rtl & TextFormatFlags.RightToLeft) == TextFormatFlags.RightToLeft);
            Check(ref failures, (rtl & TextFormatFlags.Right) == TextFormatFlags.Right);
        }

        private static void TestForegroundClickRoot(ref int failures)
        {
            var browser = new IntPtr(123);
            var overlay = new IntPtr(456);
            Check(ref failures, NativeInput.IsForegroundClickRoot(browser, browser));
            Check(ref failures, !NativeInput.IsForegroundClickRoot(browser, overlay));
            Check(ref failures, !NativeInput.IsForegroundClickRoot(browser, IntPtr.Zero));
            Check(ref failures, !NativeInput.IsForegroundClickRoot(IntPtr.Zero, IntPtr.Zero));
        }

        private static void TestWindowLayout(ref int failures)
        {
            var normal = new NativeInput.Rect(100, 100, 1300, 900);
            Check(ref failures, WindowLayout.IsTranscriptClick(normal, new Point(700, 400)));
            Check(ref failures, !WindowLayout.IsTranscriptClick(normal, new Point(200, 400)));
            Check(ref failures, !WindowLayout.IsTranscriptClick(normal, new Point(700, 120)));
            Check(ref failures, !WindowLayout.IsTranscriptClick(normal, new Point(700, 850)));

            var composer = new NativeInput.Rect(350, 760, 1050, 880);
            Check(ref failures,
                WindowLayout.IsTranscriptClick(normal, new Point(700, 740), composer));
            Check(ref failures,
                !WindowLayout.IsTranscriptClick(normal, new Point(700, 760), composer));
            Check(ref failures,
                !WindowLayout.IsTranscriptClick(normal, new Point(700, 820), composer));

            var invalidComposer = new NativeInput.Rect(350, 300, 1050, 420);
            Check(ref failures,
                !WindowLayout.IsTranscriptClick(normal, new Point(700, 740), invalidComposer));

            var question = new NativeInput.Rect(350, 300, 1050, 750);
            Check(ref failures,
                WindowLayout.IsTranscriptClick(normal, new Point(700, 250), question, true));
            Check(ref failures,
                !WindowLayout.IsTranscriptClick(normal, new Point(700, 320), question, true));
            Check(ref failures,
                !WindowLayout.IsTranscriptClick(normal, new Point(700, 700), question, true));

            var narrow = new NativeInput.Rect(20, 30, 720, 730);
            Check(ref failures, WindowLayout.IsTranscriptClick(narrow, new Point(200, 300)));
            Check(ref failures, !WindowLayout.IsTranscriptClick(narrow, new Point(10, 300)));

            Point scroll = WindowLayout.ScrollTarget(normal);
            Point composerTarget = WindowLayout.ComposerTarget(normal);
            Check(ref failures, Contains(normal, scroll));
            Check(ref failures, Contains(normal, composerTarget));
            Check(ref failures, composerTarget.Y > scroll.Y);
        }

        private static void TestReplySelection(ref int failures)
        {
            var window = new System.Windows.Rect(0, 0, 1920, 1042);
            var main = new System.Windows.Rect(504, 918, 891, 55);
            var answer = new System.Windows.Rect(545, 800, 712, 25);
            double mainScore;
            double replyScore;
            double ignored;
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                main, window, "Ask Codex", true, true, false, out mainScore));
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                answer, window, "Or write your own response", true, true, false, out replyScore));
            Check(ref failures, replyScore > mainScore);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                answer, window, "\u041e\u0442\u0432\u0435\u0442...", true, true, false, out replyScore));
            Check(ref failures, replyScore > mainScore);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                answer, window, "Answer...", true, true, false, out replyScore));
            Check(ref failures, replyScore > mainScore);

            var upperAnswer = new System.Windows.Rect(545, 400, 712, 25);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                upperAnswer, window, "Your response", true, true, false, out replyScore));
            Check(ref failures, replyScore > mainScore);
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                upperAnswer, window, "Search", true, true, false, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                answer, window, "Answer", false, true, false, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                answer, window, "Answer", true, false, false, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                answer, window, "Answer", true, true, true, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                new System.Windows.Rect(545, 1100, 712, 25), window,
                "Answer", true, true, false, out ignored));

            var offsetWindow = new System.Windows.Rect(-1920, 0, 1920, 1042);
            var offsetAnswer = new System.Windows.Rect(-1375, 800, 712, 25);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                offsetAnswer, offsetWindow, "Answer", true, true, false, out replyScore));
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                main, window, string.Empty, true, true, false, out mainScore));
        }

        private static void TestFocusToggle(ref int failures)
        {
            Check(ref failures, !ScrollApplicationContext.ShouldFocusInput(false, false, false));
            Check(ref failures, ScrollApplicationContext.ShouldFocusInput(true, false, false));
            Check(ref failures, ScrollApplicationContext.ShouldFocusInput(false, true, false));
            Check(ref failures, ScrollApplicationContext.ShouldFocusInput(true, true, false));
            Check(ref failures, !ScrollApplicationContext.ShouldFocusInput(false, true, true));
        }

        private static void TestTranscriptFocusSettlement(ref int failures)
        {
            // A click can return before Chromium has moved focus from its editor.
            // Even an early non-edit observation must wait for the settle period.
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                0, true, true, false) == TranscriptFocusState.Waiting);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                99, true, true, false) == TranscriptFocusState.Waiting);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                100, true, true, false) == TranscriptFocusState.Ready);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                999, true, true, false) == TranscriptFocusState.Ready);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                1000, true, true, false) == TranscriptFocusState.Cancelled);

            foreach (int elapsed in new[] { 100, 999 })
            {
                Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                    elapsed, true, false, false) == TranscriptFocusState.Waiting);
                Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                    elapsed, true, false, true) == TranscriptFocusState.Waiting);
                Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                    elapsed, true, true, true) == TranscriptFocusState.Waiting);
            }
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                1000, true, false, false) == TranscriptFocusState.Cancelled);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                1000, true, true, true) == TranscriptFocusState.Cancelled);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                100, false, true, false) == TranscriptFocusState.Cancelled);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                0, false, false, false) == TranscriptFocusState.Cancelled);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                -1, true, true, false) == TranscriptFocusState.Cancelled);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                unchecked(int.MaxValue + 1), true, true, false) == TranscriptFocusState.Cancelled);

            // TickCount rollover remains valid when unchecked subtraction produces
            // a positive short interval; a negative elapsed interval is rejected.
            int acrossTickRollover = unchecked((int.MinValue + 50) - (int.MaxValue - 49));
            Check(ref failures, acrossTickRollover == 100);
            Check(ref failures, ScrollApplicationContext.GetTranscriptFocusState(
                acrossTickRollover, true, true, false) == TranscriptFocusState.Ready);

            // Observed Chromium sequence: Edit, transient unknown focus, then Group.
            var sequence = new[]
            {
                ScrollApplicationContext.GetTranscriptFocusState(0, true, true, true),
                ScrollApplicationContext.GetTranscriptFocusState(120, true, true, true),
                ScrollApplicationContext.GetTranscriptFocusState(180, true, false, false),
                ScrollApplicationContext.GetTranscriptFocusState(240, true, true, false)
            };
            Check(ref failures, sequence.SequenceEqual(new[]
            {
                TranscriptFocusState.Waiting, TranscriptFocusState.Waiting,
                TranscriptFocusState.Waiting, TranscriptFocusState.Ready
            }));
        }

        private static void TestMenuDismissalPolicy(ref int failures)
        {
            foreach (bool usesAlt in new[] { false, true })
            {
                foreach (bool hasReply in new[] { false, true })
                {
                    Check(ref failures, !ScrollApplicationContext.ShouldDismissMenuMode(
                        ChatApplication.Claude, usesAlt, hasReply));
                    Check(ref failures, !ScrollApplicationContext.ShouldDismissMenuMode(
                        ChatApplication.None, usesAlt, hasReply));
                }
            }
            Check(ref failures, ScrollApplicationContext.ShouldDismissMenuMode(
                ChatApplication.Codex, true, false));
            Check(ref failures, !ScrollApplicationContext.ShouldDismissMenuMode(
                ChatApplication.Codex, true, true));
            Check(ref failures, !ScrollApplicationContext.ShouldDismissMenuMode(
                ChatApplication.Codex, false, false));
            Check(ref failures, !ScrollApplicationContext.ShouldDismissMenuMode(
                ChatApplication.Codex, false, true));
        }

        private static void TestClaudeComposerSelection(ref int failures)
        {
            var window = new System.Windows.Rect(0, 0, 1920, 1042);
            var main = new System.Windows.Rect(504, 918, 891, 55);
            var welcome = new System.Windows.Rect(504, 400, 891, 55);
            double russianScore;
            double englishScore;
            double ignored;
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                main, window, "Напишите запрос для Claude", true, true, false,
                ChatApplication.Claude, out russianScore));
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                main, window, "Reply to Claude", true, true, false,
                ChatApplication.Claude, out englishScore));
            // "Reply" names Claude's ordinary composer and must not receive
            // Codex's pending-question priority.
            Check(ref failures, englishScore == russianScore);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                welcome, window, "Reply to Claude", true, true, false,
                ChatApplication.Claude, out ignored));

            foreach (string name in new[]
            {
                string.Empty, "Search", "Search Claude", "Settings",
                "Claude", "Answer", "Your response", "Ask Codex", "Message"
            })
            {
                Check(ref failures, !ComposerLocator.TryScoreCandidate(
                    main, window, name, true, true, false,
                    ChatApplication.Claude, out ignored));
            }
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                main, window, "Reply to Claude", false, true, false,
                ChatApplication.Claude, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                main, window, "Reply to Claude", true, false, false,
                ChatApplication.Claude, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                main, window, "Reply to Claude", true, true, true,
                ChatApplication.Claude, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                new System.Windows.Rect(504, 1100, 891, 55), window,
                "Reply to Claude", true, true, false, ChatApplication.Claude, out ignored));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(
                main, window, "Reply to Claude", true, true, false,
                ChatApplication.None, out ignored));

            var offsetWindow = new System.Windows.Rect(-1920, 0, 1920, 1042);
            var offsetMain = new System.Windows.Rect(-1416, 918, 891, 55);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                offsetMain, offsetWindow, "Reply to Claude", true, true, false,
                ChatApplication.Claude, out englishScore));
            Check(ref failures, englishScore == russianScore);

            double legacyScore;
            double codexScore;
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                main, window, string.Empty, true, true, false, out legacyScore));
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                main, window, string.Empty, true, true, false,
                ChatApplication.Codex, out codexScore));
            Check(ref failures, legacyScore == codexScore);
            Check(ref failures, ComposerLocator.TryScoreCandidate(
                welcome, window, "Your response", true, true, false,
                ChatApplication.Codex, out codexScore));
            Check(ref failures, codexScore > russianScore);
        }

        private static void TestApplicationPolicy(ref int failures)
        {
            foreach (string name in new[] { "ChatGPT", "CHATGPT", "Codex", "codex" })
            {
                ChatApplication application = NativeInput.ClassifyProcessName(name);
                Check(ref failures, application == ChatApplication.Codex);
                Check(ref failures, NativeInput.IsApplicationEnabled(application, false));
                Check(ref failures, NativeInput.IsApplicationEnabled(application, true));
            }
            foreach (string name in new[] { "Claude", "CLAUDE", "claude" })
            {
                ChatApplication application = NativeInput.ClassifyProcessName(name);
                Check(ref failures, application == ChatApplication.Claude);
                Check(ref failures, !NativeInput.IsApplicationEnabled(application, false));
                Check(ref failures, NativeInput.IsApplicationEnabled(application, true));
            }
            foreach (string name in new[]
            {
                null, string.Empty, "msedge", "ClaudeCode", "Claude Helper",
                "MyClaude", "Claude.exe", "Claude ", "ChatGPTHelper", "CodexCLI"
            })
            {
                ChatApplication application = NativeInput.ClassifyProcessName(name);
                Check(ref failures, application == ChatApplication.None);
                Check(ref failures, !NativeInput.IsApplicationEnabled(application, false));
                Check(ref failures, !NativeInput.IsApplicationEnabled(application, true));
            }
        }

        private static void TestClaudeCodeComposerSelection(ref int failures)
        {
            // Captured from Claude's native Code tab: an enabled, focusable Edit
            // named "Промпт", with no AutomationId or HelpText to identify it.
            var window = new System.Windows.Rect(-9, -9, 1938, 1060);
            var codeInput = new System.Windows.Rect(607, 948, 811, 26);
            double codeScore;
            double chatScore;
            double ignored;
            foreach (string name in new[] { "Промпт", "Prompt", " prompt: ", "ПРОМПТ…", "Prompt..." })
            {
                Check(ref failures, ComposerLocator.TryScoreCandidate(
                    codeInput, window, name, true, true, false,
                    ChatApplication.Claude, out codeScore));
                Check(ref failures, ComposerLocator.TryScoreCandidate(
                    codeInput, window, "Reply to Claude", true, true, false,
                    ChatApplication.Claude, out chatScore));
                Check(ref failures, codeScore == chatScore);
            }

            var upperInput = new System.Windows.Rect(607, 400, 811, 26);
            var beforeHalf = new System.Windows.Rect(607, 520, 811, 26);
            var atHalf = new System.Windows.Rect(607, 521, 811, 26);
            foreach (string name in new[] { "Промпт", "Prompt" })
            {
                Check(ref failures, !ComposerLocator.TryScoreCandidate(
                    upperInput, window, name, true, true, false,
                    ChatApplication.Claude, out ignored));
                Check(ref failures, !ComposerLocator.TryScoreCandidate(
                    beforeHalf, window, name, true, true, false,
                    ChatApplication.Claude, out ignored));
                Check(ref failures, ComposerLocator.TryScoreCandidate(
                    atHalf, window, name, true, true, false,
                    ChatApplication.Claude, out ignored));
            }
            foreach (string name in new[] { "Напишите запрос для Claude", "Reply to Claude" })
            {
                Check(ref failures, ComposerLocator.TryScoreCandidate(
                    upperInput, window, name, true, true, false,
                    ChatApplication.Claude, out ignored));
            }
            foreach (string name in new[]
            {
                "Search Prompt", "Prompt editor", "Prompt settings", "Terminal",
                "Terminal prompt", "Command Prompt", "Промпт терминала", "Поиск промпта"
            })
            {
                Check(ref failures, !ComposerLocator.TryScoreCandidate(
                    codeInput, window, name, true, true, false,
                    ChatApplication.Claude, out ignored));
            }
        }

        private static void TestTypingKeys(ref int failures)
        {
            Check(ref failures, PrintableKeyClassifier.IsTypingKey(0x41, true));
            Check(ref failures, PrintableKeyClassifier.IsTypingKey(0x30, true));
            Check(ref failures, PrintableKeyClassifier.IsTypingKey(0x60, true));
            Check(ref failures, PrintableKeyClassifier.IsTypingKey(0xBA, true));
            Check(ref failures, PrintableKeyClassifier.IsTypingKey(0x20, false));
            Check(ref failures, !PrintableKeyClassifier.IsTypingKey(0x20, true));
            Check(ref failures, !PrintableKeyClassifier.IsTypingKey(0x26, true));
            Check(ref failures, !PrintableKeyClassifier.IsTypingKey(0x70, true));
        }

        private static void TestComposerSnapshotFreshness(ref int failures)
        {
            Check(ref failures, ComposerLocator.IsComposerSnapshotFresh(0));
            Check(ref failures, ComposerLocator.IsComposerSnapshotFresh(2000));
            Check(ref failures, ComposerLocator.IsComposerSnapshotFresh(2499));
            Check(ref failures, !ComposerLocator.IsComposerSnapshotFresh(2500));
            Check(ref failures, !ComposerLocator.IsComposerSnapshotFresh(-1));
            Check(ref failures, !ComposerLocator.IsComposerSnapshotFresh(int.MinValue));
            Check(ref failures, !ComposerLocator.IsComposerSnapshotFresh(int.MaxValue));
        }

        private static void TestTypingHookScope(ref int failures)
        {
            // Repeated navigation is handled by registered hotkeys, without
            // invoking the typing handoff and its accessibility lookup.
            foreach (uint key in new uint[] { 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28 })
            {
                Check(ref failures, !PrintableKeyClassifier.NeedsTypingHook(key));
            }
            // Space must still reach the hook for configurable page scrolling;
            // printable keys must retain first-character handoff to the composer.
            foreach (uint key in new uint[]
            {
                0x20, 0x41, 0x5A, 0x30, 0x39, 0x60, 0x69, 0x6B, 0x6F, 0xBA, 0xDB, 0xE2
            })
            {
                Check(ref failures, PrintableKeyClassifier.NeedsTypingHook(key));
                Check(ref failures, !PrintableKeyClassifier.IsModifierKey(key));
            }
            foreach (uint key in new uint[]
            {
                0x10, 0x11, 0x12, 0x5B, 0x5C, 0xA0, 0xA1, 0xA2, 0xA3, 0xA4, 0xA5
            })
            {
                Check(ref failures, !PrintableKeyClassifier.NeedsTypingHook(key));
                Check(ref failures, PrintableKeyClassifier.IsModifierKey(key));
            }
            foreach (uint key in new uint[] { 0x09, 0x0D, 0x1B, 0x70 })
            {
                Check(ref failures, !PrintableKeyClassifier.NeedsTypingHook(key));
                Check(ref failures, !PrintableKeyClassifier.IsModifierKey(key));
            }
        }

        private static void TestSpaceScrolling(ref int failures)
        {
            Check(ref failures,
                PrintableKeyClassifier.SpaceScrollCommand(0x20, true, false, false)
                    == ScrollCommand.PageDown);
            Check(ref failures,
                PrintableKeyClassifier.SpaceScrollCommand(0x20, true, true, false)
                    == ScrollCommand.PageUp);
            Check(ref failures,
                !PrintableKeyClassifier.SpaceScrollCommand(0x20, false, true, false).HasValue);
            Check(ref failures,
                !PrintableKeyClassifier.SpaceScrollCommand(0x20, true, true, true).HasValue);
            Check(ref failures,
                !PrintableKeyClassifier.SpaceScrollCommand(0x41, true, true, false).HasValue);
        }

        private static void TestNavigationScrolling(ref int failures)
        {
            foreach (uint modifier in new uint[] { 0x10, 0x11, 0x12, 0x5B, 0x5C,
                0xA0, 0xA1, 0xA2, 0xA3, 0xA4, 0xA5 })
            {
                Check(ref failures, PrintableKeyClassifier.IsModifierKey(modifier));
            }
            Check(ref failures, !PrintableKeyClassifier.IsModifierKey(0x41));
            Check(ref failures, !PrintableKeyClassifier.IsModifierKey(0x20));
            Check(ref failures, !PrintableKeyClassifier.IsModifierKey(0x26));

            uint[] keys = { 0x26, 0x28, 0x21, 0x22 };
            ScrollCommand[] commands =
            {
                ScrollCommand.LineUp, ScrollCommand.LineDown,
                ScrollCommand.PageUp, ScrollCommand.PageDown
            };
            for (int index = 0; index < keys.Length; index++)
            {
                uint key = keys[index];
                Check(ref failures, PrintableKeyClassifier.NavigationScrollCommand(
                    key, false, false) == commands[index]);
                Check(ref failures, !PrintableKeyClassifier.IsTypingKey(key, false));
                Check(ref failures, !PrintableKeyClassifier.IsTypingKey(key, true));
                // Modified navigation belongs to the app (selection, shortcuts).
                Check(ref failures, !PrintableKeyClassifier.NavigationScrollCommand(
                    key, true, false).HasValue);
                Check(ref failures, !PrintableKeyClassifier.NavigationScrollCommand(
                    key, false, true).HasValue);
                Check(ref failures, !PrintableKeyClassifier.NavigationScrollCommand(
                    key, true, true).HasValue);
            }

            foreach (uint key in new uint[]
            {
                0x41, 0x30, 0xBA, 0x20, 0x25, 0x27, 0x23, 0x24, 0x0D
            })
            {
                Check(ref failures, !PrintableKeyClassifier.NavigationScrollCommand(
                    key, false, false).HasValue);
            }
        }

        private static void TestKeyboardHookFiltering(ref int failures)
        {
            Check(ref failures, KeyboardHook.ShouldProcess(IntPtr.Zero));
            Check(ref failures, KeyboardHook.ShouldProcess(new IntPtr(1)));
            Check(ref failures, !KeyboardHook.ShouldProcess(NativeInput.SyntheticInputMarker));
        }

        private static void TestNavigationReplay(ref int failures)
        {
            // Leaving reading mode must pass through the intercepted key:
            // Space is not interchangeable with a Page Down key in another app.
            KeyboardStroke space = NativeInput.NavigationStroke(0x20);
            Check(ref failures, space.VirtualKey == 0x20);
            Check(ref failures, (space.Flags & 0x01) == 0);
            foreach (uint key in new uint[] { 0x26, 0x28, 0x21, 0x22 })
            {
                KeyboardStroke navigation = NativeInput.NavigationStroke(key);
                Check(ref failures, navigation.VirtualKey == key);
                Check(ref failures, (navigation.Flags & 0x01) != 0);
            }
        }

        private static void TestModifierStateClassification(ref int failures)
        {
            Check(ref failures, NativeInput.StickyShiftModifierActive(0x01000000));
            Check(ref failures, NativeInput.StickyShiftModifierActive(0x00020000));
            Check(ref failures, !NativeInput.StickyShiftModifierActive(0));
            Check(ref failures, NativeInput.StickyCommandModifierActive(0x04000000));
            Check(ref failures, NativeInput.StickyCommandModifierActive(0x00100000));
            Check(ref failures, !NativeInput.StickyCommandModifierActive(0x01010000));
        }

        private static void TestShortcutLabels(ref int failures)
        {
            Check(ref failures, UtilitySettings.ShortcutText(FocusShortcut.AltF) == "Alt+F");
            Check(ref failures, UtilitySettings.ShortcutText(FocusShortcut.CtrlAltF) == "Ctrl+Alt+F");
            Check(ref failures, UtilitySettings.ShortcutText(FocusShortcut.CtrlShiftF) == "Ctrl+Shift+F");
            Check(ref failures, UtilitySettings.ShortcutUsesAlt(FocusShortcut.AltF));
            Check(ref failures, UtilitySettings.ShortcutUsesAlt(FocusShortcut.CtrlAltF));
            Check(ref failures, !UtilitySettings.ShortcutUsesAlt(FocusShortcut.CtrlShiftF));
        }

        private static void TestScrollProfile(ref int failures)
        {
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineUp, 0.25m) == 8);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineUp, 0.5m) == 16);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineUp, 1m) == 32);
            Check(ref failures,
                ScrollProfile.WheelDelta(ScrollCommand.LineUp, 0.5m) * 2
                    == ScrollProfile.WheelDelta(ScrollCommand.LineUp, 1m));
            Check(ref failures,
                ScrollProfile.WheelDelta(ScrollCommand.LineUp, 0.25m) * 4
                    == ScrollProfile.WheelDelta(ScrollCommand.LineUp, 1m));
            Check(ref failures,
                ScrollProfile.WheelDelta(ScrollCommand.PageUp, 0.5m) * 2
                    == ScrollProfile.WheelDelta(ScrollCommand.PageUp, 1m));
            Check(ref failures,
                ScrollProfile.WheelDelta(ScrollCommand.PageUp, 0.25m) * 4
                    == ScrollProfile.WheelDelta(ScrollCommand.PageUp, 1m));
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineDown, 5) == -120);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineUp, 10) == 540);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.PageUp, 5) == 840);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.PageDown, 10) == -3240);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineUp, 0) == 8);
            Check(ref failures, ScrollProfile.WheelDelta(ScrollCommand.LineUp, 11) == 540);
            Check(ref failures, ScrollProfile.DisplayLevel(0.25m) == "0.25");
            Check(ref failures, ScrollProfile.DisplayLevel(0.5m) == "0.5");

            int previous = 0;
            foreach (decimal level in ScrollProfile.SupportedLevels)
            {
                int current = ScrollProfile.WheelDelta(ScrollCommand.LineUp, level);
                Check(ref failures, current > previous);
                previous = current;
            }
        }

        private static void TestSettingsMigration(ref int failures)
        {
            var defaults = new UtilitySettings();
            Check(ref failures, defaults.ScrollSpeedLevel == ScrollProfile.DefaultLevel);
            Check(ref failures, defaults.LanguageCode == LocalizationManager.SystemLanguageCode);
            Check(ref failures, defaults.SpaceScroll);
            Check(ref failures, !defaults.ClaudeEnabled);
            Check(ref failures, defaults.Serialize().Contains("ClaudeEnabled=False"));
            Check(ref failures, !defaults.AutomaticUpdateChecks);
            Check(ref failures, !defaults.LastUpdateCheckUtc.HasValue);
            Check(ref failures, defaults.LatestKnownVersion.Length == 0);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("Slow") == 2);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("Normal") == 5);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("Fast") == 8);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("0.25") == 0.25m);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("0.5") == 0.5m);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("0") == 0.25m);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("99") == 10);
            Check(ref failures, UtilitySettings.ParseScrollSpeed("invalid") == ScrollProfile.DefaultLevel);

            var persisted = new UtilitySettings();
            UtilitySettings.Apply(persisted, "AutomaticUpdateChecks", "True");
            UtilitySettings.Apply(persisted, "LastUpdateCheckUtc", "2026-08-21T10:15:30.0000000Z");
            UtilitySettings.Apply(persisted, "LatestKnownVersion", "2.1.0");
            Check(ref failures, persisted.AutomaticUpdateChecks);
            Check(ref failures, persisted.LastUpdateCheckUtc == new DateTime(
                2026, 8, 21, 10, 15, 30, DateTimeKind.Utc));
            Check(ref failures, persisted.LatestKnownVersion == "2.1.0");
            string[] serialized = persisted.Serialize();
            Check(ref failures, serialized.Contains("AutomaticUpdateChecks=True"));
            Check(ref failures, serialized.Contains(
                "LastUpdateCheckUtc=2026-08-21T10:15:30.0000000Z"));
            Check(ref failures, serialized.Contains("LatestKnownVersion=2.1.0"));

            UtilitySettings.Apply(persisted, "ClaudeEnabled", "invalid");
            Check(ref failures, !persisted.ClaudeEnabled);
            UtilitySettings.Apply(persisted, "claudeenabled", "tRuE");
            Check(ref failures, persisted.ClaudeEnabled);
            UtilitySettings.Apply(persisted, "ClaudeEnabled", "invalid");
            Check(ref failures, persisted.ClaudeEnabled);
            serialized = persisted.Serialize();
            Check(ref failures, serialized.Contains("ClaudeEnabled=True"));
            var restored = new UtilitySettings();
            foreach (string line in serialized)
            {
                string[] parts = line.Split(new[] { '=' }, 2);
                UtilitySettings.Apply(restored, parts[0], parts[1]);
            }
            Check(ref failures, restored.ClaudeEnabled);
            UtilitySettings.Apply(restored, "ClaudeEnabled", "False");
            Check(ref failures, !restored.ClaudeEnabled);
            Check(ref failures, restored.Serialize().Contains("ClaudeEnabled=False"));
        }

        private static void TestUpdateVersionParsing(ref int failures)
        {
            Version version;
            Check(ref failures, UpdateCheckService.TryParseReleaseTag("v2.1.0", out version));
            Check(ref failures, version != null && version.Equals(new Version(2, 1, 0)));
            Check(ref failures, UpdateCheckService.TryParseReleaseTag("v2.1", out version));
            Check(ref failures, version != null && version.Equals(new Version(2, 1, 0)));
            Check(ref failures, version.ToString(3) == "2.1.0");
            Check(ref failures, UpdateCheckService.TryParseReleaseTag("v2.1-beta", out version));
            Check(ref failures, version != null && version.Equals(new Version(2, 1, 0)));
            Check(ref failures, version.ToString(3) == "2.1.0");
            Check(ref failures, version.CompareTo(new Version(2, 0, 1, 0)) > 0);
            Check(ref failures, UpdateCheckService.TryParseReleaseTag("2.0.1+build.4", out version));
            Check(ref failures, version != null && version.Equals(new Version(2, 0, 1)));
            Check(ref failures, !UpdateCheckService.TryParseReleaseTag("release", out version));
            Check(ref failures,
                RepositoryLinks.LatestReleaseApiUrl.StartsWith(
                    "https://api.github.com/",
                    StringComparison.Ordinal));
            Check(ref failures, RepositoryLinks.LatestReleaseUrl.EndsWith(
                "/releases/latest",
                StringComparison.Ordinal));
        }

        private static void TestUpdateCheckResults(ref int failures)
        {
            int attempts = 0;
            using (var service = new UpdateCheckService(delegate
            {
                attempts++;
                return new StubHttpHandler(delegate
                {
                    if (attempts == 1)
                    {
                        return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
                    }
                    return JsonResponse("{\"tag_name\":\"v2.0.0\"}");
                });
            }))
            {
                UpdateCheckResult result = service.CheckAsync(
                    new Version(2, 0, 1, 0)).GetAwaiter().GetResult();
                Check(ref failures, attempts == 2);
                Check(ref failures, result.Status == UpdateCheckStatus.UpToDate);
                Check(ref failures, result.LatestVersion.Equals(new Version(2, 0, 0)));
                Check(ref failures, result.FailureKind == UpdateCheckFailureKind.None);
            }

            attempts = 0;
            using (var service = new UpdateCheckService(delegate
            {
                attempts++;
                return new StubHttpHandler(delegate
                {
                    return new HttpResponseMessage(HttpStatusCode.Forbidden);
                });
            }))
            {
                UpdateCheckResult result = service.CheckAsync(
                    new Version(2, 0, 1, 0)).GetAwaiter().GetResult();
                Check(ref failures, attempts == 1);
                Check(ref failures, result.Status == UpdateCheckStatus.Failed);
                Check(ref failures, result.FailureKind == UpdateCheckFailureKind.HttpResponse);
                Check(ref failures, result.HttpStatusCode == 403);
                Check(ref failures, !result.IsTransient);
            }

            var secureFailure = new HttpRequestException(
                "request failed",
                new WebException(
                    "secure channel failed",
                    WebExceptionStatus.SecureChannelFailure));
            Check(ref failures,
                UpdateCheckService.ClassifyRequestFailure(secureFailure)
                    == UpdateCheckFailureKind.SecureConnection);
            Check(ref failures,
                UpdateCheckService.ClassifyRequestFailure(new HttpRequestException("offline"))
                    == UpdateCheckFailureKind.Network);
        }

        private static void TestUpdateRuntime(ref int failures)
        {
            var target = (TargetFrameworkAttribute)Assembly.GetExecutingAssembly()
                .GetCustomAttributes(typeof(TargetFrameworkAttribute), false)
                .SingleOrDefault();
            Check(ref failures, target != null);
            Check(ref failures,
                target != null && target.FrameworkName == ".NETFramework,Version=v4.8");
            Check(ref failures,
                ServicePointManager.SecurityProtocol == SecurityProtocolType.SystemDefault);
        }

        private static HttpResponseMessage JsonResponse(string json)
        {
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }

        private static void TestUpdateSchedule(ref int failures)
        {
            DateTime now = new DateTime(2026, 8, 21, 12, 0, 0, DateTimeKind.Utc);
            Check(ref failures, !UpdateCheckSchedule.IsDue(false, null, now));
            Check(ref failures, UpdateCheckSchedule.IsDue(true, null, now));
            Check(ref failures, !UpdateCheckSchedule.IsDue(
                true,
                now.Add(UpdateCheckSchedule.Interval).AddMinutes(-1),
                now.Add(UpdateCheckSchedule.Interval)));
            Check(ref failures, UpdateCheckSchedule.IsDue(
                true,
                now,
                now.Add(UpdateCheckSchedule.Interval)));
            Check(ref failures, UpdateCheckSchedule.IsDue(true, now.AddMinutes(1), now));
        }

        private static void TestDropDownPlacement(ref int failures)
        {
            var workingArea = new Rectangle(0, 0, 1920, 1080);
            var centeredOwner = new Rectangle(600, 100, 360, 500);
            Check(ref failures, TrayMenuView.AlignedDropDownX(
                centeredOwner,
                320,
                workingArea,
                true) == centeredOwner.Right - 1);
            Check(ref failures, TrayMenuView.AlignedDropDownX(
                centeredOwner,
                320,
                workingArea,
                false) == centeredOwner.Left - 320 + 1);

            var rightEdgeOwner = new Rectangle(1700, 100, 220, 500);
            Check(ref failures, TrayMenuView.AlignedDropDownX(
                rightEdgeOwner,
                320,
                workingArea,
                true) == rightEdgeOwner.Left - 320 + 1);
        }

        private static void TestTrayMenuEvents(ref int failures)
        {
            var settings = new UtilitySettings();
            var localizer = new LocalizationManager("en");
            using (var view = new TrayMenuView(localizer, settings, false))
            {
                bool repositoryRequested = false;
                bool updateRequested = false;
                bool automaticUpdatesEnabled = false;
                bool latestReleaseRequested = false;
                decimal selectedSpeed = 0m;
                view.OpenRepositoryRequested += delegate { repositoryRequested = true; };
                view.CheckUpdatesRequested += delegate { updateRequested = true; };
                view.AutomaticUpdateChecksChanged += delegate(bool enabled)
                {
                    automaticUpdatesEnabled = enabled;
                };
                view.OpenLatestReleaseRequested += delegate { latestReleaseRequested = true; };
                view.SpeedChanged += delegate(decimal level) { selectedSpeed = level; };

                var service = (ToolStripMenuItem)view.Menu.Items["serviceMenu"];
                ((ToolStripMenuItem)service.DropDownItems["versionItem"]).PerformClick();
                ((ToolStripMenuItem)service.DropDownItems["checkUpdatesItem"]).PerformClick();
                ((ToolStripMenuItem)service.DropDownItems["automaticUpdatesItem"]).PerformClick();
                view.SetUpdateCheckStatus(
                    UpdateCheckStatus.UpdateAvailable,
                    new Version(2, 1, 0));
                var available = (ToolStripMenuItem)view.Menu.Items["updateAvailableItem"];
                available.PerformClick();

                var speed = (ToolStripMenuItem)view.Menu.Items["speedMenu"];
                ((ToolStripMenuItem)speed.DropDownItems[0]).PerformClick();
                Check(ref failures, !view.Menu.Items.Cast<ToolStripItem>()
                    .Any(item => item.Text == "Reading mode"));
                Check(ref failures, repositoryRequested);
                Check(ref failures, updateRequested);
                Check(ref failures, automaticUpdatesEnabled);
                Check(ref failures, latestReleaseRequested);
                Check(ref failures, selectedSpeed == 0.25m);
                Check(ref failures, available.Available);
                Check(ref failures, speed.DropDownItems[0].Text == "0.25");
                Check(ref failures, speed.DropDownItems[1].Text == "0.5");
                Check(ref failures, service.DropDownDirection == ToolStripDropDownDirection.Right);
                Check(ref failures, service.DropDown.Padding.Top <= 2);
                Check(ref failures, service.DropDown.Padding.Bottom <= 2);
                Check(ref failures, service.DropDown.Margin == Padding.Empty);
                Check(ref failures, ((ToolStripDropDownMenu)service.DropDown).ShowCheckMargin);
                Check(ref failures, ((ToolStripDropDownMenu)speed.DropDown).ShowCheckMargin);

                var status = (ToolStripMenuItem)service.DropDownItems["updateStatusItem"];
                view.SetUpdateCheckStatus(
                    UpdateCheckStatus.Failed,
                    null,
                    "HTTP 403");
                Check(ref failures, status.Text.Contains("HTTP 403"));
                view.SetUpdateCheckStatus(
                    UpdateCheckStatus.UpToDate,
                    new Version(2, 0, 1));
                Check(ref failures, status.Text.Contains("2.0.1"));
            }
        }

        private static void TestUtilityEnabledCheckbox(ref int failures)
        {
            var settings = new UtilitySettings();
            var localizer = new LocalizationManager("en");
            using (var view = new TrayMenuView(localizer, settings, false))
            {
                var item = (ToolStripMenuItem)view.Menu.Items[TrayMenuView.UtilityEnabledItemName];
                var state = new TrayMenuState { ShortcutText = "Alt+F" };
                view.Menu.PerformLayout();
                var renderer = (ModernMenuRenderer)view.Menu.Renderer;
                using (var bitmap = new Bitmap(item.Width, item.Height))
                {
                    bitmap.SetResolution(120, 120);
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        var text = new Rectangle(34, 0, item.Width - 40, item.Height);
                        var render = new ToolStripItemTextRenderEventArgs(graphics, item, item.Text,
                            text, item.ForeColor, item.Font, TextFormatFlags.Left);
                        Rectangle box = ModernMenuRenderer.UtilityCheckBounds(text, item.Size, false);
                        Check(ref failures, box.Left == 5 && box.Right == text.Left - 11 && box.Width == 18);
                        var rtl = new Rectangle(6, 0, item.Width - 40, item.Height);
                        Rectangle rtlBox = ModernMenuRenderer.UtilityCheckBounds(rtl, item.Size, true);
                        Check(ref failures, rtlBox.Left == rtl.Right + 11 && rtlBox.Right == item.Width - 5);
                        state.Mode = ApplicationMode.Disabled;
                        view.UpdateState(state, settings);
                        renderer.DrawItemText(render);
                        Check(ref failures, !item.Checked && bitmap.GetPixel(box.Left + 9, box.Top + 3).ToArgb() == Color.White.ToArgb());

                        state.Mode = ApplicationMode.Waiting;
                        view.UpdateState(state, settings);
                        renderer.DrawItemText(render);
                        Check(ref failures, item.Checked && bitmap.GetPixel(box.Left + 9, box.Top + 3).ToArgb()
                            == Color.FromArgb(37, 99, 235).ToArgb());
                    }
                }
            }
        }

        private static void TestLocalization(ref int failures)
        {
            var localizer = new LocalizationManager("en");
            string error;
            Check(ref failures, localizer.ValidateAll(out error));
            Check(ref failures, localizer.Languages.Count() >= 18);

            localizer.SetLanguage("ru");
            Check(ref failures, localizer.Text(UiText.MenuExit) == "Выход");
            localizer.SetLanguage("zh-CN");
            Check(ref failures, localizer.EffectiveLanguageCode == "zh-Hans");
            localizer.SetLanguage("unknown");
            Check(ref failures, localizer.EffectiveLanguageCode == "en");
            localizer.SetLanguage(LocalizationManager.SystemLanguageCode);
            Check(ref failures, localizer.RequestedLanguageCode == LocalizationManager.SystemLanguageCode);
        }

        private static void TestClaudeTrayMenu(ref int failures)
        {
            var settings = new UtilitySettings();
            var localizer = new LocalizationManager("en");
            using (var view = new TrayMenuView(localizer, settings, false))
            {
                int changeCount = 0;
                bool claudeEnabled = false;
                view.ClaudeEnabledChanged += delegate(bool enabled)
                {
                    changeCount++;
                    claudeEnabled = enabled;
                };
                var item = (ToolStripMenuItem)view.Menu.Items["claudeEnabledItem"];
                Check(ref failures, !item.Checked);
                Check(ref failures, item.Text == "Claude");
                item.PerformClick();
                Check(ref failures, item.Checked && claudeEnabled && changeCount == 1);
                item.PerformClick();
                Check(ref failures, !item.Checked && !claudeEnabled && changeCount == 2);

                foreach (LanguageDefinition language in localizer.Languages)
                {
                    localizer.SetLanguage(language.Code);
                    view.ApplyLocalization(settings);
                    Check(ref failures, item.Text == "Claude");
                }
                Check(ref failures, changeCount == 2);
            }

            settings.ClaudeEnabled = true;
            using (var view = new TrayMenuView(localizer, settings, false))
            {
                var item = (ToolStripMenuItem)view.Menu.Items["claudeEnabledItem"];
                Check(ref failures, item.Checked);
            }
        }

        private static void TestChromeSupport(ref int failures)
        {
            Check(ref failures, NativeInput.ClassifyProcessName("ChRoMe") == ChatApplication.Chrome);
            Check(ref failures, !NativeInput.IsApplicationEnabled(ChatApplication.Chrome, true));
            Check(ref failures, NativeInput.IsApplicationEnabled(ChatApplication.Chrome, false, true));
            var settings = new UtilitySettings();
            Check(ref failures, !settings.ChromeEnabled);
            Check(ref failures, settings.Serialize().Contains("ChromeEnabled=False"));
            UtilitySettings.Apply(settings, "ChromeEnabled", "true");
            Check(ref failures, settings.ChromeEnabled);
            Check(ref failures, settings.Serialize().Contains("ChromeEnabled=True"));
            UtilitySettings.Apply(settings, "ChromeEnabled", "invalid");
            Check(ref failures, settings.ChromeEnabled);
            var window = new System.Windows.Rect(0, 0, 1400, 900);
            var input = new System.Windows.Rect(550, 750, 600, 50);
            double score;
            Check(ref failures, ComposerLocator.TryScoreCandidate(input, window, "Сообщение", true, true, false, ChatApplication.Chrome, out score));
            Check(ref failures, ComposerLocator.TryScoreCandidate(input, window, "Message", true, true, false, ChatApplication.Chrome, out score));
            Check(ref failures, !ComposerLocator.TryScoreCandidate(input, window, "Search", true, true, false, ChatApplication.Chrome, out score));
            Check(ref failures, ComposerLocator.IsNearbyComposerLabel(input, new System.Windows.Rect(560, 760, 80, 20)));
            Check(ref failures, !ComposerLocator.IsNearbyComposerLabel(input, new System.Windows.Rect(50, 100, 80, 20)));
            var localizer = new LocalizationManager("ru");
            settings.ChromeEnabled = false;
            using (var view = new TrayMenuView(localizer, settings, false))
            {
                int changes = 0;
                bool enabled = false;
                view.ChromeEnabledChanged += delegate(bool value) { changes++; enabled = value; };
                var item = (ToolStripMenuItem)view.Menu.Items["chromeEnabledItem"];
                Check(ref failures, item.Text == "Chrome" && !item.Checked);
                Check(ref failures, item.ShortcutKeyDisplayString == "Alt+G");
                item.PerformClick();
                Check(ref failures, item.Checked && enabled && changes == 1);
                item.PerformClick();
                Check(ref failures, !item.Checked && !enabled && changes == 2);
            }
        }

        private static void TestChromeShortsSpace(ref int failures)
        {
            Check(ref failures, ChromeShortsContext.IsShortsAddress("https://www.youtube.com/shorts/a_Bc-def123?feature=share"));
            Check(ref failures, ChromeShortsContext.IsShortsAddress("https://youtube.com/shorts/a_Bc-def123/"));
            Check(ref failures, !ChromeShortsContext.IsShortsAddress("https://www.youtube.com/watch?v=a_Bc-def123"));
            Check(ref failures, !ChromeShortsContext.IsShortsAddress("https://www.youtube.com/shorts/"));
            Check(ref failures, !ChromeShortsContext.IsShortsAddress("https://www.youtube.com/shorts/a_Bc-def123/more"));
            Check(ref failures, !ChromeShortsContext.IsShortsAddress("https://www.youtube.com.example.org/shorts/a_Bc-def123"));
            Check(ref failures, !ChromeShortsContext.IsShortsAddress("http://www.youtube.com/shorts/a_Bc-def123"));
            Check(ref failures, !ChromeShortsContext.IsShortsAddress(null));
            Check(ref failures, ChromeShortsContext.IsPlaybackButtonName("Play (K)"));
            Check(ref failures, ChromeShortsContext.IsPlaybackButtonName("Пауза (K)"));
            Check(ref failures, !ChromeShortsContext.IsPlaybackButtonName("Mute (M)"));
            Check(ref failures, !ChromeShortsContext.IsPlaybackButtonName(null));

            var settings = new UtilitySettings();
            Check(ref failures, !settings.ChromeShortsSpace);
            UtilitySettings.Apply(settings, "ChromeShortsSpace", "true");
            Check(ref failures, settings.ChromeShortsSpace && !settings.ChromeEnabled);
            Check(ref failures, settings.Serialize().Contains("ChromeShortsSpace=True"));
            UtilitySettings.Apply(settings, "ChromeShortsSpace", "invalid");
            Check(ref failures, settings.ChromeShortsSpace);

            var localizer = new LocalizationManager("en");
            using (var view = new TrayMenuView(localizer, settings, false))
            {
                bool enabled = true;
                view.ChromeShortsSpaceChanged += value => enabled = value;
                var item = (ToolStripMenuItem)view.Menu.Items["chromeShortsSpaceItem"];
                Check(ref failures, item.Checked && item.Text == "Shorts in Chrome");
                item.PerformClick();
                Check(ref failures, !item.Checked && !enabled);
                item.PerformClick();
                Check(ref failures, item.Checked && enabled);
            }
        }

        private static void TestStartupRegistration(ref int failures)
        {
            const string path = @"C:\Tools\CodexKeyboardScroll.exe";
            string command = StartupRegistration.CommandForExecutable(path);
            Check(ref failures, command == "\"" + path + "\"");
            Check(ref failures, StartupRegistration.IsCommandForExecutable(command, path));
            Check(ref failures, !StartupRegistration.IsCommandForExecutable(
                "\"C:\\Other\\CodexKeyboardScroll.exe\"",
                path));
        }

        private static void TestIconResources(ref int failures)
        {
            using (var icons = new AppIconSet())
            {
                Check(ref failures, icons.Active != null);
                Check(ref failures, icons.Waiting != null);
                Check(ref failures, icons.Active.Width >= 16);
                Check(ref failures, icons.Waiting.Width >= 16);
                Check(ref failures, icons.Disabled != null);
                Check(ref failures, icons.Disabled.Width >= 16);
                using (Bitmap disabled = icons.Disabled.ToBitmap())
                {
                    bool hasRed = false;
                    for (int y = 0; y < disabled.Height; y++)
                    {
                        for (int x = 0; x < disabled.Width; x++)
                        {
                            Color pixel = disabled.GetPixel(x, y);
                            if (pixel.A > 128 && pixel.R > 180 && pixel.G < 100 && pixel.B < 100) hasRed = true;
                        }
                    }
                    Check(ref failures, hasRed);
                }
            }
        }

        private static void TestWheelMessagePacking(ref int failures)
        {
            Check(ref failures, LowBits(NativeInput.PackWheelWParam(120)) == 0x00780000);
            Check(ref failures, LowBits(NativeInput.PackWheelWParam(-120)) == 0xFF880000);
            Check(ref failures, LowBits(NativeInput.PackScreenPoint(new Point(17, 34))) == 0x00220011);
            Check(ref failures, LowBits(NativeInput.PackScreenPoint(new Point(-10, -20))) == 0xFFECFFF6);
        }

        private static uint LowBits(IntPtr value)
        {
            return unchecked((uint)value.ToInt64());
        }

        private static bool Contains(NativeInput.Rect rect, Point point)
        {
            return point.X >= rect.Left && point.X < rect.Right
                && point.Y >= rect.Top && point.Y < rect.Bottom;
        }

        private static void Check(ref int failures, bool condition)
        {
            if (!condition)
            {
                failures++;
            }
        }

        private sealed class StubHttpHandler : HttpMessageHandler
        {
            private readonly Func<HttpResponseMessage> responseFactory;

            internal StubHttpHandler(Func<HttpResponseMessage> responseFactory)
            {
                this.responseFactory = responseFactory;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(responseFactory());
            }
        }
    }
}
