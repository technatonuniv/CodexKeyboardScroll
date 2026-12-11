using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Automation;

namespace CodexKeyboardScroll
{
    internal sealed class ChromeShortsContext
    {
        private const int FocusQueryTimeoutMs = 175;
        private static readonly Regex ShortPath = new Regex(@"^/shorts/[A-Za-z0-9_-]{11}/?$");
        private static readonly Condition VisiblePlayer = new AndCondition(
            new PropertyCondition(AutomationElement.AutomationIdProperty, "player-container"),
            new PropertyCondition(AutomationElement.IsOffscreenProperty, false));
        private static readonly Condition InvokableButton = new AndCondition(
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button),
            new PropertyCondition(AutomationElement.IsOffscreenProperty, false),
            new PropertyCondition(AutomationElement.IsEnabledProperty, true),
            new PropertyCondition(AutomationElement.IsInvokePatternAvailableProperty, true));
        private Task<PlaybackControl> pendingQuery;

        internal bool TryTogglePlayback(IntPtr window)
        {
            // A stalled provider must not block the low-level hook or queue more work.
            if (pendingQuery != null && !pendingQuery.IsCompleted) return false;
            pendingQuery = Task.Run(() => FindPlaybackControl(window));
            try
            {
                if (!pendingQuery.Wait(FocusQueryTimeoutMs)) return false;
                PlaybackControl control = pendingQuery.Result;
                if (control == null || window != NativeInput.GetForegroundWindow()) return false;

                // Discovery never changes playback. Invoke only after accepting the key,
                // without waiting for the browser to act inside the keyboard hook.
                Task.Run(() => control.ToggleIfCurrent(window));
                return true;
            }
            catch (AggregateException)
            {
                return false;
            }
        }

        internal static bool IsShortsAddress(string address)
        {
            Uri uri;
            return Uri.TryCreate(address, UriKind.Absolute, out uri)
                && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort && uri.UserInfo.Length == 0
                && (uri.Host == "www.youtube.com" || uri.Host == "youtube.com")
                && ShortPath.IsMatch(uri.AbsolutePath);
        }

        internal static bool IsPlaybackButtonName(string name)
        {
            // YouTube appends its K shortcut to the play/pause button's localized name.
            return !string.IsNullOrEmpty(name) && name.EndsWith(" (K)", StringComparison.OrdinalIgnoreCase);
        }

        private static PlaybackControl FindPlaybackControl(IntPtr window)
        {
            if (window == IntPtr.Zero || window != NativeInput.GetForegroundWindow()) return null;

            var request = new CacheRequest();
            request.Add(AutomationElement.NativeWindowHandleProperty);
            request.Add(AutomationElement.ControlTypeProperty);
            request.Add(AutomationElement.IsEnabledProperty);
            request.Add(AutomationElement.IsPasswordProperty);

            using (request.Activate())
            {
                AutomationElement element = AutomationElement.FocusedElement;
                AutomationElement document = null;
                string address = null;
                for (int depth = 0; element != null && depth < 48; depth++)
                {
                    AutomationElement.AutomationElementInformation info = element.Cached;
                    if (new IntPtr(info.NativeWindowHandle) == window)
                    {
                        if (document == null || window != NativeInput.GetForegroundWindow()) return null;
                        InvokePattern button = FindPlayerButton(document);
                        return button == null ? null : new PlaybackControl(document, address, button);
                    }

                    if (!info.IsEnabled || info.IsPassword || info.ControlType == ControlType.Edit
                        || info.ControlType == ControlType.ComboBox || info.ControlType == ControlType.Menu
                        || info.ControlType == ControlType.MenuItem || info.ControlType == ControlType.Window)
                    {
                        return null;
                    }

                    if (info.ControlType == ControlType.Document)
                    {
                        // Chrome exposes the current URL as the document's value, including
                        // route changes in the same tab.
                        if (document != null) return null;
                        address = DocumentAddress(element);
                        if (!IsShortsAddress(address)) return null;
                        document = element;
                    }

                    element = TreeWalker.RawViewWalker.GetParent(element, request);
                }
            }
            return null;
        }

        private static InvokePattern FindPlayerButton(AutomationElement document)
        {
            var request = new CacheRequest();
            request.Add(AutomationElement.NameProperty);
            request.Add(InvokePattern.Pattern);
            using (request.Activate())
            {
                InvokePattern playback = null;
                foreach (AutomationElement player in document.FindAll(TreeScope.Descendants, VisiblePlayer))
                {
                    foreach (AutomationElement button in player.FindAll(TreeScope.Descendants, InvokableButton))
                    {
                        if (!IsPlaybackButtonName(button.Cached.Name)) continue;
                        object pattern;
                        if (!button.TryGetCachedPattern(InvokePattern.Pattern, out pattern)) continue;
                        if (playback != null) return null;
                        playback = (InvokePattern)pattern;
                    }
                }
                return playback;
            }
        }

        private static string DocumentAddress(AutomationElement element)
        {
            return element.GetCurrentPropertyValue(ValuePattern.ValueProperty, true) as string;
        }

        private sealed class PlaybackControl
        {
            private readonly AutomationElement document;
            private readonly string address;
            private readonly InvokePattern button;

            internal PlaybackControl(AutomationElement document, string address, InvokePattern button)
            {
                this.document = document;
                this.address = address;
                this.button = button;
            }

            internal void ToggleIfCurrent(IntPtr window)
            {
                try
                {
                    if (window == NativeInput.GetForegroundWindow()
                        && string.Equals(DocumentAddress(document), address, StringComparison.Ordinal)
                        && window == NativeInput.GetForegroundWindow())
                    {
                        button.Invoke();
                    }
                }
                catch (Exception error)
                {
                    if (!(error is ElementNotAvailableException || error is ElementNotEnabledException
                        || error is InvalidOperationException || error is COMException)) throw;
                }
            }
        }
    }
}
