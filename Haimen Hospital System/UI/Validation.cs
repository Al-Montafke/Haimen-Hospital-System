using System.Text.RegularExpressions;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// Front-end form validation on top of the toolbox ErrorProvider. Register the rules once in the form's
    /// constructor, call Validate() from the action button, and the validator shows or clears the error icon,
    /// turns a RoundedInput's border red, focuses the first invalid input and gives it a quick shake.
    /// Nothing here talks to a server: it only checks what the user typed.
    /// A rule is a predicate plus a message, so a backend check can be added later with Custom(...).
    /// </summary>
    public sealed class FormValidator : IDisposable
    {
        private sealed record RuleEntry(Control Target, Func<bool> IsValid, string Message);

        private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex NationalIdPattern = new(@"^\d{4}-\d{4}-\d{4}$", RegexOptions.Compiled);

        private readonly ErrorProvider _provider;
        private readonly List<RuleEntry> _rules = new();
        private readonly List<Control> _order = new();
        private readonly Dictionary<CardPanel, HostTint> _hosts = new();
        private readonly System.Windows.Forms.Timer _shakeTimer = new() { Interval = 15 };
        private readonly System.Diagnostics.Stopwatch _shakeClock = new();
        private Action<float>? _shakeStep;

        public FormValidator(ErrorProvider provider)
        {
            _provider = provider;
            _shakeTimer.Tick += (_, _) => ShakeTick();
            if (provider.ContainerControl is Control owner) owner.Disposed += (_, _) => Dispose();
        }

        // ---- Rules ----

        /// <summary>The control must not be empty (or whitespace).</summary>
        public FormValidator Require(Control c, string message = "This field is required")
            => Rule(c, () => c.Text.Trim().Length > 0, message);

        /// <summary>A plausible email address (name@host.tld).</summary>
        public FormValidator Email(Control c, string message = "Enter a valid email address, like you@example.com")
            => Rule(c, () => EmailPattern.IsMatch(c.Text.Trim()), message);

        /// <summary>National ID in the form ####-####-#### (for example 1985-0819-4417).</summary>
        public FormValidator NationalId(Control c, string message = "Use the format ####-####-####, e.g. 1985-0819-4417")
            => Rule(c, () => NationalIdPattern.IsMatch(c.Text.Trim()), message);

        /// <summary>At least this many characters once trimmed.</summary>
        public FormValidator MinLength(Control c, int length, string? message = null)
            => Rule(c, () => c.Text.Trim().Length >= length, message ?? ("Enter at least " + length + " characters"));

        /// <summary>At least 8 characters with a letter and a digit.</summary>
        public FormValidator Password(Control c, string message = "Use 8+ characters with a letter and a number")
            => Rule(c, () => c.Text.Length >= 8 && c.Text.Any(char.IsLetter) && c.Text.Any(char.IsDigit), message);

        /// <summary>The second control must repeat the first (confirm-password). The message shows on the second.</summary>
        public FormValidator Matches(Control a, Control b, string message = "The two values do not match")
        {
            a.TextChanged += (_, _) => { if (_provider.GetError(b).Length > 0) ClearOne(b); };
            return Rule(b, () => a.Text == b.Text, message);
        }

        /// <summary>The picked date must be today or later.</summary>
        public FormValidator NotPast(DateTimePicker c, string message = "Choose today or a future date")
            => Rule(c, () => c.Value.Date >= DateTime.Today, message);

        /// <summary>The combo box must have an item selected from its list.</summary>
        public FormValidator ComboSelected(ComboBox c, string message = "Choose an option from the list")
            => Rule(c, () => c.SelectedIndex >= 0, message);

        /// <summary>Any custom check, e.g. one a backend answers later.</summary>
        public FormValidator Custom(Control c, Func<bool> isValid, string message) => Rule(c, isValid, message);

        private FormValidator Rule(Control c, Func<bool> isValid, string message)
        {
            if (!_order.Contains(c))
            {
                _order.Add(c);
                c.TextChanged += (_, _) => ClearOne(c);
                if (c is ComboBox combo) combo.SelectedIndexChanged += (_, _) => ClearOne(c);
                if (c is DateTimePicker dtp) dtp.ValueChanged += (_, _) => ClearOne(c);
            }
            _rules.Add(new RuleEntry(c, isValid, message));
            return this;
        }

        // ---- Running ----

        /// <summary>Runs every rule. Returns true when all pass. Otherwise marks each invalid input,
        /// focuses the first and shakes it.</summary>
        public bool Validate()
        {
            Control? first = null;
            foreach (var c in _order)
            {
                var failed = _rules.FirstOrDefault(r => r.Target == c && !r.IsValid());
                if (failed == null) { ClearOne(c); continue; }
                Mark(c, failed.Message);
                first ??= c;
            }
            if (first == null) return true;
            FocusInput(first);
            Shake(first);
            return false;
        }

        /// <summary>Removes every error mark.</summary>
        public void Clear()
        {
            foreach (var c in _order) ClearOne(c);
        }

        private void Mark(Control c, string message)
        {
            _provider.SetError(c, message);
            if (c is RoundedInput ri) { ri.ErrorText = message; ri.HasError = true; }
            else TintHost(c, true);
        }

        private void ClearOne(Control c)
        {
            if (_provider.GetError(c).Length > 0) _provider.SetError(c, "");
            if (c is RoundedInput ri) { if (ri.HasError) ri.HasError = false; }
            else TintHost(c, false);
        }

        private static void FocusInput(Control c)
        {
            if (c is RoundedInput ri) ri.Box.Focus(); else c.Focus();
        }

        // ---- Plain controls sitting inside a rounded host card get a red border instead ----

        private sealed class HostTint
        {
            public Color Original;
            public Tween Fade = new(0f);
        }

        private void TintHost(Control c, bool on)
        {
            if (c.Parent is not CardPanel host || host.Shadow) return;
            if (!_hosts.TryGetValue(host, out var tint))
            {
                if (!on) return;
                tint = new HostTint { Original = host.BorderColor };
                var t = tint;
                t.Fade.Changed += (_, _) => { if (!host.IsDisposed) host.BorderColor = Theme.Lerp(t.Original, Theme.Danger, t.Fade.Value); };
                _hosts[host] = tint;
            }
            if (Motion.IsDesign(host) || !host.IsHandleCreated) tint.Fade.Snap(on ? 1f : 0f);
            else tint.Fade.To(on ? 1f : 0f, 200);
        }

        // ---- Shake: 3 quick swings in ~280 ms ----

        private void Shake(Control c)
        {
            if (!c.IsHandleCreated || !SystemInformation.UIEffectsEnabled || Motion.IsDesign(c)) return;
            FinishShake();
            if (c is RoundedInput ri) { ri.Shake(); return; }

            // Anything else sways inside its host card (padding trades left for right), or nudges itself.
            const int amp = 5;
            if (c.Parent is CardPanel host && host.Padding.Left >= amp && host.Padding.Right >= amp)
            {
                var pad = host.Padding;
                _shakeStep = k =>
                {
                    int dx = SwingOffset(k, amp);
                    host.Padding = new Padding(pad.Left + dx, pad.Top, pad.Right - dx, pad.Bottom);
                };
            }
            else
            {
                int left = c.Left;
                _shakeStep = k => c.Left = left + SwingOffset(k, amp);
            }
            _shakeClock.Restart();
            _shakeTimer.Start();
        }

        private static int SwingOffset(float k, int amp) => k >= 1f ? 0 : (int)Math.Round(Math.Sin(k * Math.PI * 6) * amp * (1f - k * 0.6f));

        private void ShakeTick()
        {
            float k = Math.Min(1f, _shakeClock.ElapsedMilliseconds / 280f);
            _shakeStep?.Invoke(k);
            if (k >= 1f) { _shakeTimer.Stop(); _shakeStep = null; }
        }

        private void FinishShake()
        {
            if (_shakeStep == null) return;
            _shakeStep(1f);
            _shakeStep = null;
            _shakeTimer.Stop();
        }

        public void Dispose()
        {
            _shakeTimer.Dispose();
            foreach (var t in _hosts.Values) t.Fade.Dispose();
            _hosts.Clear();
        }
    }
}
