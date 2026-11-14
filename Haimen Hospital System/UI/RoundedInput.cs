using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A borderless TextBox inside a rounded host. The border warms to the accent colour with a soft ring
    /// when the box has focus. Text, TextChanged, IsPassword and PlaceholderText pass straight through.
    /// </summary>
    public class RoundedInput : Control
    {
        private readonly TextBox _box = new()
        {
            BorderStyle = BorderStyle.None,
            TabStop = true,
        };
        private readonly Tween _focus = new(0f);
        private readonly Tween _error = new(0f);
        private readonly System.Windows.Forms.Timer _shakeTimer = new() { Interval = 15 };
        private readonly System.Diagnostics.Stopwatch _shakeClock = new();
        private bool _hasError;
        private string _errorText = "";
        private int _shakeX;
        private int _radius = 11;
        private string _iconGlyph = "";

        [DefaultValue(11)]
        public int Radius { get => _radius; set { _radius = value; Invalidate(); } }

        /// <summary>Optional Segoe Fluent Icons glyph drawn at the left.</summary>
        [DefaultValue("")]
        public string IconGlyph { get => _iconGlyph; set { _iconGlyph = value ?? ""; PositionBox(); Invalidate(); } }

        [DefaultValue(false)]
        public bool IsPassword { get => _box.UseSystemPasswordChar; set => _box.UseSystemPasswordChar = value; }

        [DefaultValue("")]
        public string PlaceholderText { get => _box.PlaceholderText; set => _box.PlaceholderText = value ?? ""; }

        [DefaultValue("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [System.Diagnostics.CodeAnalysis.AllowNull]
        public override string Text { get => _box.Text; set => _box.Text = value ?? ""; }

        /// <summary>The field shows its text but cannot be edited.</summary>
        [DefaultValue(false)]
        public bool ReadOnly { get => _box.ReadOnly; set => _box.ReadOnly = value; }

        [DefaultValue(0)]
        public int MaxLength { get => _box.MaxLength; set => _box.MaxLength = value; }

        /// <summary>
        /// Marks the field invalid: the border cross-fades to the danger colour with a soft ring, and fades back
        /// when cleared. It clears itself as soon as the user edits the text.
        /// </summary>
        [Category("Validation")]
        [Description("Shows the field as invalid (red border and ring). Clears automatically when the text is edited.")]
        [DefaultValue(false)]
        public bool HasError
        {
            get => _hasError;
            set
            {
                if (_hasError == value) return;
                _hasError = value;
                if (!value) { _errorText = ""; AccessibleDescription = null; }
                if (Motion.IsDesign(this) || !IsHandleCreated) _error.Snap(value ? 1f : 0f);
                else _error.To(value ? 1f : 0f, 200);
            }
        }

        /// <summary>What is wrong with the value. Also exposed as the control's accessible description.</summary>
        [Category("Validation")]
        [Description("Message describing why the value is invalid. Set by the validator together with HasError.")]
        [DefaultValue("")]
        public string ErrorText
        {
            get => _errorText;
            set { _errorText = value ?? ""; if (_hasError) AccessibleDescription = _errorText; }
        }

        /// <summary>A quick sideways shake of the field (3 swings, ~280 ms) to draw the eye to it.</summary>
        public void Shake()
        {
            if (Motion.IsDesign(this) || !IsHandleCreated || !SystemInformation.UIEffectsEnabled) return;
            _shakeClock.Restart();
            _shakeTimer.Start();
        }

        private void ShakeStep()
        {
            const float duration = 280f;
            float t = Math.Min(1f, _shakeClock.ElapsedMilliseconds / duration);
            _shakeX = t >= 1f ? 0 : (int)Math.Round(Math.Sin(t * Math.PI * 6) * 4 * (1f - t * 0.6f));
            if (t >= 1f) _shakeTimer.Stop();
            PositionBox();
            Invalidate();
        }

        /// <summary>The inner TextBox, for code that needs it (select text, set focus, ...).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextBox Box => _box;

        public RoundedInput()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.ContainerControl, true);
            Size = new Size(340, 52);
            Cursor = Cursors.IBeam;

            _box.Font = Theme.Body;
            _box.ForeColor = Theme.Text;
            _box.BackColor = Theme.Background;
            _box.TextChanged += (_, e) => { if (_hasError) HasError = false; OnTextChanged(e); };
            _box.Enter += (_, _) => { _focus.To(1f, 180); };
            _box.Leave += (_, _) => { _focus.To(0f, 220); };
            _box.KeyDown += (_, e) => OnKeyDown(e);
            _focus.Changed += (_, _) =>
            {
                _box.BackColor = Theme.Lerp(Theme.Background, Theme.Surface, _focus.Value);
                Invalidate();
            };
            _error.Changed += (_, _) => Invalidate();
            _shakeTimer.Tick += (_, _) => ShakeStep();
            Controls.Add(_box);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            _box.Font = Font;
            PositionBox();
        }

        protected override void OnForeColorChanged(EventArgs e) { base.OnForeColorChanged(e); _box.ForeColor = ForeColor; }
        protected override void OnLayout(LayoutEventArgs levent) { base.OnLayout(levent); PositionBox(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); _box.Enabled = Enabled; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _box.Focus(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); _box.Focus(); }

        private void PositionBox()
        {
            int left = 16 + (string.IsNullOrEmpty(_iconGlyph) ? 0 : 28);
            _box.Left = left + _shakeX;
            _box.Width = Math.Max(10, Width - left - 16);
            _box.Top = Math.Max(0, (Height - _box.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.BackgroundOf(Parent));

            float f = _focus.Value;
            float err = _error.Value;
            var field = new Rectangle(4 + _shakeX, 4, Width - 9, Height - 9);
            using var path = Shapes.RoundedRect(field, _radius);

            if (f > 0.01f)
            {
                // Soft focus ring
                for (int i = 4; i >= 1; i--)
                {
                    var r = field; r.Inflate(i, i);
                    using var ringPath = Shapes.RoundedRect(r, _radius + i);
                    using var ringPen = new Pen(Color.FromArgb((int)(f * 16), Theme.Primary), 1.6f);
                    g.DrawPath(ringPen, ringPath);
                }
            }

            if (err > 0.01f)
            {
                // Soft danger ring
                var r = field; r.Inflate(3, 3);
                using var ringPath = Shapes.RoundedRect(r, _radius + 3);
                using var ringPen = new Pen(Color.FromArgb((int)(err * 255), Theme.DangerSoft), 3f);
                g.DrawPath(ringPen, ringPath);
            }

            Color fill = Theme.Lerp(Theme.Background, Theme.Surface, f);
            Color line = Theme.Lerp(Theme.Lerp(Theme.Border, Theme.Primary, f), Theme.Danger, err);
            using var brush = new SolidBrush(fill);
            using var pen = new Pen(line, 1.5f);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);

            if (!string.IsNullOrEmpty(_iconGlyph))
            {
                using var iconFont = new Font(Theme.IconFamily, 11.5f);
                var iconColor = Theme.Lerp(Theme.Lerp(Theme.TextMuted, Theme.PrimaryDark, f), Theme.Danger, err);
                TextRenderer.DrawText(g, _iconGlyph, iconFont, new Rectangle(16 + _shakeX, 0, 26, Height), iconColor,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _focus.Dispose(); _error.Dispose(); _shakeTimer.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
