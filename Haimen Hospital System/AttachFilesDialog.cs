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
            btnAttachConfirm.Click += (_, _) => { if (_validator.Validate()) DialogResult = DialogResult.OK; };
            btnAttachCancel.DialogResult = DialogResult.Cancel;
            btnBrowse.Click += (_, _) => Browse();
            txtFileName.ReadOnly = true;
            txtFileFormat.ReadOnly = true;
            txtFileSize.ReadOnly = true;
            txtFileDescription.MaxLength = 500;   // the Description column's size
            txtFilePath.IconGlyph = Theme.Glyph.Document;
            btnAttachConfirm.IconGlyph = Theme.Glyph.Add;
            Motion.FadeIn(this);
        }

        public string FilePath => txtFilePath.Text;
        public string FileName => txtFileName.Text;
        public string Description => txtFileDescription.Text;

        private void Browse()
        {
            using var open = new OpenFileDialog
            {
                Title = "Choose a file to attach",
                Filter = "Documents and images|*.pdf;*.jpg;*.jpeg;*.png;*.docx;*.txt|All files|*.*",
            };
            if (open.ShowDialog(this) != DialogResult.OK) return;

            var info = new FileInfo(open.FileName);
            txtFilePath.Text = info.FullName;
            txtFileName.Text = info.Name;
            txtFileFormat.Text = info.Extension.TrimStart('.').ToUpper();
            txtFileSize.Text = PatientRecordView.SizeText(info.Length);
        }
    }
}
