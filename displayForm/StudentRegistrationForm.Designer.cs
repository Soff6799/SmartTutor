using System.Drawing;
using System.Windows.Forms;

namespace TutorApp.Form
{
    partial class StudentRegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentRegistrationForm));
            lblTitle = new Label();
            lblFullName = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblGrade = new Label();
            lblGoal = new Label();
            txtStudentFullName = new TextBox();
            txtStudentEmail = new TextBox();
            txtStudentPassword = new TextBox();
            txtGrade = new TextBox();
            txtGoal = new TextBox();
            btnRegisterStudent = new Button();
            btnBackToLogin = new Button();
            grpStudentData = new GroupBox();
            grpStudentData.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Регистрация ученика";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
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
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 70);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(15, 110);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Пароль:";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(15, 150);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(122, 20);
            lblGrade.TabIndex = 4;
            lblGrade.Text = "Класс обучения:";
            // 
            // lblGoal
            // 
            lblGoal.AutoSize = true;
            lblGoal.Location = new Point(15, 190);
            lblGoal.Name = "lblGoal";
            lblGoal.Size = new Size(118, 20);
            lblGoal.TabIndex = 5;
            lblGoal.Text = "Цель обучения:";
            // 
            // txtStudentFullName
            // 
            txtStudentFullName.Location = new Point(150, 27);
            txtStudentFullName.Name = "txtStudentFullName";
            txtStudentFullName.Size = new Size(290, 27);
            txtStudentFullName.TabIndex = 1;
            // 
            // txtStudentEmail
            // 
            txtStudentEmail.Location = new Point(150, 67);
            txtStudentEmail.Name = "txtStudentEmail";
            txtStudentEmail.Size = new Size(290, 27);
            txtStudentEmail.TabIndex = 2;
            // 
            // txtStudentPassword
            // 
            txtStudentPassword.Location = new Point(150, 107);
            txtStudentPassword.Name = "txtStudentPassword";
            txtStudentPassword.PasswordChar = '*';
            txtStudentPassword.Size = new Size(290, 27);
            txtStudentPassword.TabIndex = 3;
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(150, 147);
            txtGrade.Name = "txtGrade";
            txtGrade.PlaceholderText = "Например: 9 класс";
            txtGrade.Size = new Size(290, 27);
            txtGrade.TabIndex = 4;
            // 
            // txtGoal
            // 
            txtGoal.Location = new Point(150, 187);
            txtGoal.Name = "txtGoal";
            txtGoal.PlaceholderText = "Например: Подготовка к ЕГЭ";
            txtGoal.Size = new Size(290, 27);
            txtGoal.TabIndex = 5;
            // 
            // btnRegisterStudent
            // 
            btnRegisterStudent.BackColor = Color.FromArgb(76, 175, 80);
            btnRegisterStudent.FlatStyle = FlatStyle.Flat;
            btnRegisterStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegisterStudent.ForeColor = Color.White;
            btnRegisterStudent.Location = new Point(20, 300);
            btnRegisterStudent.Name = "btnRegisterStudent";
            btnRegisterStudent.Size = new Size(220, 40);
            btnRegisterStudent.TabIndex = 6;
            btnRegisterStudent.Text = "Зарегистрироваться";
            btnRegisterStudent.UseVisualStyleBackColor = false;
            btnRegisterStudent.Click += btnRegisterStudent_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.Location = new Point(260, 300);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(220, 40);
            btnBackToLogin.TabIndex = 7;
            btnBackToLogin.Text = "Назад";
            btnBackToLogin.UseVisualStyleBackColor = true;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // grpStudentData
            // 
            grpStudentData.Controls.Add(lblFullName);
            grpStudentData.Controls.Add(txtStudentFullName);
            grpStudentData.Controls.Add(lblEmail);
            grpStudentData.Controls.Add(txtStudentEmail);
            grpStudentData.Controls.Add(lblPassword);
            grpStudentData.Controls.Add(txtStudentPassword);
            grpStudentData.Controls.Add(lblGrade);
            grpStudentData.Controls.Add(txtGrade);
            grpStudentData.Controls.Add(lblGoal);
            grpStudentData.Controls.Add(txtGoal);
            grpStudentData.Location = new Point(20, 55);
            grpStudentData.Name = "grpStudentData";
            grpStudentData.Size = new Size(460, 230);
            grpStudentData.TabIndex = 0;
            grpStudentData.TabStop = false;
            grpStudentData.Text = "Данные ученика";
            // 
            // StudentRegistrationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 360);
            Controls.Add(lblTitle);
            Controls.Add(grpStudentData);
            Controls.Add(btnRegisterStudent);
            Controls.Add(btnBackToLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(500, 360);
            Name = "StudentRegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            grpStudentData.ResumeLayout(false);
            grpStudentData.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpStudentData;
        private Label lblFullName;
        private TextBox txtStudentFullName;
        private Label lblEmail;
        private TextBox txtStudentEmail;
        private Label lblPassword;
        private TextBox txtStudentPassword;
        private Label lblGrade;
        private TextBox txtGrade;
        private Label lblGoal;
        private TextBox txtGoal;
        private Button btnRegisterStudent;
        private Button btnBackToLogin;
    }
}