using HaimenHospital.Core.Models;

namespace Haimen_Hospital_System
{
    /// <summary>Who is signed in. Decides which sidebar items and which home page the Dashboard shows.</summary>
    public enum UserRole { Patient, Doctor, Receptionist, Admin }

    public partial class Dashboard : Form
    {
        private readonly User _user;
        private readonly UserRole _role;

        /// <summary>One page of the shell: which sidebar item shows it, its breadcrumb text and how to build it.</summary>
        private sealed record PageRef(NavItem Item, string Section, string Title, string TopTitle, Func<Control> Make);

        // The admin's reviews item is made here, not in the designer
        private readonly NavItem navDoctorReviews = new() { Text = "Doctor Reviews", Indent = 1 };
        private PageRef? _current;      // the page showing now (not counting an error page)
        private bool _showingError;     // an error page is on screen

        /// <summary>The dashboard that is open right now, so code far from the UI (an unhandled-exception handler) can reach it.</summary>
        public static Dashboard? Current { get; private set; }

        /// <summary>The role this dashboard was opened for.</summary>
        public UserRole Role => _role;

        /// <summary>True when the user pressed Logout (as opposed to closing the window).</summary>
        public bool LoggedOut { get; private set; }

        /// <summary>Opens the dashboard for a user, based on role.</summary>

        public Dashboard(User user)
        {
            _user = user;
            _role = Enum.Parse<UserRole>(user.Role.ToString());
            InitializeComponent();
            Theme.Apply(this);

            // Sidebar icons (kept out of the designer file on purpose)
            navHome.IconGlyph = Theme.Glyph.Home;
            navMedicalRecord.IconGlyph = Theme.Glyph.Document;
            navDoctorTimings.IconGlyph = Theme.Glyph.Clock;
            navBook.IconGlyph = Theme.Glyph.Calendar;
            navPatientsSearch.IconGlyph = Theme.Glyph.Search;
            navPatientsRegister.IconGlyph = Theme.Glyph.Add;
            navPatientsMedRecord.IconGlyph = Theme.Glyph.Document;
            navSendWarning.IconGlyph = Theme.Glyph.Warning;
            navRequestInfoUpdate.IconGlyph = Theme.Glyph.Edit;
            navSystemHealth.IconGlyph = Theme.Glyph.Health;
            navReportBug.IconGlyph = Theme.Glyph.Bug;
            btnlogout.IconGlyph = Theme.Glyph.SignOut;

            // Same size and left edge as the other sub-items; LayoutSidebar places it
            navDoctorReviews.Size = navSendWarning.Size;
            navDoctorReviews.Left = navSendWarning.Left;
            navDoctorReviews.IconGlyph = "\uE734";   // a star
            sidebar.Controls.Add(navDoctorReviews);

            // Who is signed in follows the role
            lblusr.Text = _user.Name;
            lblrole.Text = _role.ToString();

            // The avatar shows the initials of whoever lblusr names
            avatarUser.Initials = Avatar.InitialsOf(lblusr.Text);
            lblusr.TextChanged += (_, _) => avatarUser.Initials = Avatar.InitialsOf(lblusr.Text);

            // ---- Navigation: every item swaps the page with the slide transition ----
            // WireNav(item, breadcrumb section, breadcrumb page, top-bar title, page factory)
            WireNav(navHome, "Dashboard", "Home", "", HomeView);
            WireNav(navMedicalRecord, "Dashboard", "Medical Record", "Health", () => new MedicalRecordListView(_user));
            WireNav(navDoctorTimings, "Dashboard", "Doctor Timings", "Schedule", () => new DoctorTimingsView());
            WireNav(navBook, "Appointments", "Book", "Visits", () => _role == UserRole.Receptionist  
                                                               ? new BookAppointmentView(_user) 
                                                               : new BookAppointmentView(_user.UserId));
            WireNav(navPatientsSearch, "Patients", "Search", "Directory", () => new PatientsSearchView(_user));
            WireNav(navPatientsRegister, "Patients", "Register", "Intake", () => new RegisterPatientView());
            WireNav(navPatientsMedRecord, "Patients", "Medical Record", "Charts", () => new PatientsSearchView(_user));
            WireNav(navSendWarning, "Admin", "Send Warning", "Notices", () => new AdminSendWarningsView(_user));
            WireNav(navRequestInfoUpdate, "Admin", "Request Information Update", "Updates", () => new AdminRequestInformationUpdateView(_user));
            WireNav(navSystemHealth, "Admin", "System Health", "System Health", () => new SystemHealthView());
            WireNav(navDoctorReviews, "Admin", "Doctor Reviews", "Reviews", () => new AdminReviewsView());

            // Report Bug opens a dialog, so the sidebar selection stays where it is
            navReportBug.Click += (_, _) =>
            {
                using var dialog = new ReportBugDialog(_user);
                if (dialog.ShowDialog(this) == DialogResult.OK) SetStatus("Report sent. Thank you");
            };

            // ---- Logout: UI only (returns to the Login window). Replace with real sign-out later. ----
            btnlogout.Click += (_, _) => { LoggedOut = true; Close(); };

            // Only this role's items are shown, and Home is this role's home page
            LayoutSidebar();
            pnlContent.Controls.Remove(homeViewPatient);
            homeViewPatient.Dispose();
            var home = HomeView();
            home.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(home);

            // Start on Home
            sidebar.MoveTo(navHome, animate: false);
            SetHeader("Dashboard", "Home", "");
            _current = new PageRef(navHome, "Dashboard", "Home", "", HomeView);

            // Dashboard.Current is set while this window is open
            Shown += (_, _) => Current = this;
            Activated += (_, _) => Current = this;
            FormClosed += (_, _) => { if (ReferenceEquals(Current, this)) Current = null; };

            // The toast replaces the old "Status Message" footer
            Shown += (_, _) =>
            {
                if (lblusr.Text.Length > 0) Toast.Show(this, $"Signed in as {lblusr.Text} · {lblrole.Text}");
            };
        }

        /// <summary>Shows a message in the toast (replacement for writing into the old lblstats label).</summary>
        public void SetStatus(string message)
        {
            lblstats.Text = message;
            Toast.Show(this, message);
        }

        public void OpenReschedule(Appointment appointment)
        {
            _showingError = false;
            _current = new PageRef(navBook, "Appointments", "Reschedule", "Visits",
                () => new BookAppointmentView(_user.UserId, appointment));

            sidebar.MoveTo(navBook);
            SetHeader("Appointments", "Reschedule", "Visits");
            Motion.SlideIn(pnlContent, _current.Make());
        }

        public void OpenRecord(User patient)
        {
            _showingError = false;
            // A receptionist has no Medical Record item in the sidebar, so the highlight stays on Search
            var nav = _role == UserRole.Receptionist ? navPatientsSearch : navPatientsMedRecord;
            _current = new PageRef(nav, "Patients", "Medical Record", "Charts",
                                   () => new PatientRecordView(_user, patient));
            sidebar.MoveTo(nav);
            SetHeader("Patients", "Medical Record", "Charts");
            Motion.SlideIn(pnlContent, _current.Make());
        }

        private Control HomeView() => _role switch
        {
            UserRole.Doctor => new DoctorHomeView(_user),
            UserRole.Receptionist => new ReceptionistHomeView(_user),
            UserRole.Admin => new AdminHomeView(_user),
            _ => new PatientHomeView(_user),
        };

        /// <summary>Shows only this role's sidebar items, stacked from the top with the group headings between.</summary>
        private void LayoutSidebar()
        {
            NavItem[] mine = _role switch
            {
                UserRole.Doctor => new[] { navHome, navDoctorTimings, grpPatients, navPatientsSearch, navPatientsMedRecord, navReportBug },
                UserRole.Receptionist => new[] { navHome, navDoctorTimings, grpAppointments, navBook, grpPatients, navPatientsSearch, navPatientsRegister, navReportBug },
                UserRole.Admin => new[] { navHome, grpAdmin, navSendWarning, navRequestInfoUpdate, navDoctorReviews, navSystemHealth, navReportBug },
                _ => new[] { navHome, navMedicalRecord, navDoctorTimings, grpAppointments, navBook, navReportBug },
            };
            foreach (var item in sidebar.Controls.OfType<NavItem>()) item.Visible = false;

            int y = navHome.Top;
            foreach (var item in mine)
            {
                if (item.IsGroupLabel) y += 4;
                if (item == navReportBug) y += 8;
                item.Visible = true;
                item.Top = y;
                y += item.IsGroupLabel ? 38 : 44;
            }
        }

        private void WireNav(NavItem item, string section, string title, string topTitle, Func<Control> make)
        {
            item.Click += (_, _) =>
            {
                if (sidebar.SelectedItem == item && _current?.Title == title && !_showingError) return;
                OpenPage(item, section, title, topTitle, make);
            };
        }

        private void OpenPage(NavItem item, string section, string title, string topTitle, Func<Control> make)
        {
            _showingError = false;
            _current = new PageRef(item, section, title, topTitle, make);
            sidebar.MoveTo(item);
            SetHeader(section, title, topTitle);
            Motion.SlideIn(pnlContent, make());
        }

        // The patient home's Book, View all and Select buttons open the same pages as the sidebar
        public void OpenBook() => OpenPage(navBook, "Appointments", "Book", "Visits", () => new BookAppointmentView(_user.UserId));

        public void OpenMyRecords(Guid? recordId = null) =>
            OpenPage(navMedicalRecord, "Dashboard", "Medical Record", "Health", () => new MedicalRecordListView(_user, recordId));

        // A page's Cancel or Back button: slide back to this user's home
        public void GoHome() => OpenPage(navHome, "Dashboard", "Home", "", HomeView);

        // ---- Error pages ----

        /// <summary>
        /// Slides an error page into the content area. Back returns to the page that was showing (or Home),
        /// Try again rebuilds that page. Any handler already on the page keeps working beside these.
        /// </summary>
        public void ShowError(ErrorPageView page)
        {
            if (IsDisposed || Disposing) { page.Dispose(); return; }
            // _current is never replaced while an error shows, so it is the page Back and Try again return to
            _showingError = true;
            page.BackRequested += (_, _) => LeaveError(retry: false);
            page.RetryRequested += (_, _) => LeaveError(retry: true);
            SetHeader("Dashboard", "Error", page.Title);
            Motion.SlideIn(pnlContent, page);
        }

        /// <summary>Shows the error page for this kind, optionally with your own message in place of the default.</summary>
        public void ShowError(ErrorKind kind, string? message = null)
        {
            ErrorPageView page = kind switch
            {
                ErrorKind.NotFound => new NotFoundView(),
                ErrorKind.NoConnection => new NoConnectionView(),
                ErrorKind.AccessDenied => new AccessDeniedView(),
                _ => new UnexpectedErrorView(),
            };
            if (!string.IsNullOrEmpty(message)) page.Message = message;
            ShowError(page);
        }

        private void LeaveError(bool retry)
        {
            if (!_showingError) return;
            _showingError = false;
            var target = _current ?? new PageRef(navHome, "Dashboard", "Home", "", HomeView);
            sidebar.MoveTo(target.Item);
            SetHeader(target.Section, target.Title, target.TopTitle);
            Motion.SlideIn(pnlContent, target.Make());
            if (retry) SetStatus("Trying again…");
        }

#if DEBUG
        // Preview hook: Ctrl+Shift+1 / 2 / 3 / 4 shows NotFound / NoConnection / Unexpected / AccessDenied
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.Shift | Keys.D1: ShowError(new NotFoundView()); return true;
                case Keys.Control | Keys.Shift | Keys.D2: ShowError(new NoConnectionView()); return true;
                case Keys.Control | Keys.Shift | Keys.D3:
                    ShowError(new UnexpectedErrorView(new InvalidOperationException("Sample exception for the preview (Ctrl+Shift+3).")));
                    return true;
                case Keys.Control | Keys.Shift | Keys.D4: ShowError(new AccessDeniedView()); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
#endif

        /// <summary>Breadcrumb on top, then a short title. On Home the title is the greeting.</summary>
        private void SetHeader(string section, string title, string topTitle)
        {
            lblBreadcrumb.Text = section == "Dashboard" ? $"Dashboard / {title}" : $"Dashboard / {section} / {title}";
            lblDashboardCaption.Text = topTitle.Length == 0 ? Greeting() : topTitle;
        }

        private string Greeting()
        {
            int hour = DateTime.Now.Hour;
            string part = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
            var words = lblusr.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // "Dr. Samir Haddad" is greeted as "Dr. Haddad", everyone else by first name
            string first = words.Length > 1 && words[0] is "Dr." or "Dr" ? $"Dr. {words[^1]}" : words.FirstOrDefault() ?? "";
            return first.Length > 0 ? $"{part}, {first}" : part;
        }

        // No WS_EX_COMPOSITED on this window: with it, every page that has a TextBox (Book, Search, Register...)
        // repainted the whole window nonstop and kept one CPU core at 100%. The sidebar, its items and the
        // page-slide overlay are double-buffered on their own, so nothing flickers without it.
    }
}
