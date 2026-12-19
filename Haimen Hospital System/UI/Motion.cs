using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A small eased animation: call To(target, ms) and read Value on every Changed event.
    /// It only runs a timer while an animation is in flight, and must be disposed with its owner.
    /// </summary>
    public sealed class Tween : IDisposable
    {
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private readonly Stopwatch _clock = new();
        private float _from, _to;
        private int _duration, _delay;

        public Func<float, float> Easing { get; set; } = Motion.EaseOutCubic;
        public float Value { get; private set; }
        public bool Running => _timer.Enabled;
        public event EventHandler? Changed;
        public event EventHandler? Completed;

        public Tween(float initial = 0f)
        {
            Value = initial;
            _timer.Tick += (_, _) => Step();
        }

        public void To(float target, int milliseconds, int delayMs = 0)
        {
            if (milliseconds <= 0 || !SystemInformation.UIEffectsEnabled)
            {
                _timer.Stop();
                Value = target;
                Changed?.Invoke(this, EventArgs.Empty);
                Completed?.Invoke(this, EventArgs.Empty);
                return;
            }
            _from = Value; _to = target; _duration = milliseconds; _delay = delayMs;
            _clock.Restart();
            _timer.Start();
        }

        public void Snap(float value)
        {
            _timer.Stop();
            Value = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void Step()
        {
            float elapsed = _clock.ElapsedMilliseconds - _delay;
            if (elapsed < 0) return;
            float k = Math.Min(1f, elapsed / _duration);
            Value = _from + (_to - _from) * Easing(k);
            if (k >= 1f) { _timer.Stop(); Value = _to; }
            Changed?.Invoke(this, EventArgs.Empty);
            if (k >= 1f) Completed?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose() => _timer.Dispose();
    }

    /// <summary>Page and window motion helpers. Everything here is a no-op at design time.</summary>
    public static class Motion
    {
        public static float EaseOutCubic(float t) => 1f - (float)Math.Pow(1f - t, 3);
        public static float EaseInOutCubic(float t) => t < 0.5f ? 4f * t * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 3) / 2f;

        /// <summary>True when the Visual Studio designer (or a design-time host) is showing the control.</summary>
        public static bool IsDesign(Control? c)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
            for (; c != null; c = c.Parent)
                if (c.Site?.DesignMode == true) return true;
            return false;
        }

        /// <summary>Window fades from 0 to 1 opacity when it is first shown, then runs done.</summary>
        public static void FadeIn(Form form, int milliseconds = 200, Action? done = null)
        {
            if (IsDesign(form) || !SystemInformation.UIEffectsEnabled)
            {
                if (done != null) form.Shown += (_, _) => done();
                return;
            }
            form.Opacity = 0;
            form.Shown += (_, _) =>
            {
                var tween = new Tween(0f);
                tween.Changed += (_, _) => form.Opacity = Math.Clamp(tween.Value, 0f, 1f);
                tween.Completed += (_, _) => { form.Opacity = 1; done?.Invoke(); };
                form.FormClosed += (_, _) => tween.Dispose();
                tween.To(1f, milliseconds);
            };
        }

        /// <summary>When the form is shown, each control rises a few pixels into place, one after another.</summary>
        public static void Entrance(Form form, int rise = 14, int stepMs = 60, params Control[] controls)
        {
            if (IsDesign(form) || !SystemInformation.UIEffectsEnabled) return;
            form.Shown += (_, _) =>
            {
                int i = 0;
                foreach (var c in controls)
                {
                    int final = c.Top;
                    c.Top = final + rise;
                    var tween = new Tween(0f);
                    tween.Changed += (_, _) => { if (!c.IsDisposed) c.Top = final + (int)Math.Round(rise * (1f - tween.Value)); };
                    tween.Completed += (_, _) => { if (!c.IsDisposed) c.Top = final; tween.Dispose(); };
                    form.FormClosed += (_, _) => tween.Dispose();
                    tween.To(1f, 520, 80 + i++ * stepMs);
                }
            };
        }

        /// <summary>Counts a label up from 0 to the given number.</summary>
        public static void CountUp(Label label, int to, int milliseconds = 900, int delayMs = 0)
        {
            if (IsDesign(label) || !SystemInformation.UIEffectsEnabled) { label.Text = to.ToString(); return; }
            label.Text = "0";
            var tween = new Tween(0f);
            tween.Changed += (_, _) => { if (!label.IsDisposed) label.Text = ((int)Math.Round(tween.Value)).ToString(); };
            tween.Completed += (_, _) => { if (!label.IsDisposed) label.Text = to.ToString(); tween.Dispose(); };
            label.Disposed += (_, _) => tween.Dispose();
            tween.To(to, milliseconds, delayMs);
        }

        /// <summary>
        /// Swaps the page shown in host: the old page fades and drifts left while the
        /// new one slides in from the right. The old view is disposed afterwards.
        /// </summary>
        public static void SlideIn(Control host, Control view)
        {
            // Finish any transition still running so quick clicks never stack up.
            foreach (var running in host.Controls.OfType<SlideOverlay>().ToList()) running.Finish();

            Control? old = host.Controls.Cast<Control>().FirstOrDefault(c => c is not SlideOverlay);
            bool animate = !IsDesign(host) && host.IsHandleCreated && host.Visible && host.Width > 0 && host.Height > 0
                           && SystemInformation.UIEffectsEnabled;

            if (!animate)
            {
                Swap(host, old, view);
                old?.Dispose();
                return;
            }

            // The new page is built while the host's painting is off, so the old page stays on screen
            // until the slide is ready. Without this the half-built page shows, control by control.
            SlideOverlay? overlay = null;
            Painting.Pause(host);
            try
            {
                Bitmap? oldShot = old != null ? Snapshot(old) : null;
                Swap(host, old, view);
                overlay = new SlideOverlay(oldShot, Snapshot(view), Theme.BackgroundOf(host), old) { Dock = DockStyle.Fill };
                host.Controls.Add(overlay);
                overlay.BringToFront();
            }
            finally { Painting.Resume(host); }
            overlay.Start();
        }

        private static void Swap(Control host, Control? old, Control view)
        {
            host.SuspendLayout();
            if (old != null) host.Controls.Remove(old);
            view.Dock = DockStyle.Fill;
            host.Controls.Add(view);
            host.ResumeLayout(true);
        }

        internal static Bitmap Snapshot(Control c)
        {
            var bmp = new Bitmap(Math.Max(1, c.Width), Math.Max(1, c.Height));
            c.DrawToBitmap(bmp, new Rectangle(Point.Empty, bmp.Size));
            return bmp;
        }
    }

    /// <summary>Stops a control and everything in it from painting while it changes, then paints it once.</summary>
    internal static class Painting
    {
        private const int WM_SETREDRAW = 0x000B;
        private const uint RDW_INVALIDATE = 0x0001, RDW_ALLCHILDREN = 0x0080, RDW_UPDATENOW = 0x0100;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr rect, IntPtr region, uint flags);

        public static void Pause(Control c)
        {
            if (c.IsHandleCreated) SendMessage(c.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        }

        public static void Resume(Control c)
        {
            if (!c.IsHandleCreated) return;
            SendMessage(c.Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            RedrawWindow(c.Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ALLCHILDREN | RDW_UPDATENOW);
        }
    }

    /// <summary>Paints the cross-fade and slide between two page snapshots.</summary>
    internal sealed class SlideOverlay : Control
    {
        private readonly Bitmap? _old;
        private readonly Bitmap _new;
        private readonly Color _back;
        private readonly Control? _oldView;
        private readonly Tween _tween = new(0f);
        private bool _finished;

        public SlideOverlay(Bitmap? old, Bitmap @new, Color back, Control? oldView)
        {
            _old = old; _new = @new; _back = back; _oldView = oldView;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            _tween.Easing = Motion.EaseOutCubic;
            _tween.Changed += (_, _) => Invalidate();
            _tween.Completed += (_, _) => Finish();
        }

        public void Start() => _tween.To(1f, 340);

        public void Finish()
        {
            if (_finished) return;
            _finished = true;
            _tween.Dispose();
            if (Parent is Control host)
            {
                // Uncover the real page in one go: its last slide frame stays until every control has painted
                Painting.Pause(host);
                try { host.Controls.Remove(this); }
                finally { Painting.Resume(host); }
            }
            _oldView?.Dispose();
            _old?.Dispose();
            _new.Dispose();
            Dispose();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(_back);
            if (_finished) return;
            float t = _tween.Value;
            if (_old != null) Draw(g, _old, -(int)(18 * t), 1f - Math.Min(1f, t * 1.6f));
            Draw(g, _new, (int)(34 * (1f - t)), Math.Min(1f, t * 1.4f));
        }

        private static void Draw(Graphics g, Bitmap bmp, int dx, float alpha)
        {
            if (alpha <= 0.01f) return;
            using var attrs = new ImageAttributes();
            attrs.SetColorMatrix(new ColorMatrix { Matrix33 = alpha });
            g.DrawImage(bmp, new Rectangle(dx, 0, bmp.Width, bmp.Height), 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, attrs);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tween.Dispose();
            base.Dispose(disposing);
        }
    }
}
