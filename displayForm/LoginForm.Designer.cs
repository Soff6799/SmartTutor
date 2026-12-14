using System.Drawing;
using System.Windows.Forms;

namespace TutorApp.Form
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            lblTitle = new Label();
            grpLogin = new GroupBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblOr = new Label();
            btnRegisterStudent = new Button();
            btnRegisterTeacher = new Button();
            grpLogin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Вход в систему";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpLogin
            // 
            grpLogin.Controls.Add(lblEmail);
            grpLogin.Controls.Add(txtEmail);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Location = new Point(20, 70);
            grpLogin.Name = "grpLogin";
            grpLogin.Size = new Size(460, 180);
            grpLogin.TabIndex = 0;
            grpLogin.TabStop = false;
            grpLogin.Text = "Вход в систему";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 35);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(130, 32);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(310, 27);
            txtEmail.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 75);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 20);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Пароль:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(130, 72);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(310, 27);
            txtPassword.TabIndex = 2;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(33, 150, 243);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(130, 120);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(310, 40);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblOr
            // 
            lblOr.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblOr.Location = new Point(20, 260);
            lblOr.Name = "lblOr";
            lblOr.Size = new Size(460, 20);
            lblOr.TabIndex = 1;
            lblOr.Text = "или зарегистрируйтесь";
            lblOr.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRegisterStudent
            // 
            btnRegisterStudent.BackColor = Color.FromArgb(76, 175, 80);
            btnRegisterStudent.FlatStyle = FlatStyle.Flat;
            btnRegisterStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegisterStudent.ForeColor = Color.White;
            btnRegisterStudent.Location = new Point(20, 290);
            btnRegisterStudent.Name = "btnRegisterStudent";
            btnRegisterStudent.Size = new Size(220, 58);
            btnRegisterStudent.TabIndex = 4;
            btnRegisterStudent.Text = "Регистрация ученика";
            btnRegisterStudent.UseVisualStyleBackColor = false;
            btnRegisterStudent.Click += btnRegisterStudent_Click;
            // 
            // btnRegisterTeacher
            // 
            btnRegisterTeacher.BackColor = Color.FromArgb(255, 152, 0);
            btnRegisterTeacher.FlatStyle = FlatStyle.Flat;
            btnRegisterTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegisterTeacher.ForeColor = Color.White;
            btnRegisterTeacher.Location = new Point(260, 290);
            btnRegisterTeacher.Name = "btnRegisterTeacher";
            btnRegisterTeacher.Size = new Size(220, 58);
            btnRegisterTeacher.TabIndex = 5;
            btnRegisterTeacher.Text = "Регистрация репетитора";
            btnRegisterTeacher.UseVisualStyleBackColor = false;
            btnRegisterTeacher.Click += btnRegisterTeacher_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 360);
            Controls.Add(lblTitle);
            Controls.Add(grpLogin);
            Controls.Add(lblOr);
            Controls.Add(btnRegisterStudent);
            Controls.Add(btnRegisterTeacher);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(500, 360);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpLogin;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblOr;
        private Button btnRegisterStudent;
        private Button btnRegisterTeacher;
    }
}