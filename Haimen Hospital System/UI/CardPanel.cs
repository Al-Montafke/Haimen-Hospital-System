using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A rounded surface with a soft painted shadow. With HoverLift the shadow deepens when the mouse is over
    /// the card or anything inside it. The shadow lives inside the control's bounds, so Padding already
    /// keeps child controls clear of it.
    /// </summary>
    public class CardPanel : Panel
    {
        private readonly Tween _lift = new(0f);
        private int _radius = 16;
        private Color _cardColor = Color.White;
        private Color _borderColor = Theme.Border;
        private bool _shadow = true;
        private bool _hoverLift;
        private bool _hot;

        [DefaultValue(16)]
        public int Radius { get => _radius; set { _radius = value; Invalidate(); } }

        [DefaultValue(typeof(Color), "White")]
        public Color CardColor { get => _cardColor; set { _cardColor = value; Invalidate(); } }

        [DefaultValue(typeof(Color), "236, 229, 220")]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        /// <summary>Paint the soft drop shadow. Turn off for small tiles inside a card.</summary>
        [DefaultValue(true)]
        public bool Shadow { get => _shadow; set { _shadow = value; Invalidate(); } }

        /// <summary>Deepen the shadow while the mouse is over the card.</summary>
        [DefaultValue(false)]
        public bool HoverLift
        {
            get => _hoverLift;
            set { _hoverLift = value; if (!value) _lift.Snap(0f); }
        }

        public CardPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Padding = new Padding(22, 16, 22, 24);
            _lift.Changed += (_, _) => Invalidate();
        }

        /// <summary>The rounded body, inside the shadow margin.</summary>
        protected Rectangle BodyBounds => _shadow
            ? new Rectangle(6, 4, Math.Max(1, Width - 13), Math.Max(1, Height - 15))
            : new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.BackgroundOf(Parent));

            var body = BodyBounds;
            float lift = _lift.Value;

            if (_shadow)
            {
                int layers = 5;
                for (int i = layers; i >= 1; i--)
                {
                    var s = body;
                    s.Inflate(i, i);
                    s.Offset(0, 2 + (int)Math.Round(lift * 2) + i / 2);
                    int alpha = (int)Math.Round((2.2f + lift * 1.6f) * (layers - i + 1) * 0.55f);
                    using var path = Shapes.RoundedRect(s, _radius + i);
                    using var brush = new SolidBrush(Color.FromArgb(Math.Clamp(alpha, 1, 40), 60, 35, 20));
                    g.FillPath(brush, path);
                }
            }

            using var bodyPath = Shapes.RoundedRect(body, _radius);
            using var fill = new SolidBrush(_cardColor);
            using var border = new Pen(Theme.Lerp(_borderColor, Theme.PrimarySoft, lift));
            g.FillPath(fill, bodyPath);
            g.DrawPath(border, bodyPath);
        }

        // ---- hover tracking across children ----
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control != null) Hook(e.Control);
        }

        private void Hook(Control c)
        {
            c.MouseEnter += ChildHover;
            c.MouseLeave += ChildHover;
            c.ControlAdded += (_, a) => { if (a.Control != null) Hook(a.Control); };
            foreach (Control inner in c.Controls) Hook(inner);
        }

        private void ChildHover(object? sender, EventArgs e) => UpdateHot();
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); UpdateHot(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); UpdateHot(); }

        private void UpdateHot()
        {
            if (!_hoverLift || Motion.IsDesign(this) || !IsHandleCreated) return;
            bool inside = ClientRectangle.Contains(PointToClient(Cursor.Position)) && Visible;
            if (inside == _hot) return;
            _hot = inside;
            _lift.To(inside ? 1f : 0f, 220);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _lift.Dispose();
            base.Dispose(disposing);
        }
    }
}
