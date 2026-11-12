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
        public AttachFilesDialog()
        {
            InitializeComponent();
            Theme.Apply(this);
            txtFilePath.IconGlyph = Theme.Glyph.Document;
            btnAttachConfirm.IconGlyph = Theme.Glyph.Add;
            Motion.FadeIn(this);
        }
    }
}
