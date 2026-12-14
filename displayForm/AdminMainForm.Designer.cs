using System.Drawing;
using System.Windows.Forms;

namespace TutorApp.Form
{
    partial class AdminMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMainForm));
            pnlHeader = new Panel();
            pnlHeaderBottom = new Panel();
            lblWelcome = new Label();
            pnlHeaderTop = new Panel();
            picLogo = new PictureBox();
            lblTitle = new Label();
            tabControlMain = new TabControl();
            tabPageTeachers = new TabPage();
            dgvTeachers = new DataGridView();
            pnlTeacherDetailsBottom = new Panel();
            txtTeacherDetails = new TextBox();
            pnlTeacherSearch = new Panel();
            txtSearchTeacher = new TextBox();
            cmbFilterSubject = new ComboBox();
            pnlTeacherActions = new Panel();
            btnApproveTeacher = new Button();
            btnRejectTeacher = new Button();
            tabPagePairs = new TabPage();
            dgvPairs = new DataGridView();
            pnlPairDetailsBottom = new Panel();
            txtPairDetails = new TextBox();
            pnlPairActions = new Panel();
            btnApprovePair = new Button();
            btnRejectPair = new Button();
            tabPageUsers = new TabPage();
            dgvUsers = new DataGridView();
            pnlUsersFilter = new Panel();
            cmbUserRoleFilter = new ComboBox();
            cmbUserStatusFilter = new ComboBox();
            txtSearchUser = new TextBox();
            pnlUserActions = new Panel();
            btnEditUser = new Button();
            btnBlockUser = new Button();
            btnDeleteUser = new Button();
            tabPageSubjects = new TabPage();
            dgvSubjects = new DataGridView();
            pnlSubjectActions = new Panel();
            txtNewSubject = new TextBox();
            btnAddSubject = new Button();
            btnDeleteSubject = new Button();
            pnlUsersList = new Panel();
            pnlSubjectsList = new Panel();
            pnlTeacherList = new Panel();
            pnlHeader.SuspendLayout();
            pnlHeaderBottom.SuspendLayout();
            pnlHeaderTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            tabControlMain.SuspendLayout();
            tabPageTeachers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).BeginInit();
            pnlTeacherDetailsBottom.SuspendLayout();
            pnlTeacherSearch.SuspendLayout();
            pnlTeacherActions.SuspendLayout();
            tabPagePairs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPairs).BeginInit();
            pnlPairDetailsBottom.SuspendLayout();
            pnlPairActions.SuspendLayout();
            tabPageUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlUsersFilter.SuspendLayout();
            pnlUserActions.SuspendLayout();
            tabPageSubjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            pnlSubjectActions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(33, 150, 243);
            pnlHeader.Controls.Add(pnlHeaderBottom);
            pnlHeader.Controls.Add(pnlHeaderTop);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 80);
            pnlHeader.TabIndex = 2;
            // 
            // pnlHeaderBottom
            // 
            pnlHeaderBottom.Controls.Add(lblWelcome);
            pnlHeaderBottom.Dock = DockStyle.Fill;
            pnlHeaderBottom.Location = new Point(0, 45);
            pnlHeaderBottom.Name = "pnlHeaderBottom";
            pnlHeaderBottom.Size = new Size(1000, 35);
            pnlHeaderBottom.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Right;
            lblWelcome.Font = new Font("Segoe UI", 12F);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(700, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(300, 35);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Администратор: ...";
            lblWelcome.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlHeaderTop
            // 
            pnlHeaderTop.Controls.Add(picLogo);
            pnlHeaderTop.Controls.Add(lblTitle);
            pnlHeaderTop.Dock = DockStyle.Top;
            pnlHeaderTop.Location = new Point(0, 0);
            pnlHeaderTop.Name = "pnlHeaderTop";
            pnlHeaderTop.Size = new Size(1000, 45);
            pnlHeaderTop.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(132, 45);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(265, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(471, 37);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "SmartTutor — Панель управления";
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPageTeachers);
            tabControlMain.Controls.Add(tabPagePairs);
            tabControlMain.Controls.Add(tabPageUsers);
            tabControlMain.Controls.Add(tabPageSubjects);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Segoe UI", 10F);
            tabControlMain.Location = new Point(0, 80);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1000, 620);
            tabControlMain.TabIndex = 1;
            // 
            // tabPageTeachers
            // 
            tabPageTeachers.Controls.Add(dgvTeachers);
            tabPageTeachers.Controls.Add(pnlTeacherDetailsBottom);
            tabPageTeachers.Controls.Add(pnlTeacherSearch);
            tabPageTeachers.Controls.Add(pnlTeacherActions);
            tabPageTeachers.Location = new Point(4, 32);
            tabPageTeachers.Name = "tabPageTeachers";
            tabPageTeachers.Padding = new Padding(10);
            tabPageTeachers.Size = new Size(992, 584);
            tabPageTeachers.TabIndex = 0;
            tabPageTeachers.Text = "Заявки репетиторов";
            tabPageTeachers.UseVisualStyleBackColor = true;
            // 
            // dgvTeachers
            // 
            dgvTeachers.AllowUserToAddRows = false;
            dgvTeachers.AllowUserToDeleteRows = false;
            dgvTeachers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTeachers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTeachers.Dock = DockStyle.Fill;
            dgvTeachers.Location = new Point(10, 60);
            dgvTeachers.MultiSelect = false;
            dgvTeachers.Name = "dgvTeachers";
            dgvTeachers.ReadOnly = true;
            dgvTeachers.RowHeadersWidth = 51;
            dgvTeachers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeachers.Size = new Size(972, 254);
            dgvTeachers.TabIndex = 0;
            dgvTeachers.CellClick += dgvTeachers_CellClick;
            // 
            // pnlTeacherDetailsBottom
            // 
            pnlTeacherDetailsBottom.Controls.Add(txtTeacherDetails);
            pnlTeacherDetailsBottom.Dock = DockStyle.Bottom;
            pnlTeacherDetailsBottom.Location = new Point(10, 314);
            pnlTeacherDetailsBottom.Name = "pnlTeacherDetailsBottom";
            pnlTeacherDetailsBottom.Size = new Size(972, 200);
            pnlTeacherDetailsBottom.TabIndex = 4;
            // 
            // txtTeacherDetails
            // 
            txtTeacherDetails.Dock = DockStyle.Fill;
            txtTeacherDetails.Font = new Font("Consolas", 10F);
            txtTeacherDetails.Location = new Point(0, 0);
            txtTeacherDetails.Multiline = true;
            txtTeacherDetails.Name = "txtTeacherDetails";
            txtTeacherDetails.ReadOnly = true;
            txtTeacherDetails.ScrollBars = ScrollBars.Vertical;
            txtTeacherDetails.Size = new Size(972, 200);
            txtTeacherDetails.TabIndex = 0;
            // 
            // pnlTeacherSearch
            // 
            pnlTeacherSearch.Controls.Add(txtSearchTeacher);
            pnlTeacherSearch.Controls.Add(cmbFilterSubject);
            pnlTeacherSearch.Dock = DockStyle.Top;
            pnlTeacherSearch.Location = new Point(10, 10);
            pnlTeacherSearch.Name = "pnlTeacherSearch";
            pnlTeacherSearch.Size = new Size(972, 50);
            pnlTeacherSearch.TabIndex = 2;
            // 
            // txtSearchTeacher
            // 
            txtSearchTeacher.Location = new Point(10, 10);
            txtSearchTeacher.Name = "txtSearchTeacher";
            txtSearchTeacher.PlaceholderText = "Поиск по ФИО...";
            txtSearchTeacher.Size = new Size(300, 30);
            txtSearchTeacher.TabIndex = 0;
            // 
            // cmbFilterSubject
            // 
            cmbFilterSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterSubject.FormattingEnabled = true;
            cmbFilterSubject.Items.AddRange(new object[] { "Все предметы" });
            cmbFilterSubject.Location = new Point(320, 10);
            cmbFilterSubject.Name = "cmbFilterSubject";
            cmbFilterSubject.Size = new Size(200, 31);
            cmbFilterSubject.TabIndex = 1;
            // 
            // pnlTeacherActions
            // 
            pnlTeacherActions.Controls.Add(btnApproveTeacher);
            pnlTeacherActions.Controls.Add(btnRejectTeacher);
            pnlTeacherActions.Dock = DockStyle.Bottom;
            pnlTeacherActions.Location = new Point(10, 514);
            pnlTeacherActions.Name = "pnlTeacherActions";
            pnlTeacherActions.Size = new Size(972, 60);
            pnlTeacherActions.TabIndex = 3;
            // 
            // btnApproveTeacher
            // 
            btnApproveTeacher.BackColor = Color.FromArgb(76, 175, 80);
            btnApproveTeacher.FlatStyle = FlatStyle.Flat;
            btnApproveTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnApproveTeacher.ForeColor = Color.White;
            btnApproveTeacher.Location = new Point(10, 10);
            btnApproveTeacher.Name = "btnApproveTeacher";
            btnApproveTeacher.Size = new Size(150, 40);
            btnApproveTeacher.TabIndex = 0;
            btnApproveTeacher.Text = "Одобрить";
            btnApproveTeacher.UseVisualStyleBackColor = false;
            btnApproveTeacher.Click += btnApproveTeacher_Click;
            // 
            // btnRejectTeacher
            // 
            btnRejectTeacher.BackColor = Color.FromArgb(244, 67, 54);
            btnRejectTeacher.FlatStyle = FlatStyle.Flat;
            btnRejectTeacher.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRejectTeacher.ForeColor = Color.White;
            btnRejectTeacher.Location = new Point(170, 10);
            btnRejectTeacher.Name = "btnRejectTeacher";
            btnRejectTeacher.Size = new Size(150, 40);
            btnRejectTeacher.TabIndex = 1;
            btnRejectTeacher.Text = "Отклонить";
            btnRejectTeacher.UseVisualStyleBackColor = false;
            btnRejectTeacher.Click += btnRejectTeacher_Click;
            // 
            // tabPagePairs
            // 
            tabPagePairs.Controls.Add(dgvPairs);
            tabPagePairs.Controls.Add(pnlPairDetailsBottom);
            tabPagePairs.Controls.Add(pnlPairActions);
            tabPagePairs.Location = new Point(4, 32);
            tabPagePairs.Name = "tabPagePairs";
            tabPagePairs.Padding = new Padding(10);
            tabPagePairs.Size = new Size(992, 584);
            tabPagePairs.TabIndex = 1;
            tabPagePairs.Text = "Связки Ученик — Репетитор";
            tabPagePairs.UseVisualStyleBackColor = true;
            // 
            // dgvPairs
            // 
            dgvPairs.AllowUserToAddRows = false;
            dgvPairs.AllowUserToDeleteRows = false;
            dgvPairs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPairs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPairs.Dock = DockStyle.Fill;
            dgvPairs.Location = new Point(10, 10);
            dgvPairs.MultiSelect = false;
            dgvPairs.Name = "dgvPairs";
            dgvPairs.ReadOnly = true;
            dgvPairs.RowHeadersWidth = 51;
            dgvPairs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPairs.Size = new Size(972, 304);
            dgvPairs.TabIndex = 0;
            dgvPairs.CellClick += dgvPairs_CellClick;
            // 
            // pnlPairDetailsBottom
            // 
            pnlPairDetailsBottom.Controls.Add(txtPairDetails);
            pnlPairDetailsBottom.Dock = DockStyle.Bottom;
            pnlPairDetailsBottom.Location = new Point(10, 314);
            pnlPairDetailsBottom.Name = "pnlPairDetailsBottom";
            pnlPairDetailsBottom.Size = new Size(972, 200);
            pnlPairDetailsBottom.TabIndex = 3;
            // 
            // txtPairDetails
            // 
            txtPairDetails.Dock = DockStyle.Fill;
            txtPairDetails.Font = new Font("Consolas", 10F);
            txtPairDetails.Location = new Point(0, 0);
            txtPairDetails.Multiline = true;
            txtPairDetails.Name = "txtPairDetails";
            txtPairDetails.ReadOnly = true;
            txtPairDetails.ScrollBars = ScrollBars.Vertical;
            txtPairDetails.Size = new Size(972, 200);
            txtPairDetails.TabIndex = 0;
            // 
            // pnlPairActions
            // 
            pnlPairActions.Controls.Add(btnApprovePair);
            pnlPairActions.Controls.Add(btnRejectPair);
            pnlPairActions.Dock = DockStyle.Bottom;
            pnlPairActions.Location = new Point(10, 514);
            pnlPairActions.Name = "pnlPairActions";
            pnlPairActions.Size = new Size(972, 60);
            pnlPairActions.TabIndex = 2;
            // 
            // btnApprovePair
            // 
            btnApprovePair.BackColor = Color.FromArgb(76, 175, 80);
            btnApprovePair.FlatStyle = FlatStyle.Flat;
            btnApprovePair.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnApprovePair.ForeColor = Color.White;
            btnApprovePair.Location = new Point(10, 10);
            btnApprovePair.Name = "btnApprovePair";
            btnApprovePair.Size = new Size(150, 40);
            btnApprovePair.TabIndex = 0;
            btnApprovePair.Text = "Одобрить связку";
            btnApprovePair.UseVisualStyleBackColor = false;
            btnApprovePair.Click += btnApprovePair_Click;
            // 
            // btnRejectPair
            // 
            btnRejectPair.BackColor = Color.FromArgb(244, 67, 54);
            btnRejectPair.FlatStyle = FlatStyle.Flat;
            btnRejectPair.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRejectPair.ForeColor = Color.White;
            btnRejectPair.Location = new Point(170, 10);
            btnRejectPair.Name = "btnRejectPair";
            btnRejectPair.Size = new Size(150, 40);
            btnRejectPair.TabIndex = 1;
            btnRejectPair.Text = "Отклонить связку";
            btnRejectPair.UseVisualStyleBackColor = false;
            btnRejectPair.Click += btnRejectPair_Click;
            // 
            // tabPageUsers
            // 
            tabPageUsers.Controls.Add(dgvUsers);
            tabPageUsers.Controls.Add(pnlUsersFilter);
            tabPageUsers.Controls.Add(pnlUserActions);
            tabPageUsers.Location = new Point(4, 32);
            tabPageUsers.Name = "tabPageUsers";
            tabPageUsers.Padding = new Padding(10);
            tabPageUsers.Size = new Size(992, 584);
            tabPageUsers.TabIndex = 2;
            tabPageUsers.Text = "База пользователей";
            tabPageUsers.UseVisualStyleBackColor = true;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(10, 60);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(972, 454);
            dgvUsers.TabIndex = 0;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // pnlUsersFilter
            // 
            pnlUsersFilter.Controls.Add(cmbUserRoleFilter);
            pnlUsersFilter.Controls.Add(cmbUserStatusFilter);
            pnlUsersFilter.Controls.Add(txtSearchUser);
            pnlUsersFilter.Dock = DockStyle.Top;
            pnlUsersFilter.Location = new Point(10, 10);
            pnlUsersFilter.Name = "pnlUsersFilter";
            pnlUsersFilter.Size = new Size(972, 50);
            pnlUsersFilter.TabIndex = 1;
            // 
            // cmbUserRoleFilter
            // 
            cmbUserRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserRoleFilter.FormattingEnabled = true;
            cmbUserRoleFilter.Items.AddRange(new object[] { "Все роли", "Ученики", "Репетиторы", "Администраторы" });
            cmbUserRoleFilter.Location = new Point(10, 10);
            cmbUserRoleFilter.Name = "cmbUserRoleFilter";
            cmbUserRoleFilter.Size = new Size(180, 31);
            cmbUserRoleFilter.TabIndex = 0;
            cmbUserRoleFilter.SelectedIndexChanged += cmbUserRoleFilter_SelectedIndexChanged;
            // 
            // cmbUserStatusFilter
            // 
            cmbUserStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserStatusFilter.FormattingEnabled = true;
            cmbUserStatusFilter.Items.AddRange(new object[] { "Все статусы", "Активные", "Заблокированные", "На проверке" });
            cmbUserStatusFilter.Location = new Point(200, 10);
            cmbUserStatusFilter.Name = "cmbUserStatusFilter";
            cmbUserStatusFilter.Size = new Size(180, 31);
            cmbUserStatusFilter.TabIndex = 1;
            cmbUserStatusFilter.SelectedIndexChanged += cmbUserStatusFilter_SelectedIndexChanged;
            // 
            // txtSearchUser
            // 
            txtSearchUser.Location = new Point(390, 10);
            txtSearchUser.Name = "txtSearchUser";
            txtSearchUser.PlaceholderText = "Поиск по ФИО или Email...";
            txtSearchUser.Size = new Size(300, 30);
            txtSearchUser.TabIndex = 2;
            txtSearchUser.TextChanged += txtSearchUser_TextChanged;
            // 
            // pnlUserActions
            // 
            pnlUserActions.Controls.Add(btnEditUser);
            pnlUserActions.Controls.Add(btnBlockUser);
            pnlUserActions.Controls.Add(btnDeleteUser);
            pnlUserActions.Dock = DockStyle.Bottom;
            pnlUserActions.Location = new Point(10, 514);
            pnlUserActions.Name = "pnlUserActions";
            pnlUserActions.Size = new Size(972, 60);
            pnlUserActions.TabIndex = 2;
            // 
            // btnEditUser
            // 
            btnEditUser.BackColor = Color.FromArgb(33, 150, 243);
            btnEditUser.FlatStyle = FlatStyle.Flat;
            btnEditUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditUser.ForeColor = Color.White;
            btnEditUser.Location = new Point(10, 10);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(150, 40);
            btnEditUser.TabIndex = 0;
            btnEditUser.Text = "Редактировать";
            btnEditUser.UseVisualStyleBackColor = false;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnBlockUser
            // 
            btnBlockUser.BackColor = Color.FromArgb(255, 152, 0);
            btnBlockUser.FlatStyle = FlatStyle.Flat;
            btnBlockUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBlockUser.ForeColor = Color.White;
            btnBlockUser.Location = new Point(170, 10);
            btnBlockUser.Name = "btnBlockUser";
            btnBlockUser.Size = new Size(150, 40);
            btnBlockUser.TabIndex = 1;
            btnBlockUser.Text = "Заблокировать";
            btnBlockUser.UseVisualStyleBackColor = false;
            btnBlockUser.Click += btnBlockUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.FromArgb(244, 67, 54);
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(330, 10);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(150, 40);
            btnDeleteUser.TabIndex = 2;
            btnDeleteUser.Text = "Удалить";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // tabPageSubjects
            // 
            tabPageSubjects.Controls.Add(dgvSubjects);
            tabPageSubjects.Controls.Add(pnlSubjectActions);
            tabPageSubjects.Location = new Point(4, 32);
            tabPageSubjects.Name = "tabPageSubjects";
            tabPageSubjects.Padding = new Padding(10);
            tabPageSubjects.Size = new Size(992, 584);
            tabPageSubjects.TabIndex = 3;
            tabPageSubjects.Text = "Справочник предметов";
            tabPageSubjects.UseVisualStyleBackColor = true;
            // 
            // dgvSubjects
            // 
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubjects.Dock = DockStyle.Fill;
            dgvSubjects.Location = new Point(10, 10);
            dgvSubjects.MultiSelect = false;
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.ReadOnly = true;
            dgvSubjects.RowHeadersWidth = 51;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.Size = new Size(972, 504);
            dgvSubjects.TabIndex = 0;
            // 
            // pnlSubjectActions
            // 
            pnlSubjectActions.Controls.Add(txtNewSubject);
            pnlSubjectActions.Controls.Add(btnAddSubject);
            pnlSubjectActions.Controls.Add(btnDeleteSubject);
            pnlSubjectActions.Dock = DockStyle.Bottom;
            pnlSubjectActions.Location = new Point(10, 514);
            pnlSubjectActions.Name = "pnlSubjectActions";
            pnlSubjectActions.Size = new Size(972, 60);
            pnlSubjectActions.TabIndex = 1;
            // 
            // txtNewSubject
            // 
            txtNewSubject.Location = new Point(10, 15);
            txtNewSubject.Name = "txtNewSubject";
            txtNewSubject.PlaceholderText = "Название нового предмета...";
            txtNewSubject.Size = new Size(300, 30);
            txtNewSubject.TabIndex = 0;
            // 
            // btnAddSubject
            // 
            btnAddSubject.BackColor = Color.FromArgb(76, 175, 80);
            btnAddSubject.FlatStyle = FlatStyle.Flat;
            btnAddSubject.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddSubject.ForeColor = Color.White;
            btnAddSubject.Location = new Point(320, 10);
            btnAddSubject.Name = "btnAddSubject";
            btnAddSubject.Size = new Size(150, 40);
            btnAddSubject.TabIndex = 1;
            btnAddSubject.Text = "Добавить";
            btnAddSubject.UseVisualStyleBackColor = false;
            btnAddSubject.Click += btnAddSubject_Click;
            // 
            // btnDeleteSubject
            // 
            btnDeleteSubject.BackColor = Color.FromArgb(244, 67, 54);
            btnDeleteSubject.FlatStyle = FlatStyle.Flat;
            btnDeleteSubject.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteSubject.ForeColor = Color.White;
            btnDeleteSubject.Location = new Point(480, 10);
            btnDeleteSubject.Name = "btnDeleteSubject";
            btnDeleteSubject.Size = new Size(150, 40);
            btnDeleteSubject.TabIndex = 2;
            btnDeleteSubject.Text = "Удалить";
            btnDeleteSubject.UseVisualStyleBackColor = false;
            btnDeleteSubject.Click += btnDeleteSubject_Click;
            // 
            // pnlUsersList
            // 
            pnlUsersList.Location = new Point(0, 0);
            pnlUsersList.Name = "pnlUsersList";
            pnlUsersList.Size = new Size(200, 100);
            pnlUsersList.TabIndex = 0;
            // 
            // pnlSubjectsList
            // 
            pnlSubjectsList.Location = new Point(0, 0);
            pnlSubjectsList.Name = "pnlSubjectsList";
            pnlSubjectsList.Size = new Size(200, 100);
            pnlSubjectsList.TabIndex = 0;
            // 
            // pnlTeacherList
            // 
            pnlTeacherList.Location = new Point(0, 0);
            pnlTeacherList.Name = "pnlTeacherList";
            pnlTeacherList.Size = new Size(200, 100);
            pnlTeacherList.TabIndex = 0;
            // 
            // AdminMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Controls.Add(tabControlMain);
            Controls.Add(pnlHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(900, 600);
            Name = "AdminMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmartTutor — Панель администратора";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeaderBottom.ResumeLayout(false);
            pnlHeaderTop.ResumeLayout(false);
            pnlHeaderTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            tabControlMain.ResumeLayout(false);
            tabPageTeachers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTeachers).EndInit();
            pnlTeacherDetailsBottom.ResumeLayout(false);
            pnlTeacherDetailsBottom.PerformLayout();
            pnlTeacherSearch.ResumeLayout(false);
            pnlTeacherSearch.PerformLayout();
            pnlTeacherActions.ResumeLayout(false);
            tabPagePairs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPairs).EndInit();
            pnlPairDetailsBottom.ResumeLayout(false);
            pnlPairDetailsBottom.PerformLayout();
            pnlPairActions.ResumeLayout(false);
            tabPageUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlUsersFilter.ResumeLayout(false);
            pnlUsersFilter.PerformLayout();
            pnlUserActions.ResumeLayout(false);
            tabPageSubjects.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            pnlSubjectActions.ResumeLayout(false);
            pnlSubjectActions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderTop;
        private Panel pnlHeaderBottom;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblWelcome;
        private TabControl tabControlMain;
        private TabPage tabPageTeachers;
        private Panel pnlTeacherSearch;
        private Panel pnlTeacherList;
        private TextBox txtSearchTeacher;
        private ComboBox cmbFilterSubject;
        private Panel pnlTeacherActions;
        private Button btnApproveTeacher;
        private Button btnRejectTeacher;
        private TabPage tabPagePairs;
        private Panel pnlPairDetailsBottom;
        private TextBox txtPairDetails;
        private DataGridView dgvPairs;
        private Panel pnlPairActions;
        private Button btnApprovePair;
        private Button btnRejectPair;
        private TabPage tabPageUsers;
        private Panel pnlUsersFilter;
        private ComboBox cmbUserRoleFilter;
        private ComboBox cmbUserStatusFilter;
        private TextBox txtSearchUser;
        private Panel pnlUsersList;
        private DataGridView dgvUsers;
        private Panel pnlUserActions;
        private Button btnEditUser;
        private Button btnBlockUser;
        private Button btnDeleteUser;
        private TabPage tabPageSubjects;
        private Panel pnlSubjectsList;
        private DataGridView dgvSubjects;
        private Panel pnlSubjectActions;
        private TextBox txtNewSubject;
        private Button btnAddSubject;
        private Button btnDeleteSubject;
        private Panel pnlTeacherDetailsBottom;
        private DataGridView dgvTeachers;
        private TextBox txtTeacherDetails;
    }
}