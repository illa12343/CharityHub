namespace CharityHub.Forms
{
    partial class VolunteersForm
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
            tabMain = new TabControl();
            tabVolunteers = new TabPage();
            tabProjects = new TabPage();
            tabHours = new TabPage();
            dgvVolunteers = new DataGridView();
            grpVolunteer = new GroupBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblSkills = new Label();
            txtSkills = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblTotalHours = new Label();
            btnNewVolunteer = new Button();
            btnSaveVolunteer = new Button();
            btnDeleteVolunteer = new Button();
            pnlVolunteerTop = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvProjects = new DataGridView();
            grpProject = new GroupBox();
            lblProjectName = new Label();
            txtProjectName = new TextBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblProjectStatus = new Label();
            cmbProjectStatus = new ComboBox();
            lblProjectDescription = new Label();
            txtProjectDescription = new TextBox();
            btnNewProject = new Button();
            btnSaveProject = new Button();
            btnDeleteProject = new Button();
            dgvHours = new DataGridView();
            pnlHoursBottom = new Panel();
            btnDeleteHours = new Button();
            grpTotals = new GroupBox();
            dgvTotals = new DataGridView();
            grpAddHours = new GroupBox();
            lblHoursVolunteer = new Label();
            cmbHoursVolunteer = new ComboBox();
            lblHoursProject = new Label();
            cmbHoursProject = new ComboBox();
            lblWorkDate = new Label();
            dtpWorkDate = new DateTimePicker();
            lblHours = new Label();
            nudHours = new NumericUpDown();
            lblWorkDescription = new Label();
            txtWorkDescription = new TextBox();
            btnAddHours = new Button();
            tabMain.SuspendLayout();
            tabVolunteers.SuspendLayout();
            tabProjects.SuspendLayout();
            tabHours.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVolunteers).BeginInit();
            grpVolunteer.SuspendLayout();
            pnlVolunteerTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).BeginInit();
            grpProject.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHours).BeginInit();
            pnlHoursBottom.SuspendLayout();
            grpTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTotals).BeginInit();
            grpAddHours.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHours).BeginInit();
            SuspendLayout();
            //
            // tabMain
            //
            tabMain.Dock = DockStyle.Fill;
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.TabIndex = 0;
            tabMain.Controls.Add(tabVolunteers);
            tabMain.Controls.Add(tabProjects);
            tabMain.Controls.Add(tabHours);
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            //
            // tabVolunteers
            //
            tabVolunteers.Name = "tabVolunteers";
            tabVolunteers.Padding = new Padding(6);
            tabVolunteers.Text = "Волонтери";
            tabVolunteers.UseVisualStyleBackColor = true;
            tabVolunteers.Controls.Add(dgvVolunteers);
            tabVolunteers.Controls.Add(grpVolunteer);
            tabVolunteers.Controls.Add(pnlVolunteerTop);
            //
            // tabProjects
            //
            tabProjects.Name = "tabProjects";
            tabProjects.Padding = new Padding(6);
            tabProjects.Text = "Проєкти та рейси";
            tabProjects.UseVisualStyleBackColor = true;
            tabProjects.Controls.Add(dgvProjects);
            tabProjects.Controls.Add(grpProject);
            //
            // tabHours
            //
            tabHours.Name = "tabHours";
            tabHours.Padding = new Padding(6);
            tabHours.Text = "Облік годин";
            tabHours.UseVisualStyleBackColor = true;
            tabHours.Controls.Add(dgvHours);
            tabHours.Controls.Add(pnlHoursBottom);
            tabHours.Controls.Add(grpTotals);
            tabHours.Controls.Add(grpAddHours);
            //
            // dgvVolunteers
            //
            dgvVolunteers.Dock = DockStyle.Fill;
            dgvVolunteers.Name = "dgvVolunteers";
            dgvVolunteers.TabIndex = 0;
            dgvVolunteers.SelectionChanged += dgvVolunteers_SelectionChanged;
            //
            // grpVolunteer
            //
            grpVolunteer.BackColor = Color.White;
            grpVolunteer.Dock = DockStyle.Right;
            grpVolunteer.Name = "grpVolunteer";
            grpVolunteer.Padding = new Padding(8);
            grpVolunteer.Size = new Size(340, 560);
            grpVolunteer.TabIndex = 1;
            grpVolunteer.TabStop = false;
            grpVolunteer.Text = "Картка волонтера";
            grpVolunteer.Controls.Add(lblLastName);
            grpVolunteer.Controls.Add(txtLastName);
            grpVolunteer.Controls.Add(lblFirstName);
            grpVolunteer.Controls.Add(txtFirstName);
            grpVolunteer.Controls.Add(lblMiddleName);
            grpVolunteer.Controls.Add(txtMiddleName);
            grpVolunteer.Controls.Add(lblPhone);
            grpVolunteer.Controls.Add(txtPhone);
            grpVolunteer.Controls.Add(lblEmail);
            grpVolunteer.Controls.Add(txtEmail);
            grpVolunteer.Controls.Add(lblSkills);
            grpVolunteer.Controls.Add(txtSkills);
            grpVolunteer.Controls.Add(lblStatus);
            grpVolunteer.Controls.Add(cmbStatus);
            grpVolunteer.Controls.Add(lblTotalHours);
            grpVolunteer.Controls.Add(btnNewVolunteer);
            grpVolunteer.Controls.Add(btnSaveVolunteer);
            grpVolunteer.Controls.Add(btnDeleteVolunteer);
            //
            // lblLastName
            //
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(15, 25);
            lblLastName.Name = "lblLastName";
            lblLastName.Text = "Прізвище *";
            //
            // txtLastName
            //
            txtLastName.Location = new Point(15, 45);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(300, 25);
            txtLastName.TabIndex = 0;
            //
            // lblFirstName
            //
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(15, 75);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Text = "Ім'я *";
            //
            // txtFirstName
            //
            txtFirstName.Location = new Point(15, 95);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(300, 25);
            txtFirstName.TabIndex = 1;
            //
            // lblMiddleName
            //
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new Point(15, 125);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Text = "По батькові";
            //
            // txtMiddleName
            //
            txtMiddleName.Location = new Point(15, 145);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(300, 25);
            txtMiddleName.TabIndex = 2;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(15, 175);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Телефон";
            //
            // txtPhone
            //
            txtPhone.Location = new Point(15, 195);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(145, 25);
            txtPhone.TabIndex = 3;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(170, 175);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(170, 195);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(145, 25);
            txtEmail.TabIndex = 4;
            //
            // lblSkills
            //
            lblSkills.AutoSize = true;
            lblSkills.Location = new Point(15, 225);
            lblSkills.Name = "lblSkills";
            lblSkills.Text = "Навички";
            //
            // txtSkills
            //
            txtSkills.Location = new Point(15, 245);
            txtSkills.Name = "txtSkills";
            txtSkills.Size = new Size(300, 25);
            txtSkills.TabIndex = 5;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 275);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Статус";
            //
            // cmbStatus
            //
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Активний", "Резерв", "Неактивний" });
            cmbStatus.Location = new Point(15, 295);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(145, 25);
            cmbStatus.TabIndex = 6;
            //
            // lblTotalHours
            //
            lblTotalHours.Location = new Point(15, 335);
            lblTotalHours.Name = "lblTotalHours";
            lblTotalHours.Size = new Size(300, 25);
            lblTotalHours.Text = "Усього відпрацьовано: 0 год";
            lblTotalHours.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalHours.ForeColor = Color.FromArgb(22, 160, 133);
            //
            // btnNewVolunteer
            //
            btnNewVolunteer.BackColor = Color.White;
            btnNewVolunteer.FlatStyle = FlatStyle.Flat;
            btnNewVolunteer.Location = new Point(15, 370);
            btnNewVolunteer.Name = "btnNewVolunteer";
            btnNewVolunteer.Size = new Size(95, 34);
            btnNewVolunteer.TabIndex = 7;
            btnNewVolunteer.Text = "Новий";
            btnNewVolunteer.UseVisualStyleBackColor = false;
            btnNewVolunteer.Click += btnNewVolunteer_Click;
            //
            // btnSaveVolunteer
            //
            btnSaveVolunteer.BackColor = Color.FromArgb(22, 160, 133);
            btnSaveVolunteer.FlatStyle = FlatStyle.Flat;
            btnSaveVolunteer.ForeColor = Color.White;
            btnSaveVolunteer.Location = new Point(115, 370);
            btnSaveVolunteer.Name = "btnSaveVolunteer";
            btnSaveVolunteer.Size = new Size(100, 34);
            btnSaveVolunteer.TabIndex = 8;
            btnSaveVolunteer.Text = "Зберегти";
            btnSaveVolunteer.UseVisualStyleBackColor = false;
            btnSaveVolunteer.Click += btnSaveVolunteer_Click;
            //
            // btnDeleteVolunteer
            //
            btnDeleteVolunteer.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteVolunteer.FlatStyle = FlatStyle.Flat;
            btnDeleteVolunteer.ForeColor = Color.White;
            btnDeleteVolunteer.Location = new Point(220, 370);
            btnDeleteVolunteer.Name = "btnDeleteVolunteer";
            btnDeleteVolunteer.Size = new Size(95, 34);
            btnDeleteVolunteer.TabIndex = 9;
            btnDeleteVolunteer.Text = "Видалити";
            btnDeleteVolunteer.UseVisualStyleBackColor = false;
            btnDeleteVolunteer.Click += btnDeleteVolunteer_Click;
            //
            // pnlVolunteerTop
            //
            pnlVolunteerTop.Dock = DockStyle.Top;
            pnlVolunteerTop.Name = "pnlVolunteerTop";
            pnlVolunteerTop.Size = new Size(1020, 40);
            pnlVolunteerTop.TabIndex = 2;
            pnlVolunteerTop.Controls.Add(txtSearch);
            pnlVolunteerTop.Controls.Add(btnSearch);
            //
            // txtSearch
            //
            txtSearch.Location = new Point(0, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 25);
            txtSearch.TabIndex = 0;
            txtSearch.PlaceholderText = "ПІБ, телефон або навички";
            //
            // btnSearch
            //
            btnSearch.BackColor = Color.FromArgb(22, 160, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(260, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Знайти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            //
            // dgvProjects
            //
            dgvProjects.Dock = DockStyle.Fill;
            dgvProjects.Name = "dgvProjects";
            dgvProjects.TabIndex = 0;
            dgvProjects.SelectionChanged += dgvProjects_SelectionChanged;
            //
            // grpProject
            //
            grpProject.BackColor = Color.White;
            grpProject.Dock = DockStyle.Right;
            grpProject.Name = "grpProject";
            grpProject.Padding = new Padding(8);
            grpProject.Size = new Size(340, 560);
            grpProject.TabIndex = 1;
            grpProject.TabStop = false;
            grpProject.Text = "Проєкт / волонтерський рейс";
            grpProject.Controls.Add(lblProjectName);
            grpProject.Controls.Add(txtProjectName);
            grpProject.Controls.Add(lblLocation);
            grpProject.Controls.Add(txtLocation);
            grpProject.Controls.Add(lblStart);
            grpProject.Controls.Add(dtpStart);
            grpProject.Controls.Add(lblProjectStatus);
            grpProject.Controls.Add(cmbProjectStatus);
            grpProject.Controls.Add(lblProjectDescription);
            grpProject.Controls.Add(txtProjectDescription);
            grpProject.Controls.Add(btnNewProject);
            grpProject.Controls.Add(btnSaveProject);
            grpProject.Controls.Add(btnDeleteProject);
            //
            // lblProjectName
            //
            lblProjectName.AutoSize = true;
            lblProjectName.Location = new Point(15, 25);
            lblProjectName.Name = "lblProjectName";
            lblProjectName.Text = "Назва *";
            //
            // txtProjectName
            //
            txtProjectName.Location = new Point(15, 45);
            txtProjectName.Name = "txtProjectName";
            txtProjectName.Size = new Size(300, 25);
            txtProjectName.TabIndex = 0;
            //
            // lblLocation
            //
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(15, 75);
            lblLocation.Name = "lblLocation";
            lblLocation.Text = "Місце проведення";
            //
            // txtLocation
            //
            txtLocation.Location = new Point(15, 95);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(300, 25);
            txtLocation.TabIndex = 1;
            //
            // lblStart
            //
            lblStart.AutoSize = true;
            lblStart.Location = new Point(15, 125);
            lblStart.Name = "lblStart";
            lblStart.Text = "Дата початку";
            //
            // dtpStart
            //
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.Location = new Point(15, 145);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(145, 25);
            dtpStart.TabIndex = 2;
            //
            // lblProjectStatus
            //
            lblProjectStatus.AutoSize = true;
            lblProjectStatus.Location = new Point(170, 125);
            lblProjectStatus.Name = "lblProjectStatus";
            lblProjectStatus.Text = "Статус";
            //
            // cmbProjectStatus
            //
            cmbProjectStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProjectStatus.Items.AddRange(new object[] { "Запланований", "Активний", "Завершений" });
            cmbProjectStatus.Location = new Point(170, 145);
            cmbProjectStatus.Name = "cmbProjectStatus";
            cmbProjectStatus.Size = new Size(145, 25);
            cmbProjectStatus.TabIndex = 3;
            //
            // lblProjectDescription
            //
            lblProjectDescription.AutoSize = true;
            lblProjectDescription.Location = new Point(15, 175);
            lblProjectDescription.Name = "lblProjectDescription";
            lblProjectDescription.Text = "Опис";
            //
            // txtProjectDescription
            //
            txtProjectDescription.Location = new Point(15, 195);
            txtProjectDescription.Multiline = true;
            txtProjectDescription.Name = "txtProjectDescription";
            txtProjectDescription.Size = new Size(300, 60);
            txtProjectDescription.TabIndex = 4;
            //
            // btnNewProject
            //
            btnNewProject.BackColor = Color.White;
            btnNewProject.FlatStyle = FlatStyle.Flat;
            btnNewProject.Location = new Point(15, 270);
            btnNewProject.Name = "btnNewProject";
            btnNewProject.Size = new Size(95, 34);
            btnNewProject.TabIndex = 5;
            btnNewProject.Text = "Новий";
            btnNewProject.UseVisualStyleBackColor = false;
            btnNewProject.Click += btnNewProject_Click;
            //
            // btnSaveProject
            //
            btnSaveProject.BackColor = Color.FromArgb(22, 160, 133);
            btnSaveProject.FlatStyle = FlatStyle.Flat;
            btnSaveProject.ForeColor = Color.White;
            btnSaveProject.Location = new Point(115, 270);
            btnSaveProject.Name = "btnSaveProject";
            btnSaveProject.Size = new Size(100, 34);
            btnSaveProject.TabIndex = 6;
            btnSaveProject.Text = "Зберегти";
            btnSaveProject.UseVisualStyleBackColor = false;
            btnSaveProject.Click += btnSaveProject_Click;
            //
            // btnDeleteProject
            //
            btnDeleteProject.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteProject.FlatStyle = FlatStyle.Flat;
            btnDeleteProject.ForeColor = Color.White;
            btnDeleteProject.Location = new Point(220, 270);
            btnDeleteProject.Name = "btnDeleteProject";
            btnDeleteProject.Size = new Size(95, 34);
            btnDeleteProject.TabIndex = 7;
            btnDeleteProject.Text = "Видалити";
            btnDeleteProject.UseVisualStyleBackColor = false;
            btnDeleteProject.Click += btnDeleteProject_Click;
            //
            // dgvHours
            //
            dgvHours.Dock = DockStyle.Fill;
            dgvHours.Name = "dgvHours";
            dgvHours.TabIndex = 0;
            //
            // pnlHoursBottom
            //
            pnlHoursBottom.Dock = DockStyle.Bottom;
            pnlHoursBottom.Name = "pnlHoursBottom";
            pnlHoursBottom.Size = new Size(1020, 44);
            pnlHoursBottom.TabIndex = 1;
            pnlHoursBottom.Controls.Add(btnDeleteHours);
            //
            // btnDeleteHours
            //
            btnDeleteHours.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteHours.FlatStyle = FlatStyle.Flat;
            btnDeleteHours.ForeColor = Color.White;
            btnDeleteHours.Location = new Point(0, 6);
            btnDeleteHours.Name = "btnDeleteHours";
            btnDeleteHours.Size = new Size(200, 32);
            btnDeleteHours.TabIndex = 0;
            btnDeleteHours.Text = "Видалити вибраний запис";
            btnDeleteHours.UseVisualStyleBackColor = false;
            btnDeleteHours.Click += btnDeleteHours_Click;
            //
            // grpTotals
            //
            grpTotals.BackColor = Color.White;
            grpTotals.Dock = DockStyle.Right;
            grpTotals.Name = "grpTotals";
            grpTotals.Padding = new Padding(8);
            grpTotals.Size = new Size(340, 400);
            grpTotals.TabIndex = 2;
            grpTotals.TabStop = false;
            grpTotals.Text = "Загальна кількість годин кожного волонтера";
            grpTotals.Controls.Add(dgvTotals);
            //
            // dgvTotals
            //
            dgvTotals.Dock = DockStyle.Fill;
            dgvTotals.Name = "dgvTotals";
            dgvTotals.TabIndex = 0;
            //
            // grpAddHours
            //
            grpAddHours.BackColor = Color.White;
            grpAddHours.Dock = DockStyle.Top;
            grpAddHours.Name = "grpAddHours";
            grpAddHours.Padding = new Padding(8);
            grpAddHours.Size = new Size(1020, 80);
            grpAddHours.TabIndex = 3;
            grpAddHours.TabStop = false;
            grpAddHours.Text = "Додати відпрацьовані години";
            grpAddHours.Controls.Add(lblHoursVolunteer);
            grpAddHours.Controls.Add(cmbHoursVolunteer);
            grpAddHours.Controls.Add(lblHoursProject);
            grpAddHours.Controls.Add(cmbHoursProject);
            grpAddHours.Controls.Add(lblWorkDate);
            grpAddHours.Controls.Add(dtpWorkDate);
            grpAddHours.Controls.Add(lblHours);
            grpAddHours.Controls.Add(nudHours);
            grpAddHours.Controls.Add(lblWorkDescription);
            grpAddHours.Controls.Add(txtWorkDescription);
            grpAddHours.Controls.Add(btnAddHours);
            //
            // lblHoursVolunteer
            //
            lblHoursVolunteer.AutoSize = true;
            lblHoursVolunteer.Location = new Point(10, 20);
            lblHoursVolunteer.Name = "lblHoursVolunteer";
            lblHoursVolunteer.Text = "Волонтер *";
            //
            // cmbHoursVolunteer
            //
            cmbHoursVolunteer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHoursVolunteer.Location = new Point(10, 40);
            cmbHoursVolunteer.Name = "cmbHoursVolunteer";
            cmbHoursVolunteer.Size = new Size(210, 25);
            cmbHoursVolunteer.TabIndex = 0;
            //
            // lblHoursProject
            //
            lblHoursProject.AutoSize = true;
            lblHoursProject.Location = new Point(230, 20);
            lblHoursProject.Name = "lblHoursProject";
            lblHoursProject.Text = "Проєкт *";
            //
            // cmbHoursProject
            //
            cmbHoursProject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHoursProject.Location = new Point(230, 40);
            cmbHoursProject.Name = "cmbHoursProject";
            cmbHoursProject.Size = new Size(230, 25);
            cmbHoursProject.TabIndex = 1;
            //
            // lblWorkDate
            //
            lblWorkDate.AutoSize = true;
            lblWorkDate.Location = new Point(470, 20);
            lblWorkDate.Name = "lblWorkDate";
            lblWorkDate.Text = "Дата";
            //
            // dtpWorkDate
            //
            dtpWorkDate.Format = DateTimePickerFormat.Short;
            dtpWorkDate.Location = new Point(470, 40);
            dtpWorkDate.Name = "dtpWorkDate";
            dtpWorkDate.Size = new Size(120, 25);
            dtpWorkDate.TabIndex = 2;
            //
            // lblHours
            //
            lblHours.AutoSize = true;
            lblHours.Location = new Point(600, 20);
            lblHours.Name = "lblHours";
            lblHours.Text = "Годин";
            //
            // nudHours
            //
            nudHours.DecimalPlaces = 1;
            nudHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudHours.Location = new Point(600, 40);
            nudHours.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            nudHours.Name = "nudHours";
            nudHours.Size = new Size(65, 25);
            nudHours.TabIndex = 3;
            nudHours.Value = new decimal(new int[] { 4, 0, 0, 0 });
            //
            // lblWorkDescription
            //
            lblWorkDescription.AutoSize = true;
            lblWorkDescription.Location = new Point(675, 20);
            lblWorkDescription.Name = "lblWorkDescription";
            lblWorkDescription.Text = "Опис виконаної роботи *";
            //
            // txtWorkDescription
            //
            txtWorkDescription.Location = new Point(675, 40);
            txtWorkDescription.Name = "txtWorkDescription";
            txtWorkDescription.Size = new Size(210, 25);
            txtWorkDescription.TabIndex = 4;
            //
            // btnAddHours
            //
            btnAddHours.BackColor = Color.FromArgb(22, 160, 133);
            btnAddHours.FlatStyle = FlatStyle.Flat;
            btnAddHours.ForeColor = Color.White;
            btnAddHours.Location = new Point(895, 37);
            btnAddHours.Name = "btnAddHours";
            btnAddHours.Size = new Size(110, 32);
            btnAddHours.TabIndex = 5;
            btnAddHours.Text = "Додати";
            btnAddHours.UseVisualStyleBackColor = false;
            btnAddHours.Click += btnAddHours_Click;
            //
            // VolunteersForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "VolunteersForm";
            Padding = new Padding(10);
            Text = "Волонтери";
            Controls.Add(tabMain);
            Load += VolunteersForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudHours).EndInit();
            grpAddHours.ResumeLayout(false);
            grpAddHours.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTotals).EndInit();
            grpTotals.ResumeLayout(false);
            grpTotals.PerformLayout();
            pnlHoursBottom.ResumeLayout(false);
            pnlHoursBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHours).EndInit();
            grpProject.ResumeLayout(false);
            grpProject.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).EndInit();
            pnlVolunteerTop.ResumeLayout(false);
            pnlVolunteerTop.PerformLayout();
            grpVolunteer.ResumeLayout(false);
            grpVolunteer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVolunteers).EndInit();
            tabHours.ResumeLayout(false);
            tabHours.PerformLayout();
            tabProjects.ResumeLayout(false);
            tabProjects.PerformLayout();
            tabVolunteers.ResumeLayout(false);
            tabVolunteers.PerformLayout();
            tabMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabVolunteers;
        private TabPage tabProjects;
        private TabPage tabHours;
        private DataGridView dgvVolunteers;
        private GroupBox grpVolunteer;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblMiddleName;
        private TextBox txtMiddleName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblSkills;
        private TextBox txtSkills;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblTotalHours;
        private Button btnNewVolunteer;
        private Button btnSaveVolunteer;
        private Button btnDeleteVolunteer;
        private Panel pnlVolunteerTop;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvProjects;
        private GroupBox grpProject;
        private Label lblProjectName;
        private TextBox txtProjectName;
        private Label lblLocation;
        private TextBox txtLocation;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblProjectStatus;
        private ComboBox cmbProjectStatus;
        private Label lblProjectDescription;
        private TextBox txtProjectDescription;
        private Button btnNewProject;
        private Button btnSaveProject;
        private Button btnDeleteProject;
        private DataGridView dgvHours;
        private Panel pnlHoursBottom;
        private Button btnDeleteHours;
        private GroupBox grpTotals;
        private DataGridView dgvTotals;
        private GroupBox grpAddHours;
        private Label lblHoursVolunteer;
        private ComboBox cmbHoursVolunteer;
        private Label lblHoursProject;
        private ComboBox cmbHoursProject;
        private Label lblWorkDate;
        private DateTimePicker dtpWorkDate;
        private Label lblHours;
        private NumericUpDown nudHours;
        private Label lblWorkDescription;
        private TextBox txtWorkDescription;
        private Button btnAddHours;
    }
}
