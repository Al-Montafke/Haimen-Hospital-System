namespace Haimen_Hospital_System
{
    /// <summary>
    /// The admin "System Health" page: a header card with the overall status (the worst of every service), when
    /// the page last refreshed and a "Check all" button, above a 2 x 2 grid of HealthIndicator cards.
    /// Each card runs a RealHealthCheck (database, registry file, password hashing, attachment storage).
    /// </summary>
    public partial class SystemHealthView : UserControl
    {
        private const int HeaderTop = 73, GridTop = 193, CardHeight = 232, Gap = 8, ColumnGap = 16;

        private readonly StaggerRise _rise = new(6);          // 0 title block, 1 header card, 2..5 the four cards
        private readonly Tween _overallFlash = new(1f);
        private readonly System.Windows.Forms.Timer _clockTimer = new() { Interval = 1000 };
        private HealthIndicator[] _indicators = Array.Empty<HealthIndicator>();
        private HealthStatus _overall = HealthStatus.Unknown;
        private Color _flashFrom = Theme.TextMuted;
        private bool _refreshing;
        private bool _loaded;

        /// <summary>The worst status among the services (Down, then Degraded, then Healthy); Checking or Unknown before the first results.</summary>
        public HealthStatus OverallStatus => _overall;

        /// <summary>Raised when OverallStatus changes.</summary>
        public event EventHandler<HealthStatus>? OverallStatusChanged;

        public SystemHealthView()
        {
            InitializeComponent();
            Theme.Apply(this);
            btnCheckAll.IconGlyph = Theme.Glyph.Refresh;
            _indicators = new[] { hiDatabase, hiRegistry, hiHashing, hiStorage };

            Disposed += (_, _) => { _clockTimer.Dispose(); _rise.Dispose(); _overallFlash.Dispose(); };
            _rise.Changed += (_, _) => PositionAll();
            _overallFlash.Changed += (_, _) => lblOverall.ForeColor = Theme.Lerp(_flashFrom, Theme.Text, _overallFlash.Value);
            _clockTimer.Tick += (_, _) => UpdateRefreshed();
            btnCheckAll.Click += async (_, _) => await RefreshAllAsync();

            foreach (var indicator in _indicators)
            {
                indicator.StatusChanged += (_, _) => RecomputeOverall();
                indicator.CheckCompleted += (_, _) => UpdateRefreshed();
            }

            if (Motion.IsDesign(this))
            {
                _rise.Complete();
                return;
            }

            // Real probes: each card runs a small piece of the app's own work, on its own interval
            Watch(hiDatabase, RealHealthCheck.Database(), 20);
            Watch(hiRegistry, RealHealthCheck.Registry(), 45);
            Watch(hiHashing, RealHealthCheck.Hashing(), 30);
            // PBKDF2 with 600,000 rounds is slow on purpose (it slows down password guessing), so a hash plus a verify
            // normally takes a few hundred ms; the designer's 150 ms warning would show it as degraded all the time
            hiHashing.WarningThresholdMs = 1200;
            hiHashing.CriticalThresholdMs = 3000;
            Watch(hiStorage, RealHealthCheck.Storage(), 60);
        }

        private static void Watch(HealthIndicator indicator, IHealthCheck check, int intervalSeconds)
        {
            indicator.HealthCheck = check;
            indicator.CheckIntervalSeconds = intervalSeconds;
            indicator.AutoCheck = true;
        }

        /// <summary>Jumps the page entrance to its finished state (previews, screenshots, reduced motion).</summary>
        public void SkipEntrance() => _rise.Complete();

        /// <summary>Checks every service now, starting each a moment after the last. Does nothing if already refreshing.</summary>
        public async Task RefreshAllAsync()
        {
            if (_refreshing || IsDisposed) return;
            _refreshing = true;
            btnCheckAll.Enabled = false;
            btnCheckAll.Text = "Checking…";
            try
            {
                var tasks = _indicators.Select((indicator, i) => CheckAfter(indicator, i * 220)).ToArray();
                await Task.WhenAll(tasks);
            }
            finally
            {
                if (!IsDisposed)
                {
                    _refreshing = false;
                    btnCheckAll.Text = "Check all";
                    btnCheckAll.Enabled = true;
                    UpdateRefreshed();
                }
            }
        }

        private async Task CheckAfter(HealthIndicator indicator, int delayMs)
        {
            if (delayMs > 0) await Task.Delay(delayMs);
            if (!IsDisposed) await indicator.CheckNowAsync();
        }

        // ---- Overall status ----

        private void RecomputeOverall()
        {
            int down = _indicators.Count(i => i.ResolvedStatus == HealthStatus.Down);
            int degraded = _indicators.Count(i => i.ResolvedStatus == HealthStatus.Degraded);
            int healthy = _indicators.Count(i => i.ResolvedStatus == HealthStatus.Healthy);
            bool anyChecking = _indicators.Any(i => i.IsChecking);

            HealthStatus overall =
                down > 0 ? HealthStatus.Down :
                degraded > 0 ? HealthStatus.Degraded :
                healthy == _indicators.Length ? HealthStatus.Healthy :
                anyChecking ? HealthStatus.Checking : HealthStatus.Unknown;

            string sentence = overall switch
            {
                HealthStatus.Down => Plural(down, "service") + " down" + (degraded > 0 ? ", " + degraded + " degraded" : ""),
                HealthStatus.Degraded => Plural(degraded, "service") + " degraded",
                HealthStatus.Healthy => "All systems operational",
                HealthStatus.Checking => "Checking services…",
                _ => "Waiting for the first check",
            };
            if (lblOverall.Text != sentence)
            {
                _flashFrom = ToneColor(overall);
                lblOverall.Text = sentence;
                _overallFlash.Snap(0f);
                if (Motion.IsDesign(this) || !IsHandleCreated) _overallFlash.Snap(1f); else _overallFlash.To(1f, 500);
            }

            chipOverall.Text = overall switch
            {
                HealthStatus.Healthy => "Operational",
                HealthStatus.Degraded => "Degraded",
                HealthStatus.Down => "Down",
                HealthStatus.Checking => "Checking…",
                _ => "Unknown",
            };
            chipOverall.Tone = overall switch
            {
                HealthStatus.Healthy => ChipTone.Teal,
                HealthStatus.Degraded => ChipTone.Coral,
                HealthStatus.Down => ChipTone.Danger,
                _ => ChipTone.Muted,
            };

            if (overall == _overall) return;
            _overall = overall;
            OverallStatusChanged?.Invoke(this, overall);
        }

        private static string Plural(int n, string noun) => n + " " + noun + (n == 1 ? "" : "s");

        private static Color ToneColor(HealthStatus s) => s switch
        {
            HealthStatus.Healthy => Theme.Accent,
            HealthStatus.Degraded => Theme.Amber,
            HealthStatus.Down => Theme.Danger,
            _ => Theme.TextMuted,
        };

        private void UpdateRefreshed()
        {
            DateTime? latest = _indicators.Select(i => i.LastChecked).Where(d => d != null).Max();
            if (latest == null) { lblRefreshed.Text = "Not refreshed yet"; return; }
            int s = (int)Math.Max(0, (DateTime.Now - latest.Value).TotalSeconds);
            lblRefreshed.Text = "Last refreshed " + (s < 2 ? "just now" : s < 60 ? s + " s ago" : s < 3600 ? s / 60 + " min ago" : s / 3600 + " h ago");
        }

        // ---- Layout: two columns at run time, with the entrance offsets applied ----

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            PositionAll();
        }

        private void PositionAll()
        {
            if (Motion.IsDesign(this) || _indicators.Length == 0 || ClientSize.Width <= 0) return;
            int w = ClientSize.Width;
            int scroll = AutoScrollPosition.Y;
            int colW = (w - ColumnGap) / 2;

            int t = _rise.Offset(0);
            lblPageTitle.Top = scroll + t;
            lblPageSubTitle.Top = scroll + 36 + t;
            pnldivider.SetBounds(0, scroll + 64, w, 1);
            cardHeader.SetBounds(0, scroll + HeaderTop + _rise.Offset(1), w, 112);

            for (int i = 0; i < _indicators.Length; i++)
            {
                int row = i / 2, col = i % 2;
                _indicators[i].SetBounds(col * (colW + ColumnGap), scroll + GridTop + row * (CardHeight + Gap) + _rise.Offset(2 + i), colW, CardHeight);
            }
            AutoScrollMinSize = new Size(0, GridTop + 2 * CardHeight + Gap + 8);
        }

        // ---- Life cycle ----

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            Arrive();
        }

        // The page can become visible before its window handle exists (it is shown while sliding in);
        // then the first check starts here instead, once the handle is made
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (Visible) BeginInvoke(Arrive);
        }

        private async void Arrive()
        {
            if (Motion.IsDesign(this) || IsDisposed) return;
            _clockTimer.Enabled = Visible;
            if (!Visible || !IsHandleCreated) return;

            // Waits for the page slide to settle, then the content rises in
            _rise.Play(260);
            if (_loaded) return;
            _loaded = true;
            RecomputeOverall();
            try
            {
                await Task.Delay(700);
                await RefreshAllAsync();   // the first check, with staggered starts
            }
            catch (ObjectDisposedException) { }
        }
    }
}
