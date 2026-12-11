namespace Haimen_Hospital_System
{
    partial class AttachFilesDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider = new ErrorProvider(components);
            txtFilePath = new RoundedInput();
            txtFileName = new RoundedInput();
            tblRoot = new TableLayoutPanel();
            flowDialogHeader = new FlowLayoutPanel();
            lblAttachTitle = new Label();
            lblAttachSub = new Label();
            pnlAttachTopDivider = new Panel();
            tblFile = new TableLayoutPanel();
            lblFileCaption = new Label();
            btnBrowse = new ModernButton();
            pnlFileName = new Panel();
            lblNameCaption = new Label();
            tblFormatSize = new TableLayoutPanel();
            pnlFileFormat = new Panel();
            txtFileFormat = new RoundedInput();
            lblFormatCaption = new Label();
            pnlFileSize = new Panel();
            txtFileSize = new RoundedInput();
            lblSizeCaption = new Label();
            pnlFileDescription = new Panel();
            hostFileDescription = new CardPanel();
            txtFileDescription = new TextBox();
            lblFileDescCaption = new Label();
            pnlAttachBottomDivider = new Panel();
            flowDialogButtons = new FlowLayoutPanel();
            btnAttachConfirm = new ModernButton();
            btnAttachCancel = new ModernButton();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tblRoot.SuspendLayout();
            flowDialogHeader.SuspendLayout();
            tblFile.SuspendLayout();
            pnlFileName.SuspendLayout();
            tblFormatSize.SuspendLayout();
            pnlFileFormat.SuspendLayout();
            pnlFileSize.SuspendLayout();
            pnlFileDescription.SuspendLayout();
            hostFileDescription.SuspendLayout();
            flowDialogButtons.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // txtFilePath
            // 
            txtFilePath.Dock = DockStyle.Fill;
            errorProvider.SetIconPadding(txtFilePath, -32);
            txtFilePath.Location = new Point(0, 22);
            txtFilePath.Margin = new Padding(0, 0, 12, 0);
            txtFilePath.MaxLength = 32767;
            txtFilePath.MinimumSize = new Size(60, 50);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.PlaceholderText = "Choose a file to attach";
            txtFilePath.Size = new Size(364, 56);
            txtFilePath.TabIndex = 7;
            // 
            // txtFileName
            // 
            txtFileName.Dock = DockStyle.Fill;
            errorProvider.SetIconPadding(txtFileName, -32);
            txtFileName.Location = new Point(0, 22);
            txtFileName.Margin = new Padding(0);
            txtFileName.MaxLength = 32767;
            txtFileName.MinimumSize = new Size(60, 50);
            txtFileName.Name = "txtFileName";
            txtFileName.PlaceholderText = "P3423-26-0231.png";
            txtFileName.ReadOnly = true;
            txtFileName.Size = new Size(496, 50);
            txtFileName.TabIndex = 10;
            // 
            // tblRoot
            // 
            tblRoot.BackColor = Color.White;
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(pnlAttachTopDivider, 0, 1);
            tblRoot.Controls.Add(tblFile, 0, 2);
            tblRoot.Controls.Add(pnlFileName, 0, 3);
            tblRoot.Controls.Add(tblFormatSize, 0, 4);
            tblRoot.Controls.Add(pnlFileDescription, 0, 5);
            tblRoot.Controls.Add(pnlAttachBottomDivider, 0, 6);
            tblRoot.Controls.Add(flowDialogButtons, 0, 7);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.Padding = new Padding(32, 26, 32, 20);
            tblRoot.RowCount = 8;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Size = new Size(560, 618);
            tblRoot.TabIndex = 0;
            // 
            // flowDialogHeader
            // 
            flowDialogHeader.BackColor = Color.Transparent;
            flowDialogHeader.Controls.Add(lblAttachTitle);
            flowDialogHeader.Controls.Add(lblAttachSub);
            flowDialogHeader.Dock = DockStyle.Fill;
            flowDialogHeader.FlowDirection = FlowDirection.TopDown;
            flowDialogHeader.Location = new Point(32, 26);
            flowDialogHeader.Margin = new Padding(0);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.Size = new Size(496, 72);
            flowDialogHeader.TabIndex = 1;
            flowDialogHeader.WrapContents = false;
            // 
            // lblAttachTitle
            // 
            lblAttachTitle.AutoSize = true;
            lblAttachTitle.BackColor = Color.Transparent;
            lblAttachTitle.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblAttachTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblAttachTitle.Location = new Point(0, 0);
            lblAttachTitle.Margin = new Padding(0, 0, 0, 2);
            lblAttachTitle.Name = "lblAttachTitle";
            lblAttachTitle.Size = new Size(166, 36);
            lblAttachTitle.TabIndex = 2;
            lblAttachTitle.Text = "Attach a file";
            // 
            // lblAttachSub
            // 
            lblAttachSub.AutoSize = true;
            lblAttachSub.BackColor = Color.Transparent;
            lblAttachSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblAttachSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblAttachSub.Location = new Point(0, 38);
            lblAttachSub.Margin = new Padding(0);
            lblAttachSub.Name = "lblAttachSub";
            lblAttachSub.Size = new Size(262, 19);
            lblAttachSub.TabIndex = 3;
            lblAttachSub.Text = "Choose a file and add a short description.";
            // 
            // pnlAttachTopDivider
            // 
            pnlAttachTopDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlAttachTopDivider.Dock = DockStyle.Fill;
            pnlAttachTopDivider.Location = new Point(32, 98);
            pnlAttachTopDivider.Margin = new Padding(0);
            pnlAttachTopDivider.Name = "pnlAttachTopDivider";
            pnlAttachTopDivider.Size = new Size(496, 1);
            pnlAttachTopDivider.TabIndex = 4;
            // 
            // tblFile
            // 
            tblFile.BackColor = Color.Transparent;
            tblFile.ColumnCount = 2;
            tblFile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFile.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblFile.Controls.Add(lblFileCaption, 0, 0);
            tblFile.Controls.Add(txtFilePath, 0, 1);
            tblFile.Controls.Add(btnBrowse, 1, 1);
            tblFile.Dock = DockStyle.Fill;
            tblFile.Location = new Point(32, 99);
            tblFile.Margin = new Padding(0);
            tblFile.Name = "tblFile";
            tblFile.RowCount = 2;
            tblFile.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tblFile.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFile.Size = new Size(496, 78);
            tblFile.TabIndex = 5;
            // 
            // lblFileCaption
            // 
            lblFileCaption.Anchor = AnchorStyles.Left;
            lblFileCaption.AutoSize = true;
            lblFileCaption.BackColor = Color.Transparent;
            lblFileCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFileCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblFileCaption.Location = new Point(4, 3);
            lblFileCaption.Margin = new Padding(4, 0, 0, 0);
            lblFileCaption.Name = "lblFileCaption";
            lblFileCaption.Size = new Size(25, 16);
            lblFileCaption.TabIndex = 6;
            lblFileCaption.Text = "File";
            // 
            // btnBrowse
            // 
            btnBrowse.Dock = DockStyle.Fill;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBrowse.Location = new Point(376, 26);
            btnBrowse.Margin = new Padding(0, 4, 0, 2);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(120, 50);
            btnBrowse.TabIndex = 8;
            btnBrowse.Text = "Browse...";
            btnBrowse.Variant = ButtonVariant.Soft;
            // 
            // pnlFileName
            // 
            pnlFileName.BackColor = Color.Transparent;
            pnlFileName.Controls.Add(txtFileName);
            pnlFileName.Controls.Add(lblNameCaption);
            pnlFileName.Dock = DockStyle.Fill;
            pnlFileName.Location = new Point(32, 177);
            pnlFileName.Margin = new Padding(0, 0, 0, 8);
            pnlFileName.Name = "pnlFileName";
            pnlFileName.Size = new Size(496, 70);
            pnlFileName.TabIndex = 9;
            // 
            // lblNameCaption
            // 
            lblNameCaption.BackColor = Color.Transparent;
            lblNameCaption.Dock = DockStyle.Top;
            lblNameCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblNameCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblNameCaption.Location = new Point(0, 0);
            lblNameCaption.Name = "lblNameCaption";
            lblNameCaption.Size = new Size(496, 22);
            lblNameCaption.TabIndex = 11;
            lblNameCaption.Text = "Name";
            lblNameCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tblFormatSize
            // 
            tblFormatSize.BackColor = Color.Transparent;
            tblFormatSize.ColumnCount = 2;
            tblFormatSize.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFormatSize.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFormatSize.Controls.Add(pnlFileFormat, 0, 0);
            tblFormatSize.Controls.Add(pnlFileSize, 1, 0);
            tblFormatSize.Dock = DockStyle.Fill;
            tblFormatSize.Location = new Point(32, 255);
            tblFormatSize.Margin = new Padding(0);
            tblFormatSize.Name = "tblFormatSize";
            tblFormatSize.RowCount = 1;
            tblFormatSize.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFormatSize.Size = new Size(496, 78);
            tblFormatSize.TabIndex = 12;
            // 
            // pnlFileFormat
            // 
            pnlFileFormat.BackColor = Color.Transparent;
            pnlFileFormat.Controls.Add(txtFileFormat);
            pnlFileFormat.Controls.Add(lblFormatCaption);
            pnlFileFormat.Dock = DockStyle.Fill;
            pnlFileFormat.Location = new Point(0, 0);
            pnlFileFormat.Margin = new Padding(0, 0, 8, 8);
            pnlFileFormat.Name = "pnlFileFormat";
            pnlFileFormat.Size = new Size(240, 70);
            pnlFileFormat.TabIndex = 13;
            // 
            // txtFileFormat
            // 
            txtFileFormat.Dock = DockStyle.Fill;
            txtFileFormat.Location = new Point(0, 22);
            txtFileFormat.Margin = new Padding(0);
            txtFileFormat.MaxLength = 32767;
            txtFileFormat.MinimumSize = new Size(60, 50);
            txtFileFormat.Name = "txtFileFormat";
            txtFileFormat.PlaceholderText = "PNG";
            txtFileFormat.ReadOnly = true;
            txtFileFormat.Size = new Size(240, 50);
            txtFileFormat.TabIndex = 14;
            // 
            // lblFormatCaption
            // 
            lblFormatCaption.BackColor = Color.Transparent;
            lblFormatCaption.Dock = DockStyle.Top;
            lblFormatCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFormatCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblFormatCaption.Location = new Point(0, 0);
            lblFormatCaption.Name = "lblFormatCaption";
            lblFormatCaption.Size = new Size(240, 22);
            lblFormatCaption.TabIndex = 15;
            lblFormatCaption.Text = "Format";
            lblFormatCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlFileSize
            // 
            pnlFileSize.BackColor = Color.Transparent;
            pnlFileSize.Controls.Add(txtFileSize);
            pnlFileSize.Controls.Add(lblSizeCaption);
            pnlFileSize.Dock = DockStyle.Fill;
            pnlFileSize.Location = new Point(256, 0);
            pnlFileSize.Margin = new Padding(8, 0, 0, 8);
            pnlFileSize.Name = "pnlFileSize";
            pnlFileSize.Size = new Size(240, 70);
            pnlFileSize.TabIndex = 16;
            // 
            // txtFileSize
            // 
            txtFileSize.Dock = DockStyle.Fill;
            txtFileSize.Location = new Point(0, 22);
            txtFileSize.Margin = new Padding(0);
            txtFileSize.MaxLength = 32767;
            txtFileSize.MinimumSize = new Size(60, 50);
            txtFileSize.Name = "txtFileSize";
            txtFileSize.PlaceholderText = "24.1KB";
            txtFileSize.ReadOnly = true;
            txtFileSize.Size = new Size(240, 50);
            txtFileSize.TabIndex = 17;
            // 
            // lblSizeCaption
            // 
            lblSizeCaption.BackColor = Color.Transparent;
            lblSizeCaption.Dock = DockStyle.Top;
            lblSizeCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblSizeCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSizeCaption.Location = new Point(0, 0);
            lblSizeCaption.Name = "lblSizeCaption";
            lblSizeCaption.Size = new Size(240, 22);
            lblSizeCaption.TabIndex = 18;
            lblSizeCaption.Text = "Size";
            lblSizeCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlFileDescription
            // 
            pnlFileDescription.BackColor = Color.Transparent;
            pnlFileDescription.Controls.Add(hostFileDescription);
            pnlFileDescription.Controls.Add(lblFileDescCaption);
            pnlFileDescription.Dock = DockStyle.Fill;
            pnlFileDescription.Location = new Point(32, 333);
            pnlFileDescription.Margin = new Padding(0);
            pnlFileDescription.Name = "pnlFileDescription";
            pnlFileDescription.Size = new Size(496, 208);
            pnlFileDescription.TabIndex = 19;
            // 
            // hostFileDescription
            // 
            hostFileDescription.BackColor = Color.Transparent;
            hostFileDescription.CardColor = Color.FromArgb(250, 247, 242);
            hostFileDescription.Controls.Add(txtFileDescription);
            hostFileDescription.Dock = DockStyle.Fill;
            hostFileDescription.Location = new Point(0, 22);
            hostFileDescription.Margin = new Padding(4);
            hostFileDescription.Name = "hostFileDescription";
            hostFileDescription.Padding = new Padding(14, 10, 10, 10);
            hostFileDescription.Radius = 11;
            hostFileDescription.Shadow = false;
            hostFileDescription.Size = new Size(496, 186);
            hostFileDescription.TabIndex = 20;
            // 
            // txtFileDescription
            // 
            txtFileDescription.BackColor = Color.FromArgb(250, 247, 242);
            txtFileDescription.BorderStyle = BorderStyle.None;
            txtFileDescription.Dock = DockStyle.Fill;
            txtFileDescription.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtFileDescription.ForeColor = Color.FromArgb(43, 45, 66);
            txtFileDescription.Location = new Point(14, 10);
            txtFileDescription.Multiline = true;
            txtFileDescription.Name = "txtFileDescription";
            txtFileDescription.PlaceholderText = "What is in this file?";
            txtFileDescription.Size = new Size(472, 166);
            txtFileDescription.TabIndex = 21;
            // 
            // lblFileDescCaption
            // 
            lblFileDescCaption.BackColor = Color.Transparent;
            lblFileDescCaption.Dock = DockStyle.Top;
            lblFileDescCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFileDescCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblFileDescCaption.Location = new Point(0, 0);
            lblFileDescCaption.Name = "lblFileDescCaption";
            lblFileDescCaption.Size = new Size(496, 22);
            lblFileDescCaption.TabIndex = 22;
            lblFileDescCaption.Text = "Description";
            lblFileDescCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlAttachBottomDivider
            // 
            pnlAttachBottomDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlAttachBottomDivider.Dock = DockStyle.Fill;
            pnlAttachBottomDivider.Location = new Point(32, 541);
            pnlAttachBottomDivider.Margin = new Padding(0);
            pnlAttachBottomDivider.Name = "pnlAttachBottomDivider";
            pnlAttachBottomDivider.Size = new Size(496, 1);
            pnlAttachBottomDivider.TabIndex = 23;
            // 
            // flowDialogButtons
            // 
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.Controls.Add(btnAttachConfirm);
            flowDialogButtons.Controls.Add(btnAttachCancel);
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Location = new Point(32, 542);
            flowDialogButtons.Margin = new Padding(0);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.Size = new Size(496, 56);
            flowDialogButtons.TabIndex = 24;
            flowDialogButtons.WrapContents = false;
            // 
            // btnAttachConfirm
            // 
            btnAttachConfirm.FlatStyle = FlatStyle.Flat;
            btnAttachConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnAttachConfirm.Location = new Point(346, 10);
            btnAttachConfirm.Margin = new Padding(8, 10, 0, 0);
            btnAttachConfirm.Name = "btnAttachConfirm";
            btnAttachConfirm.Size = new Size(150, 44);
            btnAttachConfirm.TabIndex = 25;
            btnAttachConfirm.Text = "Attach file";
            // 
            // btnAttachCancel
            // 
            btnAttachCancel.FlatStyle = FlatStyle.Flat;
            btnAttachCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnAttachCancel.Location = new Point(228, 10);
            btnAttachCancel.Margin = new Padding(8, 10, 0, 0);
            btnAttachCancel.Name = "btnAttachCancel";
            btnAttachCancel.Size = new Size(110, 44);
            btnAttachCancel.TabIndex = 26;
            btnAttachCancel.Text = "Cancel";
            btnAttachCancel.Variant = ButtonVariant.Ghost;
            // 
            // AttachFilesDialog
            // 
            AcceptButton = btnAttachConfirm;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnAttachCancel;
            ClientSize = new Size(560, 618);
            Controls.Add(tblRoot);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AttachFilesDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Attach Files";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            flowDialogHeader.PerformLayout();
            tblFile.ResumeLayout(false);
            tblFile.PerformLayout();
            pnlFileName.ResumeLayout(false);
            tblFormatSize.ResumeLayout(false);
            pnlFileFormat.ResumeLayout(false);
            pnlFileSize.ResumeLayout(false);
            pnlFileDescription.ResumeLayout(false);
            hostFileDescription.ResumeLayout(false);
            hostFileDescription.PerformLayout();
            flowDialogButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private FlowLayoutPanel flowDialogHeader;
        private Label lblAttachTitle;
        private Label lblAttachSub;
        private Panel pnlAttachTopDivider;
        private TableLayoutPanel tblFile;
        private Label lblFileCaption;
        private RoundedInput txtFilePath;
        private ModernButton btnBrowse;
        private Panel pnlFileName;
        private RoundedInput txtFileName;
        private Label lblNameCaption;
        private TableLayoutPanel tblFormatSize;
        private Panel pnlFileFormat;
        private RoundedInput txtFileFormat;
        private Label lblFormatCaption;
        private Panel pnlFileSize;
        private RoundedInput txtFileSize;
        private Label lblSizeCaption;
        private Panel pnlFileDescription;
        private CardPanel hostFileDescription;
        private TextBox txtFileDescription;
        private Label lblFileDescCaption;
        private Panel pnlAttachBottomDivider;
        private FlowLayoutPanel flowDialogButtons;
        private ModernButton btnAttachConfirm;
        private ModernButton btnAttachCancel;
        private ErrorProvider errorProvider;
    }
}
