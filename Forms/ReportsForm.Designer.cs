namespace CharityHub.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvSummary = new DataGridView();
            grpPeriod = new GroupBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnShow = new Button();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).BeginInit();
            grpPeriod.SuspendLayout();
            SuspendLayout();
            //
            // dgvSummary
            //
            dgvSummary.Dock = DockStyle.Fill;
            dgvSummary.Name = "dgvSummary";
            dgvSummary.TabIndex = 0;
            //
            // grpPeriod
            //
            grpPeriod.BackColor = Color.White;
            grpPeriod.Dock = DockStyle.Top;
            grpPeriod.Name = "grpPeriod";
            grpPeriod.Padding = new Padding(8);
            grpPeriod.Size = new Size(1040, 80);
            grpPeriod.TabIndex = 1;
            grpPeriod.TabStop = false;
            grpPeriod.Text = "Період звіту";
            grpPeriod.Controls.Add(lblFrom);
            grpPeriod.Controls.Add(dtpFrom);
            grpPeriod.Controls.Add(lblTo);
            grpPeriod.Controls.Add(dtpTo);
            grpPeriod.Controls.Add(btnShow);
            grpPeriod.Controls.Add(btnExport);
            //
            // lblFrom
            //
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 36);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "З";
            //
            // dtpFrom
            //
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(35, 32);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 25);
            dtpFrom.TabIndex = 0;
            //
            // lblTo
            //
            lblTo.AutoSize = true;
            lblTo.Location = new Point(185, 36);
            lblTo.Name = "lblTo";
            lblTo.Text = "по";
            //
            // dtpTo
            //
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(210, 32);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(140, 25);
            dtpTo.TabIndex = 1;
            //
            // btnShow
            //
            btnShow.BackColor = Color.FromArgb(52, 73, 94);
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.ForeColor = Color.White;
            btnShow.Location = new Point(370, 28);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(180, 34);
            btnShow.TabIndex = 2;
            btnShow.Text = "Показати показники";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            //
            // btnExport
            //
            btnExport.BackColor = Color.FromArgb(22, 160, 133);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(560, 28);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(220, 34);
            btnExport.TabIndex = 3;
            btnExport.Text = "Експортувати в Excel";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.Click += btnExport_Click;
            //
            // ReportsForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReportsForm";
            Padding = new Padding(10);
            Text = "Звіти";
            Controls.Add(dgvSummary);
            Controls.Add(grpPeriod);
            Load += ReportsForm_Load;
            grpPeriod.ResumeLayout(false);
            grpPeriod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSummary;
        private GroupBox grpPeriod;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnShow;
        private Button btnExport;
    }
}
