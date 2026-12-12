using HaimenHospital.Core.Models;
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
                Motion.CountUp(lblStatUsers, 48, 800, 360);
            };
        }

        public AdminHomeView(User user) : this()
        {
            identityBlockHome.ShowUser(user);
        }

        private static void AddRows(ListView list, params (string, string, string)[] rows)
        {
            foreach (var (a, b, c) in rows) list.Items.Add(new ListViewItem(new[] { a, b, c }));
        }
    }
}
