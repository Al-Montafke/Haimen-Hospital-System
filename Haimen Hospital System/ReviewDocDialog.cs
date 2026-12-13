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
        private PictureBox[] _stars = [];

        /// <summary>How many stars the patient chose (0 until they click one).</summary>
        public int Stars { get; private set; }
        public string Description => rchtxtdesc.Text;

        public ReviewDocDialog()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .MinLength(rchtxtdesc, 100, "Write at least 100 characters");
            btnsubmit.Click += (_, _) =>
            {
                if (!_validator.Validate()) return;
                if (Stars == 0) { Toast.Show(this, "Choose from 1 to 5 stars", isError: true); return; }
                DialogResult = DialogResult.OK;   // closes the dialog; the page that opened it saves the review
            };
            btncncl.Click += (_, _) => Close();

            _stars = new[] { picboxstar1, picboxstar2, picboxstar3, picboxstar4, picboxstar5 };
            for (int i = 0; i < _stars.Length; i++)
            {
                int value = i + 1;   // a copy for this star, so each click handler remembers its own number
                _stars[i].Click += (_, _) => ChooseStars(value);
            }
            boxdocimg.Initials = "DR";
            Motion.FadeIn(this);
        }

        public ReviewDocDialog(string doctorName) : this()
        {
            lbldocname.Text = doctorName;
            boxdocimg.Initials = Avatar.InitialsOf(doctorName);
        }

        // Stars 1..value are filled, the rest are empty
        private void ChooseStars(int value)
        {
            Stars = value;
            for (int i = 0; i < _stars.Length; i++)
                _stars[i].Image = i < value ? Properties.Resources.Filled_star : Properties.Resources.Empty_star;
        }
    }
}
