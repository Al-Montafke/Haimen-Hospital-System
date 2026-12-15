using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A small rounded status message near the bottom-right of its owner form. It fades in, waits, fades out
    /// and closes itself. It never takes focus. Replaces the old "Status Message" label.
    /// </summary>
    public sealed class Toast : Form
    {
        private static Toast? _current;

        private readonly Form _owner;
        private readonly string _message;
        private readonly bool _isError;
        private readonly Tween _fade = new(0f);
        private readonly System.Windows.Forms.Timer _hold = new();

        /// <summary>Shows a toast over the owner. A toast already showing is replaced.</summary>
        public static void Show(Form owner, string message, int holdMilliseconds = 3200, bool isError = false)
        {
            if (Motion.IsDesign(owner) || owner.IsDisposed || !owner.IsHandleCreated) return;
            _current?.CloseNow();
            _current = new Toast(owner, message, holdMilliseconds, isError);
            _current.Display();
        }

        private Toast(Form owner, string message, int holdMs, bool isError)
        {
            _owner = owner;
            _message = message;
            _isError = isError;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Theme.Text;
            DoubleBuffered = true;
            Opacity = 0;

            using var g = CreateGraphics();
            var text = TextRenderer.MeasureText(g, message, Theme.Small, new Size(420, 100), TextFormatFlags.NoPadding | TextFormatFlags.WordBreak);
            ClientSize = new Size(Math.Min(480, text.Width + 66), Math.Max(44, text.Height + 24));
            Region = new Region(RoundedPath());

            _fade.Changed += (_, _) => { if (!IsDisposed) Opacity = Math.Clamp(_fade.Value, 0f, 1f); };
            _hold.Interval = holdMs;
            _hold.Tick += (_, _) => { _hold.Stop(); FadeOutThenClose(); };
            owner.LocationChanged += OwnerMoved;
            owner.SizeChanged += OwnerMoved;
            owner.FormClosed += (_, _) => CloseNow();
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x08000000 | 0x00000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
                return cp;
            }
        }

        private GraphicsPath RoundedPath() => Shapes.RoundedRect(new Rectangle(0, 0, Width, Height), 12);

        private void Place()
        {
            var owner = _owner.Bounds;
            if (!_owner.Modal)
            {
                Location = new Point(owner.Right - Width - 32, owner.Bottom - Height - 36);
                return;
            }

            // A dialog is small and its buttons sit at the bottom, so the toast goes just under it (or above it near the screen edge)
            var screen = Screen.FromRectangle(owner).WorkingArea;
            int x = owner.Left + (owner.Width - Width) / 2;
            int y = owner.Bottom + 12 + Height <= screen.Bottom ? owner.Bottom + 12 : owner.Top - Height - 12;
            Location = new Point(x, y);
        }

        private void OwnerMoved(object? sender, EventArgs e) { if (!IsDisposed) Place(); }

        private void Display()
        {
            Place();
            base.Show(_owner);
            _fade.To(1f, 260);
            _hold.Start();
        }

        private void FadeOutThenClose()
        {
            _fade.Completed += (_, _) => CloseNow();
            _fade.To(0f, 320);
        }

        private void CloseNow()
        {
            if (IsDisposed) return;
            _hold.Stop();
            _owner.LocationChanged -= OwnerMoved;
            _owner.SizeChanged -= OwnerMoved;
            if (ReferenceEquals(_current, this)) _current = null;
            Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Text);

            Color discColor = _isError ? Theme.Danger : Theme.Primary;
            string glyph = _isError ? Theme.Glyph.Warning : Theme.Glyph.Check;
            Color glyphColor = _isError ? Color.FromArgb(255, 120, 110) : Color.FromArgb(255, 150, 112);

            // Icon disc
            using (var disc = new SolidBrush(Color.FromArgb(70, discColor)))
                g.FillEllipse(disc, 14, (Height - 22) / 2, 22, 22);
            using (var iconFont = new Font(Theme.IconFamily, 10f))
                TextRenderer.DrawText(g, glyph, iconFont, new Rectangle(14, (Height - 22) / 2, 22, 22), glyphColor,
                    TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(g, _message, Theme.Small, new Rectangle(46, 0, Width - 60, Height), Color.White,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _fade.Dispose(); _hold.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
