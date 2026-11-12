namespace Haimen_Hospital_System
{
    partial class RescheduleDialog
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
            tblRoot = new TableLayoutPanel();
            flowDialogHeader = new FlowLayoutPanel();
            lblRescheduleTitle = new Label();
            lblRescheduleSub = new Label();
            availabilityPickerReschedule = new AvailabilityPickerView();
            pnlRescheduleDivider = new Panel();
            flowDialogButtons = new FlowLayoutPanel();
            btnRescheduleConfirm = new ModernButton();
            btnRescheduleCancel = new ModernButton();
            tblRoot.SuspendLayout();
            flowDialogHeader.SuspendLayout();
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
            tblRoot.RowCount = 4;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(availabilityPickerReschedule, 0, 1);
            tblRoot.Controls.Add(pnlRescheduleDivider, 0, 2);
            tblRoot.Controls.Add(flowDialogButtons, 0, 3);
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
            flowDialogHeader.Controls.Add(lblRescheduleTitle);
            flowDialogHeader.Controls.Add(lblRescheduleSub);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.TabIndex = 1;
            //
            // lblRescheduleTitle
            //
            lblRescheduleTitle.AutoSize = true;
            lblRescheduleTitle.BackColor = Color.Transparent;
            lblRescheduleTitle.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblRescheduleTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblRescheduleTitle.Margin = new Padding(-3, 0, 0, 2);
            lblRescheduleTitle.Text = "Reschedule appointment";
            lblRescheduleTitle.Name = "lblRescheduleTitle";
            lblRescheduleTitle.TabIndex = 2;
            //
            // lblRescheduleSub
            //
            lblRescheduleSub.AutoSize = true;
            lblRescheduleSub.BackColor = Color.Transparent;
            lblRescheduleSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblRescheduleSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblRescheduleSub.Margin = new Padding(0, 0, 0, 0);
            lblRescheduleSub.Text = "Pick a new day and time that suits you.";
            lblRescheduleSub.Name = "lblRescheduleSub";
            lblRescheduleSub.TabIndex = 3;
            //
            // availabilityPickerReschedule
            //
            availabilityPickerReschedule.Dock = DockStyle.Fill;
            availabilityPickerReschedule.Margin = new Padding(0, 12, 0, 0);
            availabilityPickerReschedule.Size = new Size(480, 330);
            availabilityPickerReschedule.Name = "availabilityPickerReschedule";
            availabilityPickerReschedule.TabIndex = 4;
            //
            // pnlRescheduleDivider
            //
            pnlRescheduleDivider.Dock = DockStyle.Fill;
            pnlRescheduleDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlRescheduleDivider.Margin = new Padding(0, 0, 0, 0);
            pnlRescheduleDivider.Size = new Size(100, 1);
            pnlRescheduleDivider.Name = "pnlRescheduleDivider";
            pnlRescheduleDivider.TabIndex = 5;
            //
            // flowDialogButtons
            //
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Margin = new Padding(0, 0, 0, 0);
            flowDialogButtons.WrapContents = false;
            flowDialogButtons.Controls.Add(btnRescheduleConfirm);
            flowDialogButtons.Controls.Add(btnRescheduleCancel);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.TabIndex = 6;
            //
            // btnRescheduleConfirm
            //
            btnRescheduleConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRescheduleConfirm.Size = new Size(150, 44);
            btnRescheduleConfirm.Text = "Reschedule";
            btnRescheduleConfirm.Margin = new Padding(8, 10, 0, 0);
            btnRescheduleConfirm.Name = "btnRescheduleConfirm";
            btnRescheduleConfirm.TabIndex = 7;
            //
            // btnRescheduleCancel
            //
            btnRescheduleCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRescheduleCancel.Size = new Size(110, 44);
            btnRescheduleCancel.Text = "Cancel";
            btnRescheduleCancel.Variant = ButtonVariant.Ghost;
            btnRescheduleCancel.Margin = new Padding(8, 10, 0, 0);
            btnRescheduleCancel.Name = "btnRescheduleCancel";
            btnRescheduleCancel.TabIndex = 8;
            //
            // RescheduleDialog
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            AcceptButton = btnRescheduleConfirm;
            CancelButton = btnRescheduleCancel;
            ClientSize = new Size(544, 568);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reschedule Your Appointment";
            Controls.Add(tblRoot);
            Name = "RescheduleDialog";
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            flowDialogButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            flowDialogHeader.PerformLayout();
            flowDialogButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private FlowLayoutPanel flowDialogHeader;
        private Label lblRescheduleTitle;
        private Label lblRescheduleSub;
        private AvailabilityPickerView availabilityPickerReschedule;
        private Panel pnlRescheduleDivider;
        private FlowLayoutPanel flowDialogButtons;
        private ModernButton btnRescheduleConfirm;
        private ModernButton btnRescheduleCancel;
    }
}
