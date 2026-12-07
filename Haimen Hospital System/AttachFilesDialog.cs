using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AttachFilesDialog : Form
    {
        private readonly FormValidator _validator;

        public AttachFilesDialog()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Require(txtFilePath, "Choose a file to attach")
                .Require(txtFileName, "Enter a file name");
            btnAttachConfirm.Click += (_, _) =>
            {
                if (_validator.Validate()) Toast.Show(this, "File ready to attach");
            };
            txtFilePath.IconGlyph = Theme.Glyph.Document;
            btnAttachConfirm.IconGlyph = Theme.Glyph.Add;
            Motion.FadeIn(this);
        }
    }
}
