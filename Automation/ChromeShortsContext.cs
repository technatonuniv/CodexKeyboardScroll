using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Automation;

namespace CodexKeyboardScroll
{
    internal sealed class ChromeShortsContext
    {
        private const int FocusQueryTimeoutMs = 120;
        private static readonly Regex ShortPath = new Regex(@"^/shorts/[A-Za-z0-9_-]{11}/?$");
        private Task<bool> pendingQuery;

        internal bool CanTogglePlayback(IntPtr window)
        {
            // A stalled provider must not block the low-level hook or queue more work.
            if (pendingQuery != null && !pendingQuery.IsCompleted) return false;
            pendingQuery = Task.Run(() => IsFocusedShort(window));
            try
            {
                return pendingQuery.Wait(FocusQueryTimeoutMs) && pendingQuery.Result;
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

        private static bool IsFocusedShort(IntPtr window)
        {
            if (window == IntPtr.Zero || window != NativeInput.GetForegroundWindow()) return false;

            var request = new CacheRequest();
            request.Add(AutomationElement.NativeWindowHandleProperty);
            request.Add(AutomationElement.ControlTypeProperty);
            request.Add(AutomationElement.IsEnabledProperty);
            request.Add(AutomationElement.IsPasswordProperty);

            using (request.Activate())
            {
                AutomationElement element = AutomationElement.FocusedElement;
                bool foundShort = false;
                for (int depth = 0; element != null && depth < 48; depth++)
                {
                    AutomationElement.AutomationElementInformation info = element.Cached;
                    if (new IntPtr(info.NativeWindowHandle) == window)
                    {
                        return foundShort && window == NativeInput.GetForegroundWindow();
                    }

                    if (!info.IsEnabled || info.IsPassword || info.ControlType == ControlType.Edit
                        || info.ControlType == ControlType.ComboBox || info.ControlType == ControlType.Menu
                        || info.ControlType == ControlType.MenuItem || info.ControlType == ControlType.Window)
                    {
                        return false;
                    }

                    if (info.ControlType == ControlType.Document)
                    {
                        // Chrome exposes the current URL as the document's value, including
                        // route changes in the same tab. No text from the page is read.
                        if (foundShort || !IsShortsAddress(
                            element.GetCurrentPropertyValue(ValuePattern.ValueProperty, true) as string))
                        {
                            return false;
                        }
                        foundShort = true;
                    }

                    element = TreeWalker.RawViewWalker.GetParent(element, request);
                }
            }
            return false;
        }
    }
}
