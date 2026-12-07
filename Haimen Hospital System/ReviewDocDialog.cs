using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class ReviewDocDialog : Form
    {
        private readonly FormValidator _validator;

        public ReviewDocDialog()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Require(rchtxtdesc, "Write a short review");
            btnsubmit.Click += (_, _) =>
            {
                if (_validator.Validate()) Toast.Show(this, "Review ready to submit");
            };
            boxdocimg.Initials = "DR";
            Motion.FadeIn(this);
        }
    }
}
