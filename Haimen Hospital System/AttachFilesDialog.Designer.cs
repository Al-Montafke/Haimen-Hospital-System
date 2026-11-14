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
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tblRoot = new TableLayoutPanel();
            flowDialogHeader = new FlowLayoutPanel();
            lblAttachTitle = new Label();
            lblAttachSub = new Label();
            pnlAttachTopDivider = new Panel();
            tblFile = new TableLayoutPanel();
            lblFileCaption = new Label();
            txtFilePath = new RoundedInput();
            btnBrowse = new ModernButton();
            pnlFileName = new Panel();
            txtFileName = new RoundedInput();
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
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.White;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.Padding = new Padding(32, 26, 32, 20);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 8;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(pnlAttachTopDivider, 0, 1);
            tblRoot.Controls.Add(tblFile, 0, 2);
            tblRoot.Controls.Add(pnlFileName, 0, 3);
            tblRoot.Controls.Add(tblFormatSize, 0, 4);
            tblRoot.Controls.Add(pnlFileDescription, 0, 5);
            tblRoot.Controls.Add(pnlAttachBottomDivider, 0, 6);
            tblRoot.Controls.Add(flowDialogButtons, 0, 7);
            tblRoot.Name = "tblRoot";
            tblRoot.TabIndex = 0;
            //
            // flowDialogHeader
            //
            flowDialogHeader.Dock = DockStyle.Fill;
            flowDialogHeader.BackColor = Color.Transparent;
            flowDialogHeader.FlowDirection = FlowDirection.TopDown;
            flowDialogHeader.Margin = new Padding(0, 0, 0, 0);
            flowDialogHeader.WrapContents = false;
            flowDialogHeader.Controls.Add(lblAttachTitle);
            flowDialogHeader.Controls.Add(lblAttachSub);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.TabIndex = 1;
            //
            // lblAttachTitle
            //
            lblAttachTitle.AutoSize = true;
            lblAttachTitle.BackColor = Color.Transparent;
            lblAttachTitle.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblAttachTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblAttachTitle.Margin = new Padding(-3, 0, 0, 2);
            lblAttachTitle.Text = "Attach a file";
            lblAttachTitle.Name = "lblAttachTitle";
            lblAttachTitle.TabIndex = 2;
            //
            // lblAttachSub
            //
            lblAttachSub.AutoSize = true;
            lblAttachSub.BackColor = Color.Transparent;
            lblAttachSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblAttachSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblAttachSub.Margin = new Padding(0, 0, 0, 0);
            lblAttachSub.Text = "Choose a file and add a short description.";
            lblAttachSub.Name = "lblAttachSub";
            lblAttachSub.TabIndex = 3;
            //
            // pnlAttachTopDivider
            //
            pnlAttachTopDivider.Dock = DockStyle.Fill;
            pnlAttachTopDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlAttachTopDivider.Margin = new Padding(0, 0, 0, 0);
            pnlAttachTopDivider.Size = new Size(100, 1);
            pnlAttachTopDivider.Name = "pnlAttachTopDivider";
            pnlAttachTopDivider.TabIndex = 4;
            //
            // tblFile
            //
            tblFile.Dock = DockStyle.Fill;
            tblFile.BackColor = Color.Transparent;
            tblFile.Margin = new Padding(0, 0, 0, 0);
            tblFile.ColumnCount = 2;
            tblFile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFile.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblFile.RowCount = 2;
            tblFile.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tblFile.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFile.Controls.Add(lblFileCaption, 0, 0);
            tblFile.Controls.Add(txtFilePath, 0, 1);
            tblFile.Controls.Add(btnBrowse, 1, 1);
            tblFile.Name = "tblFile";
            tblFile.TabIndex = 5;
            //
            // lblFileCaption
            //
            lblFileCaption.Anchor = AnchorStyles.Left;
            lblFileCaption.AutoSize = true;
            lblFileCaption.BackColor = Color.Transparent;
            lblFileCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFileCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblFileCaption.Margin = new Padding(4, 0, 0, 0);
            lblFileCaption.Text = "File";
            lblFileCaption.Name = "lblFileCaption";
            lblFileCaption.TabIndex = 6;
            //
            // txtFilePath
            //
            txtFilePath.Dock = DockStyle.Fill;
            txtFilePath.Margin = new Padding(0, 0, 12, 0);
            txtFilePath.MinimumSize = new Size(60, 50);
            txtFilePath.PlaceholderText = "Choose a file to attach";
            txtFilePath.Size = new Size(240, 50);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.TabIndex = 7;
            //
            // btnBrowse
            //
            btnBrowse.Dock = DockStyle.Fill;
            btnBrowse.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBrowse.Margin = new Padding(0, 4, 0, 2);
            btnBrowse.Size = new Size(110, 44);
            btnBrowse.Text = "Browse...";
            btnBrowse.Variant = ButtonVariant.Soft;
            btnBrowse.Name = "btnBrowse";
            btnBrowse.TabIndex = 8;
            //
            // pnlFileName
            //
            pnlFileName.Dock = DockStyle.Fill;
            pnlFileName.BackColor = Color.Transparent;
            pnlFileName.Margin = new Padding(0, 0, 0, 8);
            pnlFileName.Controls.Add(txtFileName);
            pnlFileName.Controls.Add(lblNameCaption);
            pnlFileName.Name = "pnlFileName";
            pnlFileName.TabIndex = 9;
            //
            // txtFileName
            //
            txtFileName.Margin = new Padding(0, 0, 0, 0);
            txtFileName.MinimumSize = new Size(60, 50);
            txtFileName.PlaceholderText = "P3423-26-0231.png";
            txtFileName.ReadOnly = true;
            txtFileName.Size = new Size(240, 50);
            txtFileName.Dock = DockStyle.Fill;
            txtFileName.Name = "txtFileName";
            txtFileName.TabIndex = 10;
            //
            // lblNameCaption
            //
            lblNameCaption.Dock = DockStyle.Top;
            lblNameCaption.BackColor = Color.Transparent;
            lblNameCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblNameCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblNameCaption.Size = new Size(100, 22);
            lblNameCaption.TextAlign = ContentAlignment.BottomLeft;
            lblNameCaption.Text = "Name";
            lblNameCaption.Name = "lblNameCaption";
            lblNameCaption.TabIndex = 11;
            //
            // tblFormatSize
            //
            tblFormatSize.Dock = DockStyle.Fill;
            tblFormatSize.BackColor = Color.Transparent;
            tblFormatSize.Margin = new Padding(0, 0, 0, 0);
            tblFormatSize.ColumnCount = 2;
            tblFormatSize.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFormatSize.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFormatSize.RowCount = 1;
            tblFormatSize.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFormatSize.Controls.Add(pnlFileFormat, 0, 0);
            tblFormatSize.Controls.Add(pnlFileSize, 1, 0);
            tblFormatSize.Name = "tblFormatSize";
            tblFormatSize.TabIndex = 12;
            //
            // pnlFileFormat
            //
            pnlFileFormat.Dock = DockStyle.Fill;
            pnlFileFormat.BackColor = Color.Transparent;
            pnlFileFormat.Margin = new Padding(0, 0, 8, 8);
            pnlFileFormat.Controls.Add(txtFileFormat);
            pnlFileFormat.Controls.Add(lblFormatCaption);
            pnlFileFormat.Name = "pnlFileFormat";
            pnlFileFormat.TabIndex = 13;
            //
            // txtFileFormat
            //
            txtFileFormat.Margin = new Padding(0, 0, 0, 0);
            txtFileFormat.MinimumSize = new Size(60, 50);
            txtFileFormat.PlaceholderText = "PNG";
            txtFileFormat.ReadOnly = true;
            txtFileFormat.Size = new Size(240, 50);
            txtFileFormat.Dock = DockStyle.Fill;
            txtFileFormat.Name = "txtFileFormat";
            txtFileFormat.TabIndex = 14;
            //
            // lblFormatCaption
            //
            lblFormatCaption.Dock = DockStyle.Top;
            lblFormatCaption.BackColor = Color.Transparent;
            lblFormatCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFormatCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblFormatCaption.Size = new Size(100, 22);
            lblFormatCaption.TextAlign = ContentAlignment.BottomLeft;
            lblFormatCaption.Text = "Format";
            lblFormatCaption.Name = "lblFormatCaption";
            lblFormatCaption.TabIndex = 15;
            //
            // pnlFileSize
            //
            pnlFileSize.Dock = DockStyle.Fill;
            pnlFileSize.BackColor = Color.Transparent;
            pnlFileSize.Margin = new Padding(8, 0, 0, 8);
            pnlFileSize.Controls.Add(txtFileSize);
            pnlFileSize.Controls.Add(lblSizeCaption);
            pnlFileSize.Name = "pnlFileSize";
            pnlFileSize.TabIndex = 16;
            //
            // txtFileSize
            //
            txtFileSize.Margin = new Padding(0, 0, 0, 0);
            txtFileSize.MinimumSize = new Size(60, 50);
            txtFileSize.PlaceholderText = "24.1KB";
            txtFileSize.ReadOnly = true;
            txtFileSize.Size = new Size(240, 50);
            txtFileSize.Dock = DockStyle.Fill;
            txtFileSize.Name = "txtFileSize";
            txtFileSize.TabIndex = 17;
            //
            // lblSizeCaption
            //
            lblSizeCaption.Dock = DockStyle.Top;
            lblSizeCaption.BackColor = Color.Transparent;
            lblSizeCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblSizeCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSizeCaption.Size = new Size(100, 22);
            lblSizeCaption.TextAlign = ContentAlignment.BottomLeft;
            lblSizeCaption.Text = "Size";
            lblSizeCaption.Name = "lblSizeCaption";
            lblSizeCaption.TabIndex = 18;
            //
            // pnlFileDescription
            //
            pnlFileDescription.Dock = DockStyle.Fill;
            pnlFileDescription.BackColor = Color.Transparent;
            pnlFileDescription.Margin = new Padding(0, 0, 0, 0);
            pnlFileDescription.Controls.Add(hostFileDescription);
            pnlFileDescription.Controls.Add(lblFileDescCaption);
            pnlFileDescription.Name = "pnlFileDescription";
            pnlFileDescription.TabIndex = 19;
            //
            // hostFileDescription
            //
            hostFileDescription.BackColor = Color.Transparent;
            hostFileDescription.BorderColor = Color.FromArgb(236, 229, 220);
            hostFileDescription.CardColor = Color.FromArgb(250, 247, 242);
            hostFileDescription.Margin = new Padding(4, 4, 4, 4);
            hostFileDescription.Padding = new Padding(14, 10, 10, 10);
            hostFileDescription.Radius = 11;
            hostFileDescription.Shadow = false;
            hostFileDescription.Dock = DockStyle.Fill;
            hostFileDescription.Controls.Add(txtFileDescription);
            hostFileDescription.Name = "hostFileDescription";
            hostFileDescription.TabIndex = 20;
            //
            // txtFileDescription
            //
            txtFileDescription.BackColor = Color.FromArgb(250, 247, 242);
            txtFileDescription.BorderStyle = BorderStyle.None;
            txtFileDescription.Dock = DockStyle.Fill;
            txtFileDescription.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtFileDescription.ForeColor = Color.FromArgb(43, 45, 66);
            txtFileDescription.Multiline = true;
            txtFileDescription.PlaceholderText = "What is in this file?";
            txtFileDescription.Name = "txtFileDescription";
            txtFileDescription.TabIndex = 21;
            //
            // lblFileDescCaption
            //
            lblFileDescCaption.Dock = DockStyle.Top;
            lblFileDescCaption.BackColor = Color.Transparent;
            lblFileDescCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFileDescCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblFileDescCaption.Size = new Size(100, 22);
            lblFileDescCaption.TextAlign = ContentAlignment.BottomLeft;
            lblFileDescCaption.Text = "Description";
            lblFileDescCaption.Name = "lblFileDescCaption";
            lblFileDescCaption.TabIndex = 22;
            //
            // pnlAttachBottomDivider
            //
            pnlAttachBottomDivider.Dock = DockStyle.Fill;
            pnlAttachBottomDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlAttachBottomDivider.Margin = new Padding(0, 0, 0, 0);
            pnlAttachBottomDivider.Size = new Size(100, 1);
            pnlAttachBottomDivider.Name = "pnlAttachBottomDivider";
            pnlAttachBottomDivider.TabIndex = 23;
            //
            // flowDialogButtons
            //
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Margin = new Padding(0, 0, 0, 0);
            flowDialogButtons.WrapContents = false;
            flowDialogButtons.Controls.Add(btnAttachConfirm);
            flowDialogButtons.Controls.Add(btnAttachCancel);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.TabIndex = 24;
            //
            // btnAttachConfirm
            //
            btnAttachConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnAttachConfirm.Size = new Size(150, 44);
            btnAttachConfirm.Text = "Attach file";
            btnAttachConfirm.Margin = new Padding(8, 10, 0, 0);
            btnAttachConfirm.Name = "btnAttachConfirm";
            btnAttachConfirm.TabIndex = 25;
            //
            // btnAttachCancel
            //
            btnAttachCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnAttachCancel.Size = new Size(110, 44);
            btnAttachCancel.Text = "Cancel";
            btnAttachCancel.Variant = ButtonVariant.Ghost;
            btnAttachCancel.Margin = new Padding(8, 10, 0, 0);
            btnAttachCancel.Name = "btnAttachCancel";
            btnAttachCancel.TabIndex = 26;
            //
            // AttachFilesDialog
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            AcceptButton = btnAttachConfirm;
            CancelButton = btnAttachCancel;
            ClientSize = new Size(560, 618);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Attach Files";
            Controls.Add(tblRoot);
            Name = "AttachFilesDialog";
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            tblFile.ResumeLayout(false);
            pnlFileName.ResumeLayout(false);
            tblFormatSize.ResumeLayout(false);
            pnlFileFormat.ResumeLayout(false);
            pnlFileSize.ResumeLayout(false);
            pnlFileDescription.ResumeLayout(false);
            hostFileDescription.ResumeLayout(false);
            flowDialogButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            flowDialogHeader.PerformLayout();
            tblFile.PerformLayout();
            pnlFileName.PerformLayout();
            tblFormatSize.PerformLayout();
            pnlFileFormat.PerformLayout();
            pnlFileSize.PerformLayout();
            pnlFileDescription.PerformLayout();
            hostFileDescription.PerformLayout();
            flowDialogButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtFilePath, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtFilePath, -32);
            errorProvider.SetIconAlignment(txtFileName, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtFileName, -32);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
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
