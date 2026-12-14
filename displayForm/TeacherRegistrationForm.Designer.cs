using System.Drawing;
using System.Windows.Forms;

namespace TutorApp.Form
{
    partial class TeacherRegistrationForm
    {
        /// <summary>
        /// Required designer variable
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false</param>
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
        /// the contents of this method with the code editor
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TeacherRegistrationForm));
            lblTitle = new Label();
            grpBasicData = new GroupBox();
            lblFullName = new Label();
            txtTeacherFullName = new TextBox();
            lblEmail = new Label();
            txtTeacherEmail = new TextBox();
            lblPassword = new Label();
            txtTeacherPassword = new TextBox();
            grpVerification = new GroupBox();
            lblEducation = new Label();
            txtEducation = new TextBox();
            lblSpecialty = new Label();
            txtSpecialty = new TextBox();
            lblGraduationYear = new Label();
            txtGraduationYear = new TextBox();
            lblExperienceYears = new Label();
            txtExperienceYears = new TextBox();
            lblBio = new Label();
            txtBio = new TextBox();
            lblSubjects = new Label();
            chkSubjects = new CheckedListBox();
            btnRegisterTeacher = new Button();
            btnBackToLogin = new Button();
            grpBasicData.SuspendLayout();
            grpVerification.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(560, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Регистрация репетитора";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpBasicData
            // 
            grpBasicData.Controls.Add(lblFullName);
            grpBasicData.Controls.Add(txtTeacherFullName);
            grpBasicData.Controls.Add(lblEmail);
            grpBasicData.Controls.Add(txtTeacherEmail);
            grpBasicData.Controls.Add(lblPassword);
            grpBasicData.Controls.Add(txtTeacherPassword);
            grpBasicData.Location = new Point(20, 50);
            grpBasicData.Name = "grpBasicData";
            grpBasicData.Size = new Size(560, 130);
            grpBasicData.TabIndex = 0;
            grpBasicData.TabStop = false;
            grpBasicData.Text = "Основные данные";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(15, 30);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(45, 20);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "ФИО:";
            // 
            // txtTeacherFullName
            // 
            txtTeacherFullName.Location = new Point(150, 27);
            txtTeacherFullName.Name = "txtTeacherFullName";
            txtTeacherFullName.Size = new Size(390, 27);
            txtTeacherFullName.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 65);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // txtTeacherEmail
            // 
            txtTeacherEmail.Location = new Point(150, 62);
            txtTeacherEmail.Name = "txtTeacherEmail";
            txtTeacherEmail.Size = new Size(390, 27);
            txtTeacherEmail.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(15, 100);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Пароль:";
            // 
            // txtTeacherPassword
            // 
            txtTeacherPassword.Location = new Point(150, 97);
            txtTeacherPassword.Name = "txtTeacherPassword";
            txtTeacherPassword.PasswordChar = '*';
            txtTeacherPassword.Size = new Size(390, 27);
            txtTeacherPassword.TabIndex = 3;
            // 
            // grpVerification
            // 
            grpVerification.Controls.Add(lblEducation);
            grpVerification.Controls.Add(txtEducation);
            grpVerification.Controls.Add(lblSpecialty);
            grpVerification.Controls.Add(txtSpecialty);
            grpVerification.Controls.Add(lblGraduationYear);
            grpVerification.Controls.Add(txtGraduationYear);
            grpVerification.Controls.Add(lblExperienceYears);
            grpVerification.Controls.Add(txtExperienceYears);
            grpVerification.Controls.Add(lblBio);
            grpVerification.Controls.Add(txtBio);
            grpVerification.Controls.Add(lblSubjects);
            grpVerification.Controls.Add(chkSubjects);
            grpVerification.Location = new Point(20, 190);
            grpVerification.Name = "grpVerification";
            grpVerification.Size = new Size(560, 340);
            grpVerification.TabIndex = 1;
            grpVerification.TabStop = false;
            grpVerification.Text = "Блок верификации";
            // 
            // lblEducation
            // 
            lblEducation.AutoSize = true;
            lblEducation.Location = new Point(15, 25);
            lblEducation.Name = "lblEducation";
            lblEducation.Size = new Size(107, 20);
            lblEducation.TabIndex = 0;
            lblEducation.Text = "Образование:";
            // 
            // txtEducation
            // 
            txtEducation.Location = new Point(150, 22);
            txtEducation.Name = "txtEducation";
            txtEducation.PlaceholderText = "Например: Высшее, МГУ";
            txtEducation.Size = new Size(390, 27);
            txtEducation.TabIndex = 4;
            // 
            // lblSpecialty
            // 
            lblSpecialty.AutoSize = true;
            lblSpecialty.Location = new Point(15, 60);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Size = new Size(119, 20);
            lblSpecialty.TabIndex = 5;
            lblSpecialty.Text = "Специальность:";
            // 
            // txtSpecialty
            // 
            txtSpecialty.Location = new Point(150, 57);
            txtSpecialty.Name = "txtSpecialty";
            txtSpecialty.Size = new Size(390, 27);
            txtSpecialty.TabIndex = 5;
            // 
            // lblGraduationYear
            // 
            lblGraduationYear.AutoSize = true;
            lblGraduationYear.Location = new Point(15, 95);
            lblGraduationYear.Name = "lblGraduationYear";
            lblGraduationYear.Size = new Size(116, 20);
            lblGraduationYear.TabIndex = 6;
            lblGraduationYear.Text = "Год окончания:";
            // 
            // txtGraduationYear
            // 
            txtGraduationYear.Location = new Point(150, 92);
            txtGraduationYear.Name = "txtGraduationYear";
            txtGraduationYear.PlaceholderText = "2020";
            txtGraduationYear.Size = new Size(100, 27);
            txtGraduationYear.TabIndex = 6;
            // 
            // lblExperienceYears
            // 
            lblExperienceYears.AutoSize = true;
            lblExperienceYears.Location = new Point(270, 95);
            lblExperienceYears.Name = "lblExperienceYears";
            lblExperienceYears.Size = new Size(82, 20);
            lblExperienceYears.TabIndex = 7;
            lblExperienceYears.Text = "Стаж (лет):";
            // 
            // txtExperienceYears
            // 
            txtExperienceYears.Location = new Point(360, 92);
            txtExperienceYears.Name = "txtExperienceYears";
            txtExperienceYears.Size = new Size(100, 27);
            txtExperienceYears.TabIndex = 7;
            // 
            // lblBio
            // 
            lblBio.AutoSize = true;
            lblBio.Location = new Point(15, 130);
            lblBio.Name = "lblBio";
            lblBio.Size = new Size(59, 20);
            lblBio.TabIndex = 8;
            lblBio.Text = "О себе:";
            // 
            // txtBio
            // 
            txtBio.Location = new Point(150, 127);
            txtBio.Multiline = true;
            txtBio.Name = "txtBio";
            txtBio.Size = new Size(390, 60);
            txtBio.TabIndex = 8;
            // 
            // lblSubjects
            // 
            lblSubjects.AutoSize = true;
            lblSubjects.Location = new Point(15, 200);
            lblSubjects.Name = "lblSubjects";
            lblSubjects.Size = new Size(84, 20);
            lblSubjects.TabIndex = 9;
            lblSubjects.Text = "Предметы:";
            // 
            // chkSubjects
            // 
            chkSubjects.CheckOnClick = true;
            chkSubjects.Location = new Point(150, 197);
            chkSubjects.Name = "chkSubjects";
            chkSubjects.Size = new Size(390, 114);
            chkSubjects.TabIndex = 9;
            // 
            // btnRegisterTeacher
            // 
            btnRegisterTeacher.BackColor = Color.FromArgb(76, 175, 80);
            btnRegisterTeacher.FlatStyle = FlatStyle.Flat;
            btnRegisterTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegisterTeacher.ForeColor = Color.White;
            btnRegisterTeacher.Location = new Point(20, 545);
            btnRegisterTeacher.Name = "btnRegisterTeacher";
            btnRegisterTeacher.Size = new Size(270, 40);
            btnRegisterTeacher.TabIndex = 12;
            btnRegisterTeacher.Text = "Отправить заявку";
            btnRegisterTeacher.UseVisualStyleBackColor = false;
            btnRegisterTeacher.Click += btnRegisterTeacher_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.Location = new Point(310, 545);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(270, 40);
            btnBackToLogin.TabIndex = 13;
            btnBackToLogin.Text = "Назад";
            btnBackToLogin.UseVisualStyleBackColor = true;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // TeacherRegistrationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(600, 610);
            Controls.Add(lblTitle);
            Controls.Add(grpBasicData);
            Controls.Add(grpVerification);
            Controls.Add(btnRegisterTeacher);
            Controls.Add(btnBackToLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(600, 610);
            Name = "TeacherRegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            grpBasicData.ResumeLayout(false);
            grpBasicData.PerformLayout();
            grpVerification.ResumeLayout(false);
            grpVerification.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpBasicData;
        private Label lblFullName;
        private TextBox txtTeacherFullName;
        private Label lblEmail;
        private TextBox txtTeacherEmail;
        private Label lblPassword;
        private TextBox txtTeacherPassword;
        private GroupBox grpVerification;
        private Label lblEducation;
        private TextBox txtEducation;
        private Label lblSpecialty;
        private TextBox txtSpecialty;
        private Label lblGraduationYear;
        private TextBox txtGraduationYear;
        private Label lblExperienceYears;
        private TextBox txtExperienceYears;
        private Label lblBio;
        private TextBox txtBio;
        private Label lblSubjects;
        private CheckedListBox chkSubjects;
        private Button btnSelectDiploma;
        private Button btnRegisterTeacher;
        private Button btnBackToLogin;
    }
}