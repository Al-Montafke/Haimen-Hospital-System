using HaimenHospital.Core.Models;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AdminHomeView : UserControl
    {
        private int _overdue = 48;   // the sample value the designer shows
        public AdminHomeView()
        {
            InitializeComponent();
            Theme.Apply(this);
            identityBlockHome.ShowPerson("Daniel Brooks", "HMN-A0001", "1985-0819-4417", "Male", "41", "19 Aug 1985", "daniel.brooks@haimen.example", "DB");
            AddRows(lvWarnings,
                ("Out-Of-Date Document", "07 Nov", "Omar Haddad"), ("Missing information required", "09 Nov", "Chloe Martin"),
                ("Wrong data provided", "10 Nov", "Ivan Petrov"), ("Out-Of-Date Document", "11 Nov", "Grace Liu"));
            AddRows(lvRequests,
                ("Emergency contact", "13 Nov", "Pending"), ("Updated phone number", "16 Nov", "Pending"),
                ("Referral letter", "08 Nov", "Received"), ("Consent form", "18 Nov", "Pending"));
            AddRows(lvBugReports,
                ("Toast hides the Save button", "08 Nov", "Open"), ("Slow search results", "09 Nov", "In progress"),
                ("Logout asks twice", "10 Nov", "Open"), ("Typo on welcome page", "10 Nov", "Resolved"));
            // The stat tiles count up the first time the page is shown.
            // The first three count the rows in the lists below; the last is how many people signed in this week.
            Load += (_, _) =>
            {
                Motion.CountUp(lblStatWarnings, lvWarnings.Items.Count, 800, 150);
                Motion.CountUp(lblStatRequests, lvRequests.Items.Count, 800, 220);
                Motion.CountUp(lblStatBugs, lvBugReports.Items.Count, 800, 290);
                Motion.CountUp(lblStatUsers, _overdue, 800, 360);
            };
        }

        public AdminHomeView(User user) : this()
        {
            identityBlockHome.ShowUser(user);
            lblStatUsersCaption.Text = "OVERDUE REQUESTS";   // the app doesn't track sign-ins, so this tile shows something it knows
            lblStatUsersHint.Text = "Past their due date";
            ShowWarningsAndRequests();
            ShowBugReports();
            lvBugReports.DoubleClick += (_, _) => OpenBugReport();
        }

        private void ShowBugReports()
        {
            lvBugReports.Items.Clear();
            foreach (var bug in new BugReportService(new SqlBugReportRepository()).All())
            {
                string status = bug.Status == BugStatus.InProgress ? "In progress" : bug.Status.ToString();
                var row = new ListViewItem(new[] { bug.Description, bug.ReportedAt.ToString("dd MMM"), status });
                row.Tag = bug;   // the row keeps its report, so a double-click can open it
                lvBugReports.Items.Add(row);
            }
        }

        // View Bug Status (A1 Figure 17): the admin reads the report and sees its status; nothing is changed here
        private void OpenBugReport()
        {
            if (lvBugReports.SelectedItems.Count == 0 || lvBugReports.SelectedItems[0].Tag is not BugReport bug) return;
            MessageBox.Show(
                $"{bug.Description}\n\nReported by {bug.ReporterName} on {bug.ReportedAt:dd MMM yyyy, HH:mm}\nStatus: {lvBugReports.SelectedItems[0].SubItems[2].Text}",
                "Bug report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowWarningsAndRequests()
        {
            var service = new AdminService(new SqlWarningRepository(), new SqlInfoRequestRepository());

            lvWarnings.Items.Clear();
            foreach (var w in service.AllWarnings())
                lvWarnings.Items.Add(new ListViewItem(new[] { w.Reason, w.SentAt.ToString("dd MMM"), w.UserName }));

            lvRequests.Items.Clear();
            var requests = service.AllRequests();
            foreach (var r in requests)
                lvRequests.Items.Add(new ListViewItem(new[] { $"{r.Subject} ({r.UserName})", r.DueDate.ToString("dd MMM"), AdminService.StatusOn(r, DateTime.Today).ToString() }));
            _overdue = requests.Count(r => AdminService.StatusOn(r, DateTime.Today) == RequestStatus.Overdue);
        }

        private static void AddRows(ListView list, params (string, string, string)[] rows)
        {
            foreach (var (a, b, c) in rows) list.Items.Add(new ListViewItem(new[] { a, b, c }));
        }
    }
}
