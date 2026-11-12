using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// Primary-to-PrimaryDark gradient with two large soft circles that drift slowly.
    /// The animation timer only runs while the panel is visible and not in the designer.
    /// </summary>
    public class GradientPanel : Panel
    {
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private bool _blobs = true;

        /// <summary>Draw the drifting circles.</summary>
        [DefaultValue(true)]
        public bool Blobs { get => _blobs; set { _blobs = value; UpdateTimer(); Invalidate(); } }

        public GradientPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            _timer.Tick += (_, _) => Invalidate();
        }

        private void UpdateTimer()
        {
            bool shouldRun = _blobs && IsHandleCreated && Visible && !Motion.IsDesign(this) && SystemInformation.UIEffectsEnabled;
            if (shouldRun && !_timer.Enabled) _timer.Start();
            else if (!shouldRun && _timer.Enabled) _timer.Stop();
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); UpdateTimer(); }
        protected override void OnHandleDestroyed(EventArgs e) { _timer.Stop(); base.OnHandleDestroyed(e); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); UpdateTimer(); }
        protected override void OnParentVisibleChanged(EventArgs e) { base.OnParentVisibleChanged(e); UpdateTimer(); }

        protected override void OnPaintBackground(PaintEventArgs e) { /* painted in OnPaint */ }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            if (Width <= 0 || Height <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new LinearGradientBrush(ClientRectangle, Theme.Primary, Theme.PrimaryDark, 60f))
                g.FillRectangle(brush, ClientRectangle);
            if (!_blobs) return;

            // Slow back-and-forth drift (about 9 and 12 second periods).
            double t = _clock.Elapsed.TotalSeconds;
            float a = (float)(0.5 - 0.5 * Math.Cos(t * Math.PI * 2 / 18.0));
            float b = (float)(0.5 - 0.5 * Math.Cos(t * Math.PI * 2 / 24.0));

            using var blob = new SolidBrush(Color.FromArgb(26, 255, 255, 255));
            float d1 = Width * 0.8f;
            g.FillEllipse(blob, Width - d1 * 0.65f + 26 * a, -d1 * 0.28f - 34 * a, d1, d1);
            float d2 = Width * 0.55f;
            g.FillEllipse(blob, -d2 * 0.32f + 26 * b, Height - d2 * 0.7f - 34 * b, d2, d2);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
