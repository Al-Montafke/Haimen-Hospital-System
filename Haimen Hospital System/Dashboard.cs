namespace Haimen_Hospital_System
{
    /// <summary>Who is signed in. Decides which sidebar items and which home page the Dashboard shows.</summary>
    public enum UserRole { Patient, Doctor, Receptionist, Admin }

    public partial class Dashboard : Form
    {
        private readonly UserRole _role;

        /// <summary>The role this dashboard was opened for.</summary>
        public UserRole Role => _role;

        /// <summary>True when the user pressed Logout (as opposed to closing the window).</summary>
        public bool LoggedOut { get; private set; }

        /// <summary>Opens the dashboard for a patient (what Login does).</summary>
        public Dashboard() : this(UserRole.Patient) { }

        public Dashboard(UserRole role)
        {
            _role = role;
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
            navReportBug.IconGlyph = Theme.Glyph.Bug;
            btnlogout.IconGlyph = Theme.Glyph.SignOut;

            // Who is signed in follows the role
            lblusr.Text = _role switch
            {
                UserRole.Doctor => "Dr. Samir Haddad",
                UserRole.Receptionist => "Marta Kowalski",
                UserRole.Admin => "Daniel Brooks",
                _ => "Priya Nair",
            };
            lblrole.Text = _role.ToString();

            // The avatar shows the initials of whoever lblusr names
            avatarUser.Initials = Avatar.InitialsOf(lblusr.Text);
            lblusr.TextChanged += (_, _) => avatarUser.Initials = Avatar.InitialsOf(lblusr.Text);

            // ---- Navigation: every item swaps the page with the slide transition ----
            // WireNav(item, breadcrumb section, breadcrumb page, top-bar title, page factory)
            WireNav(navHome, "Dashboard", "Home", "", HomeView);
            WireNav(navMedicalRecord, "Dashboard", "Medical Record", "Health", () => new MedicalRecordListView());
            WireNav(navDoctorTimings, "Dashboard", "Doctor Timings", "Schedule", () => new DoctorTimingsView());
            WireNav(navBook, "Appointments", "Book", "Visits", () => new BookAppointmentView());
            WireNav(navPatientsSearch, "Patients", "Search", "Directory", () => new PatientsSearchView());
            WireNav(navPatientsRegister, "Patients", "Register", "Intake", () => new RegisterPatientView());
            WireNav(navPatientsMedRecord, "Patients", "Medical Record", "Charts", () => new PatientRecordView());
            WireNav(navSendWarning, "Admin", "Send Warning", "Notices", () => new AdminSendWarningsView());
            WireNav(navRequestInfoUpdate, "Admin", "Request Information Update", "Updates", () => new AdminRequestInformationUpdateView());

            // Report Bug opens a dialog, so the sidebar selection stays where it is
            navReportBug.Click += (_, _) =>
            {
                using var dialog = new ReportBugDialog();
                dialog.ShowDialog(this);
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

        private Control HomeView() => _role switch
        {
            UserRole.Doctor => new DoctorHomeView(),
            UserRole.Receptionist => new ReceptionistHomeView(),
            UserRole.Admin => new AdminHomeView(),
            _ => new PatientHomeView(),
        };

        /// <summary>Shows only this role's sidebar items, stacked from the top with the group headings between.</summary>
        private void LayoutSidebar()
        {
            NavItem[] mine = _role switch
            {
                UserRole.Doctor => new[] { navHome, navDoctorTimings, grpPatients, navPatientsSearch, navPatientsMedRecord, navReportBug },
                UserRole.Receptionist => new[] { navHome, navDoctorTimings, grpAppointments, navBook, grpPatients, navPatientsSearch, navPatientsRegister, navReportBug },
                UserRole.Admin => new[] { navHome, grpAdmin, navSendWarning, navRequestInfoUpdate, navReportBug },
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
                if (sidebar.SelectedItem == item) return;
                sidebar.MoveTo(item);
                SetHeader(section, title, topTitle);
                Motion.SlideIn(pnlContent, make());
            };
        }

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
            string first = words.Length > 1 && words[0] == "Dr." ? $"Dr. {words[^1]}" : words.FirstOrDefault() ?? "";
            return first.Length > 0 ? $"{part}, {first}" : part;
        }

        // Double-buffers the whole window so the sidebar pill and page swaps do not flicker
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }
    }
}
