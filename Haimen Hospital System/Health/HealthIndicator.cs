using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A card that shows how one service is doing: icon, name, a status chip, the latency, a health bar scaled to
    /// the critical threshold (with ticks at the warning and critical marks) and a strip of the last few checks.
    /// It can run an IHealthCheck by itself (CheckNowAsync, or on a timer with AutoCheck), or a backend can hand it
    /// results directly with ApplyResult. All colour, bar and history changes are animated; the animation timers
    /// only run while the control is visible, and everything is released on Dispose.
    /// </summary>
    [DefaultEvent("StatusChanged")]
    public class HealthIndicator : Control
    {
        private static readonly Font TickFont = new(Theme.TextFamily, 8f);

        // ---- State behind the properties ----
        private string _serviceName = "Service";
        private string _description = "";
        private string _iconGlyph = Theme.Glyph.Health;
        private HealthStatus _status = HealthStatus.Unknown;
        private HealthStatus _resolved = HealthStatus.Unknown;
        private int _latencyMs;
        private int _intervalSeconds = 30;
        private int _warningMs = 300;
        private int _criticalMs = 1000;
        private bool _autoCheck;
        private int _historyLength = 24;
        private bool _showBar = true;
        private bool _showHistory = true;
        private Color _healthy = Theme.Accent;
        private Color _degraded = Theme.Amber;
        private Color _down = Theme.Danger;
        private Color _unknown = Theme.TextMuted;

        private readonly List<HealthCheckResult> _history = new();
        private HealthCheckResult? _last;
        private DateTime? _lastChecked;
        private bool _checking;
        private bool _running;
        private CancellationTokenSource? _cts;

        // ---- Animation ----
        private readonly Tween _colorFade = new(1f);
        private readonly Tween _bar = new(0f);
        private readonly Tween _lift = new(0f);
        private readonly Tween _grow = new(1f);
        private readonly Tween _shift = new(0f);
        private readonly System.Windows.Forms.Timer _ui = new() { Interval = 33 };
        private readonly System.Windows.Forms.Timer _interval = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private Color _fromColor = Theme.TextMuted;
        private float _barTarget;
        private string _lastFooter = "";
        private int _tickCount;

        // ---- Designer-visible: Health ----

        [Category("Health")]
        [Description("The name of the service, shown as the card title.")]
        [DefaultValue("Service")]
        [AllowNull]
        public string ServiceName { get => _serviceName; set { _serviceName = value ?? ""; Invalidate(); } }

        [Category("Health")]
        [Description("A short line under the name saying what the service does.")]
        [DefaultValue("")]
        [AllowNull]
        public string Description { get => _description; set { _description = value ?? ""; Invalidate(); } }

        [Category("Health")]
        [Description("Segoe Fluent Icons glyph shown in the icon tile.")]
        [DefaultValue(Theme.Glyph.Health)]
        [AllowNull]
        public string IconGlyph { get => _iconGlyph; set { _iconGlyph = value ?? ""; Invalidate(); } }

        [Category("Health")]
        [Description("The current status. A backend normally sets this through ApplyResult; the setter is for previewing in the designer.")]
        [DefaultValue(HealthStatus.Unknown)]
        public HealthStatus Status { get => _status; set => SetStatus(value); }

        [Category("Health")]
        [Description("Latency of the last check in milliseconds. Moves the health bar.")]
        [DefaultValue(0)]
        public int LatencyMs
        {
            get => _latencyMs;
            set
            {
                _latencyMs = Math.Max(0, value);
                _barTarget = BarRatio(_latencyMs);
                AnimTo(_bar, _barTarget, 500);
                Invalidate();
            }
        }

        [Category("Health")]
        [Description("Seconds between automatic checks while Start() or AutoCheck is active.")]
        [DefaultValue(30)]
        public int CheckIntervalSeconds
        {
            get => _intervalSeconds;
            set { _intervalSeconds = Math.Max(1, value); _interval.Interval = _intervalSeconds * 1000; Invalidate(); }
        }

        [Category("Health")]
        [Description("Latency at or above this many milliseconds counts as Degraded.")]
        [DefaultValue(300)]
        public int WarningThresholdMs { get => _warningMs; set { _warningMs = Math.Max(1, value); RescaleBar(); } }

        [Category("Health")]
        [Description("Latency at or above this many milliseconds counts as Down. Also the full width of the health bar.")]
        [DefaultValue(1000)]
        public int CriticalThresholdMs { get => _criticalMs; set { _criticalMs = Math.Max(1, value); RescaleBar(); } }

        [Category("Health")]
        [Description("Run the HealthCheck automatically every CheckIntervalSeconds while the control is visible.")]
        [DefaultValue(false)]
        public bool AutoCheck
        {
            get => _autoCheck;
            set
            {
                _autoCheck = value;
                if (Motion.IsDesign(this)) return;
                if (value) Start(); else Stop();
            }
        }

        [Category("Health")]
        [Description("How many past checks the history strip remembers and shows.")]
        [DefaultValue(24)]
        public int HistoryLength
        {
            get => _historyLength;
            set
            {
                _historyLength = Math.Clamp(value, 1, 120);
                TrimHistory();
                Invalidate();
            }
        }

        [Category("Health")]
        [Description("Show the latency health bar with its warning and critical ticks.")]
        [DefaultValue(true)]
        public bool ShowLatencyBar { get => _showBar; set { _showBar = value; Invalidate(); } }

        [Category("Health")]
        [Description("Show the strip of past check results.")]
        [DefaultValue(true)]
        public bool ShowHistory { get => _showHistory; set { _showHistory = value; Invalidate(); } }

        // ---- Designer-visible: Health Colours ----

        [Category("Health Colours")]
        [Description("Colour used while the service is operational.")]
        [DefaultValue(typeof(Color), "43, 119, 113")]
        public Color HealthyColor { get => _healthy; set { _healthy = value; Invalidate(); } }

        [Category("Health Colours")]
        [Description("Colour used while the service is degraded.")]
        [DefaultValue(typeof(Color), "183, 121, 31")]
        public Color DegradedColor { get => _degraded; set { _degraded = value; Invalidate(); } }

        [Category("Health Colours")]
        [Description("Colour used while the service is down.")]
        [DefaultValue(typeof(Color), "180, 35, 24")]
        public Color DownColor { get => _down; set { _down = value; Invalidate(); } }

        [Category("Health Colours")]
        [Description("Colour used before the first check and while checking.")]
        [DefaultValue(typeof(Color), "102, 106, 126")]
        public Color UnknownColor { get => _unknown; set { _unknown = value; Invalidate(); } }

        // ---- Runtime only ----

        /// <summary>The probe this card runs. Assign a SimulatedHealthCheck now, a real implementation later.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IHealthCheck? HealthCheck { get; set; }

        /// <summary>When the last result arrived, or null if nothing has been checked yet.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? LastChecked => _lastChecked;

        /// <summary>Share of remembered checks that were not Down (0 to 100). Zero before the first check.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double UptimePercent => _history.Count == 0 ? 0 : 100.0 * _history.Count(h => h.Status != HealthStatus.Down) / _history.Count;

        /// <summary>The remembered results, oldest first.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyList<HealthCheckResult> History => _history;

        /// <summary>The last status that was not Checking. Lets a summary ignore the brief Checking blips.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HealthStatus ResolvedStatus => _resolved;

        /// <summary>True while a check is in flight.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsChecking => _checking;

        // ---- Events ----

        /// <summary>Raised whenever Status changes (including to and from Checking).</summary>
        [Category("Health")]
        [Description("Raised when the status changes.")]
        public event EventHandler<HealthStatusChangedEventArgs>? StatusChanged;

        /// <summary>Raised after a result has been classified and added to the history.</summary>
        [Category("Health")]
        [Description("Raised after a check result has been applied.")]
        public event EventHandler<HealthCheckResult>? CheckCompleted;

        protected override Size DefaultSize => new(420, 232);

        public HealthIndicator()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            DoubleBuffered = true;
            TabStop = false;
            Font = Theme.Body;
            _fromColor = _unknown;
            _interval.Interval = _intervalSeconds * 1000;

            _colorFade.Changed += (_, _) => Invalidate();
            _bar.Changed += (_, _) => Invalidate();
            _lift.Changed += (_, _) => Invalidate();
            _grow.Changed += (_, _) => Invalidate();
            _shift.Changed += (_, _) => Invalidate();
            _ui.Tick += (_, _) => UiTick();
            _interval.Tick += async (_, _) => await CheckNowAsync();
        }

        // ---- Checking ----

        /// <summary>
        /// Runs HealthCheck once: shows Checking, awaits the probe and applies its result. Does nothing if a check
        /// is already running or there is no HealthCheck. A probe that throws counts as a failure.
        /// </summary>
        public async Task CheckNowAsync()
        {
            if (_checking || HealthCheck == null || IsDisposed) return;
            _checking = true;
            var cts = _cts = new CancellationTokenSource();
            var before = _status;
            SetStatus(HealthStatus.Checking);
            try
            {
                var result = await HealthCheck.CheckAsync(cts.Token);
                if (!IsDisposed && !cts.IsCancellationRequested) ApplyResult(result);
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && _status == HealthStatus.Checking) SetStatus(before == HealthStatus.Checking ? HealthStatus.Unknown : before);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) ApplyResult(HealthCheckResult.Failure(ex.Message));
            }
            finally
            {
                _checking = false;
                if (ReferenceEquals(_cts, cts)) _cts = null;
                cts.Dispose();
            }
        }

        /// <summary>Cancels a check that is in flight; the card goes back to its previous status.</summary>
        public void CancelCheck() => _cts?.Cancel();

        /// <summary>
        /// Takes a result (from CheckNowAsync, or straight from a backend), classifies it, adds it to the history,
        /// updates the bar, latency and status, and raises CheckCompleted.
        /// </summary>
        public void ApplyResult(HealthCheckResult r)
        {
            var status = Classify(r);
            var classified = new HealthCheckResult(status, r.LatencyMs, r.Message, r.CheckedAt);
            _last = classified;
            _lastChecked = r.CheckedAt;
            _latencyMs = r.LatencyMs;
            _barTarget = status == HealthStatus.Down && r.LatencyMs == 0 ? 1f : BarRatio(r.LatencyMs);
            AnimTo(_bar, _barTarget, 500);

            _history.Add(classified);
            TrimHistory();
            _grow.Snap(0f);
            AnimTo(_grow, 1f, 380);
            _shift.Snap(1f);
            AnimTo(_shift, 0f, 380);

            SetStatus(status);
            Invalidate();
            CheckCompleted?.Invoke(this, classified);
        }

        /// <summary>Decides the status for a result: a failure is Down, then the latency thresholds apply.</summary>
        protected virtual HealthStatus Classify(HealthCheckResult r)
        {
            if (r.Status == HealthStatus.Down) return HealthStatus.Down;
            if (r.LatencyMs >= _criticalMs) return HealthStatus.Down;
            if (r.LatencyMs >= _warningMs || r.Status == HealthStatus.Degraded) return HealthStatus.Degraded;
            return HealthStatus.Healthy;
        }

        /// <summary>Starts checking every CheckIntervalSeconds (only ticks while the control is visible).</summary>
        public void Start()
        {
            _running = true;
            SyncTimers();
        }

        /// <summary>Stops the interval timer. A check already in flight finishes normally.</summary>
        public void Stop()
        {
            _running = false;
            SyncTimers();
        }

        private void SetStatus(HealthStatus s)
        {
            if (_status == s) return;
            var old = _status;
            _fromColor = CurrentColor;
            _status = s;
            if (s != HealthStatus.Checking) _resolved = s;
            _colorFade.Snap(0f);
            AnimTo(_colorFade, 1f, 300);
            Invalidate();
            StatusChanged?.Invoke(this, new HealthStatusChangedEventArgs(old, s));
        }

        private void TrimHistory()
        {
            while (_history.Count > _historyLength) _history.RemoveAt(0);
        }

        private float BarRatio(int ms) => Math.Clamp(ms / (float)_criticalMs, 0f, 1f);

        private void RescaleBar()
        {
            _barTarget = _last != null && _last.Status == HealthStatus.Down && _last.LatencyMs == 0 ? 1f : BarRatio(_latencyMs);
            AnimTo(_bar, _barTarget, 500);
            Invalidate();
        }

        private void AnimTo(Tween t, float value, int ms)
        {
            if (Motion.IsDesign(this) || !IsHandleCreated || !Visible) t.Snap(value);
            else t.To(value, ms);
        }

        // ---- Colours and text ----

        private Color ColorFor(HealthStatus s) => s switch
        {
            HealthStatus.Healthy => _healthy,
            HealthStatus.Degraded => _degraded,
            HealthStatus.Down => _down,
            _ => _unknown,
        };

        private Color CurrentColor => Theme.Lerp(_fromColor, ColorFor(_status), _colorFade.Value);

        private static string StatusLabel(HealthStatus s) => s switch
        {
            HealthStatus.Healthy => "Operational",
            HealthStatus.Degraded => "Degraded",
            HealthStatus.Down => "Down",
            HealthStatus.Checking => "Checking…",
            _ => "Unknown",
        };

        private static string Ago(TimeSpan t)
        {
            int s = (int)Math.Max(0, t.TotalSeconds);
            if (s < 2) return "just now";
            if (s < 60) return s + " s ago";
            if (s < 3600) return (s / 60) + " min ago";
            return (s / 3600) + " h ago";
        }

        private string FooterText()
        {
            var parts = new List<string>
            {
                _lastChecked == null ? "Not checked yet" : "Checked " + Ago(DateTime.Now - _lastChecked.Value),
            };
            if (_running || _autoCheck)
                parts.Add("every " + (_intervalSeconds % 60 == 0 && _intervalSeconds >= 60 ? (_intervalSeconds / 60) + " min" : _intervalSeconds + " s"));
            if (_history.Count > 0) parts.Add(UptimePercent.ToString("0.#") + "% uptime");
            return string.Join(" · ", parts);
        }

        private string LatencyText()
        {
            if (_status == HealthStatus.Down && _latencyMs == 0 && _last != null) return "No response";
            if (_last == null && _latencyMs == 0 && !Motion.IsDesign(this)) return "—";
            return _latencyMs + " ms";
        }

        // ---- Painting ----

        /// <summary>The history shown: the real one, or a made-up pattern in the designer so the strip is visible.</summary>
        private IReadOnlyList<HealthStatus> StripStatuses()
        {
            if (_history.Count > 0 || !Motion.IsDesign(this))
                return _history.Select(h => h.Status).ToList();
            var sample = new[] { HealthStatus.Healthy, HealthStatus.Healthy, HealthStatus.Healthy, HealthStatus.Degraded, HealthStatus.Healthy,
                HealthStatus.Healthy, HealthStatus.Down, HealthStatus.Healthy, HealthStatus.Healthy, HealthStatus.Healthy };
            return sample.Take(Math.Min(sample.Length, _historyLength)).ToList();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.BackgroundOf(Parent));

            var body = CardPaint.Body(Size);
            CardPaint.Draw(g, body, 16, _lift.Value, Theme.Surface, Theme.Border);

            Color c = CurrentColor;
            int x0 = body.X + 20, cw = Math.Max(40, body.Width - 40);
            int y = body.Y + 18;

            // Icon tile
            var tile = new Rectangle(x0, y, 44, 44);
            using (var tp = Shapes.RoundedRect(tile, 13))
            using (var tb = new SolidBrush(Theme.Lerp(Color.White, c, 0.12f)))
                g.FillPath(tb, tp);
            using (var iconFont = new Font(Theme.IconFamily, 17f, FontStyle.Regular, GraphicsUnit.Pixel))
                TextRenderer.DrawText(g, _iconGlyph, iconFont, tile, c,
                    TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Status chip (right)
            string label = StatusLabel(_status);
            int labelW = TextRenderer.MeasureText(label, Theme.SmallBold, Size.Empty, TextFormatFlags.NoPadding).Width;
            var chip = new Rectangle(body.Right - 20 - (labelW + 42), y + 9, labelW + 42, 26);
            PaintChip(g, chip, label, c);

            // Name and description
            int textX = x0 + 56, textW = Math.Max(20, chip.X - textX - 10);
            TextRenderer.DrawText(g, _serviceName, Theme.Subheading, new Rectangle(textX, y + 2, textW, 22), Theme.Text,
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, _description, Theme.Small, new Rectangle(textX, y + 26, textW, 18), Theme.TextMuted,
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            y = tile.Bottom + 14;

            // Latency
            TextRenderer.DrawText(g, LatencyText(), Theme.Title, new Rectangle(x0, y, cw / 2, 30), Theme.Text,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            if (_showBar)
                TextRenderer.DrawText(g, "warn " + _warningMs + " ms · limit " + _criticalMs + " ms", Theme.Small,
                    new Rectangle(x0 + cw / 2, y, cw - cw / 2, 30), Theme.TextMuted,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.SingleLine);
            y += 36;

            if (_showBar)
            {
                PaintBar(g, x0, y, cw, c);
                y += 8 + 3 + 16 + 8;
            }

            if (_showHistory)
            {
                PaintHistory(g, x0, y, cw, 22);
                y += 22 + 10;
            }

            TextRenderer.DrawText(g, FooterText(), Theme.Small, new Rectangle(x0, y, cw, 18), Theme.TextMuted,
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }

        private void PaintChip(Graphics g, Rectangle chip, string label, Color c)
        {
            using (var path = Shapes.RoundedRect(chip, chip.Height / 2))
            {
                using (var fill = new SolidBrush(Theme.Lerp(Color.White, c, 0.12f))) g.FillPath(fill, path);

                float cx = chip.X + 16, cy = chip.Y + chip.Height / 2f;
                long ms = _clock.ElapsedMilliseconds;

                // Soft pulse ring: slow and in the healthy colour while Healthy, quicker while Down
                if ((_status == HealthStatus.Healthy || _status == HealthStatus.Down) && !Motion.IsDesign(this) && SystemInformation.UIEffectsEnabled)
                {
                    int period = _status == HealthStatus.Healthy ? 2400 : 1100;
                    float phase = ms % period / (float)period;
                    float eased = Motion.EaseOutCubic(phase);
                    float radius = 4f + eased * 14f;
                    int alpha = (int)Math.Round(120 * (1f - phase));
                    var state = g.Save();
                    g.SetClip(path, CombineMode.Intersect);
                    using var ring = new Pen(Color.FromArgb(alpha, c), 1.6f);
                    g.DrawEllipse(ring, cx - radius, cy - radius, radius * 2, radius * 2);
                    g.Restore(state);
                }

                if (_status == HealthStatus.Checking)
                {
                    // Spinning arc, 700 ms per revolution, linear
                    float angle = ms % 700 / 700f * 360f;
                    using var track = new Pen(Color.FromArgb(60, c), 2f);
                    using var arc = new Pen(c, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    g.DrawEllipse(track, cx - 5, cy - 5, 10, 10);
                    g.DrawArc(arc, cx - 5, cy - 5, 10, 10, angle, 100);
                }
                else
                {
                    using var dot = new SolidBrush(c);
                    g.FillEllipse(dot, cx - 4, cy - 4, 8, 8);
                }
            }
            TextRenderer.DrawText(g, label, Theme.SmallBold, new Rectangle(chip.X + 28, chip.Y, chip.Width - 28, chip.Height), c,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);
        }

        private void PaintBar(Graphics g, int x, int y, int w, Color c)
        {
            var track = new Rectangle(x, y, w, 8);
            using (var tp = Shapes.RoundedRect(track, 4))
            using (var tb = new SolidBrush(Theme.Border))
                g.FillPath(tb, tp);

            float ratio = Motion.IsDesign(this) && _bar.Value == 0 ? BarRatio(_latencyMs) : _bar.Value;
            int fillW = (int)Math.Round(w * Math.Clamp(ratio, 0f, 1f));
            if (fillW > 0)
            {
                var fill = new Rectangle(x, y, Math.Max(8, fillW), 8);
                using var fp = Shapes.RoundedRect(fill, 4);
                using var fb = new SolidBrush(c);
                g.FillPath(fb, fp);
            }

            // Ticks at the warning and critical marks
            int warnX = x + (int)Math.Round(w * Math.Clamp(_warningMs / (float)_criticalMs, 0f, 1f));
            int critX = x + w - 1;
            using (var tick = new Pen(Color.FromArgb(150, Theme.TextMuted), 1.5f))
            {
                g.DrawLine(tick, warnX, y - 3, warnX, y + 11);
                g.DrawLine(tick, critX, y - 3, critX, y + 11);
            }

            string warnText = _warningMs.ToString(), critText = _criticalMs + " ms";
            int critW = TextRenderer.MeasureText(critText, TickFont, Size.Empty, TextFormatFlags.NoPadding).Width;
            int warnW = TextRenderer.MeasureText(warnText, TickFont, Size.Empty, TextFormatFlags.NoPadding).Width;
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, critText, TickFont, new Rectangle(x + w - critW, y + 14, critW + 2, 14), Theme.TextMuted, flags);
            if (warnX + warnW / 2 < x + w - critW - 8 && warnX - warnW / 2 > x)
                TextRenderer.DrawText(g, warnText, TickFont, new Rectangle(warnX - warnW / 2, y + 14, warnW + 2, 14), Theme.TextMuted, flags);
        }

        private void PaintHistory(Graphics g, int x, int y, int w, int h)
        {
            int n = _historyLength;
            const float gap = 3f;
            float bw = (w - gap * (n - 1)) / n;
            float slot = bw + gap;
            int radius = (int)Math.Max(1, Math.Min(3, bw / 2));
            var strip = StripStatuses();
            int count = strip.Count;

            // Empty slots first
            using (var empty = new SolidBrush(Theme.Border))
                for (int j = 0; j < n - count; j++)
                    FillBar(g, empty, x + j * slot, y, bw, h, radius);

            float shift = _shift.Value * slot;
            for (int k = 0; k < count; k++)
            {
                int slotIndex = n - count + k;
                bool newest = k == count - 1;
                float bx = x + slotIndex * slot + (newest ? 0 : shift);
                if (bx + bw < x) continue;
                float bh = newest ? h * _grow.Value : h;
                if (bh < 1) continue;
                using var b = new SolidBrush(ColorFor(strip[k]));
                FillBar(g, b, bx, y + (h - bh), bw, bh, radius);
            }
        }

        private static void FillBar(Graphics g, Brush brush, float x, float y, float w, float h, int radius)
        {
            var r = new Rectangle((int)Math.Round(x), (int)Math.Round(y), Math.Max(1, (int)Math.Round(w)), Math.Max(1, (int)Math.Round(h)));
            using var path = Shapes.RoundedRect(r, Math.Min(radius, Math.Max(1, r.Height / 2)));
            g.FillPath(brush, path);
        }

        // ---- Hover lift ----

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); if (!Motion.IsDesign(this)) _lift.To(1f, 220); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _lift.To(0f, 220); }

        // ---- Timers ----

        private void UiTick()
        {
            if (IsDisposed) return;
            bool animated = _status is HealthStatus.Checking or HealthStatus.Healthy or HealthStatus.Down;
            if (animated && SystemInformation.UIEffectsEnabled) { Invalidate(); return; }
            if (++_tickCount % 15 != 0) return;
            string footer = FooterText();
            if (footer != _lastFooter) { _lastFooter = footer; Invalidate(); }
        }

        private void SyncTimers()
        {
            bool live = IsHandleCreated && Visible && !IsDisposed && !Motion.IsDesign(this);
            _ui.Enabled = live;
            _interval.Enabled = live && _running;
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); SyncTimers(); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); SyncTimers(); }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _running = false;
                _ui.Stop(); _interval.Stop();
                try { _cts?.Cancel(); } catch (ObjectDisposedException) { }
                _ui.Dispose(); _interval.Dispose();
                _colorFade.Dispose(); _bar.Dispose(); _lift.Dispose(); _grow.Dispose(); _shift.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
