using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TutorApp.Entities;
using TutorApp.Entities.Enums;
using TutorApp.Services;

namespace TutorApp.Form
{
    /// <summary>
    /// Главное окно администратора системы SmartTutor
    /// Содержит 4 вкладки для модерации и управления
    /// </summary>
    public partial class AdminMainForm : System.Windows.Forms.Form
    {
        private readonly IAdminService _adminService;
        private User _currentUser;

        /// <summary>
        /// Конструктор главного окна админа
        /// </summary>
        /// <param name="adminService">Сервис администратора</param>
        public AdminMainForm(IAdminService adminService)
        {
            this.Icon = new Icon("tutor.ico");
            InitializeComponent();
            _adminService = adminService;
        }

        /// <summary>
        /// Устанавливает текущего вошедшего администратора и загружает данные
        /// </summary>
        /// <param name="user">Текущий пользователь-администратор</param>
        public void SetCurrentUser(User user)
        {
            _currentUser = user;
            lblWelcome.Text = $"{(user.Role == UserRole.Admin ? "Администратор" : "Модератор")}: {user.FullName}";

            LoadPendingTeachers();
            LoadPendingPairs();

            if (user.Role == UserRole.Moderator)
            {
                tabControlMain.TabPages.Remove(tabPageUsers);
                tabControlMain.TabPages.Remove(tabPageSubjects);
            }
            else
            {
                LoadUsers();
                LoadSubjects();
                LoadSubjectsFilter();
            }
        }

        #region Вкладка 1: Заявки репетиторов

        /// <summary>
        /// Загрузка списка заявок репетиторов со статусом Pending
        /// </summary>
        private async void LoadPendingTeachers()
        {
            try
            {
                var teachers = await _adminService.GetPendingTeachersAsync();

                dgvTeachers.DataSource = teachers.Select(t => new
                {
                    Id = t.Id,
                    ФИО = t.User.FullName,
                    Email = t.User.Email,
                    Образование = t.Education,
                    Статус = t.Status.ToString(),
                    Дата_подачи = t.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                }).ToList();

                dgvTeachers.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик клика по строке таблицы репетиторов — отображение деталей
        /// </summary>
        private async void dgvTeachers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvTeachers.Rows[e.RowIndex];
            var teacherId = (Guid)row.Cells["Id"].Value;

            var profile = await _adminService.GetTeacherProfileByIdAsync(teacherId);

            if (profile != null)
            {
                txtTeacherDetails.Text =
                    $"ФИО: {profile.User.FullName}\n" +
                    $"Email: {profile.User.Email}\n" +
                    $"Телефон: {profile.User.Phone}\n\n" +
                    $"Образование: {profile.Education}\n" +
                    $"Специальность: {profile.Specialty}\n" +
                    $"Год окончания: {profile.GraduationYear}\n" +
                    $"Стаж (лет): {profile.ExperienceYears}\n\n" +
                    $"О себе:\n{profile.Bio}";
            }
        }

        /// <summary>
        /// Одобрение заявки репетитора
        /// </summary>
        private async void btnApproveTeacher_Click(object sender, EventArgs e)
        {
            if (dgvTeachers.CurrentRow == null) return;

            var teacherId = (Guid)dgvTeachers.CurrentRow.Cells["Id"].Value;

            var result = MessageBox.Show("Вы уверены, что хотите одобрить этого репетитора?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await _adminService.ApproveTeacherAsync(teacherId, _currentUser.Id);
                MessageBox.Show("Репетитор успешно одобрен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingTeachers();
            }
        }

        /// <summary>
        /// Отклонение заявки репетитора с указанием причины
        /// </summary>
        private async void btnRejectTeacher_Click(object sender, EventArgs e)
        {
            if (dgvTeachers.CurrentRow == null) return;

            var teacherId = (Guid)dgvTeachers.CurrentRow.Cells["Id"].Value;

            using var reasonForm = new RejectReasonForm();
            if (reasonForm.ShowDialog(this) == DialogResult.OK)
            {
                await _adminService.RejectTeacherAsync(teacherId, _currentUser.Id, reasonForm.Reason);
                MessageBox.Show("Заявка отклонена.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingTeachers();
            }
        }

        #endregion

        #region Вкладка 2: Связки Ученик — Репетитор

        /// <summary>
        /// Загрузка заявок на связку со статусом Pending
        /// </summary>
        private async void LoadPendingPairs()
        {
            try
            {
                var pairs = await _adminService.GetPendingPairRequestsAsync();

                dgvPairs.DataSource = pairs.Select(p => new
                {
                    Id = p.Id,
                    Ученик = p.Student.FullName,
                    Репетитор = p.Teacher.FullName,
                    Предмет = p.Subject.Name,
                    Комментарий = p.Comment ?? "—",
                    Статус = p.Status.ToString(),
                    Дата_подачи = p.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                }).ToList();

                dgvPairs.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки связок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Отображение деталей связки при клике по строке
        /// </summary>
        private async void dgvPairs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPairs.Rows[e.RowIndex];
            var pairId = (Guid)row.Cells["Id"].Value;

            var pair = await _adminService.GetPairRequestByIdAsync(pairId);

            if (pair != null)
            {
                txtPairDetails.Text =
                    $"УЧЕНИК:\n" +
                    $"  ФИО: {pair.Student.FullName}\n" +
                    $"  Email: {pair.Student.Email}\n" +
                    $"  Телефон: {pair.Student.Phone}\n\n" +
                    $"РЕПЕТИТОР:\n" +
                    $"  ФИО: {pair.Teacher.FullName}\n" +
                    $"  Email: {pair.Teacher.Email}\n" +
                    $"  Телефон: {pair.Teacher.Phone}\n\n" +
                    $"ПРЕДМЕТ: {pair.Subject.Name}\n\n" +
                    $"КОММЕНТАРИЙ УЧЕНИКА:\n{pair.Comment ?? "Не указан"}\n\n" +
                    $"СТАТУС: {pair.Status}\n" +
                    $"ДАТА ЗАЯВКИ: {pair.CreatedAt:dd.MM.yyyy HH:mm}";
            }
        }

        /// <summary>
        /// Одобрение заявки на связку
        /// </summary>
        private async void btnApprovePair_Click(object sender, EventArgs e)
        {
            if (dgvPairs.CurrentRow == null) return;

            var pairId = (Guid)dgvPairs.CurrentRow.Cells["Id"].Value;

            var result = MessageBox.Show(
                "Вы уверены, что хотите одобрить эту связку?\n" +
                "После одобрения ученик и репетитор смогут общаться напрямую.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await _adminService.ApprovePairRequestAsync(pairId, _currentUser.Id);
                MessageBox.Show("Связка одобрена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingPairs();
            }
        }

        /// <summary>
        /// Отклонение заявки на связку с причиной
        /// </summary>
        private async void btnRejectPair_Click(object sender, EventArgs e)
        {
            if (dgvPairs.CurrentRow == null) return;

            var pairId = (Guid)dgvPairs.CurrentRow.Cells["Id"].Value;

            using var reasonForm = new RejectReasonForm();
            if (reasonForm.ShowDialog(this) == DialogResult.OK)
            {
                await _adminService.RejectPairRequestAsync(pairId, _currentUser.Id, reasonForm.Reason);
                MessageBox.Show("Связка отклонена.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPendingPairs();
            }
        }

        #endregion

        #region Вкладка 3: База пользователей

        /// <summary>
        /// Загрузка списка пользователей с учётом фильтров
        /// </summary>
        private async void LoadUsers()
        {
            try
            {
                UserRole? roleFilter = cmbUserRoleFilter.SelectedIndex switch
                {
                    1 => UserRole.Student,
                    2 => UserRole.Teacher,
                    3 => UserRole.Admin,
                    _ => null
                };

                var users = await _adminService.GetAllUsersAsync(roleFilter);

                var query = users.AsEnumerable();

                if (cmbUserStatusFilter.SelectedIndex == 1)
                    query = query.Where(u => !u.IsBlocked && u.DeletedAt == null);
                else if (cmbUserStatusFilter.SelectedIndex == 2)
                    query = query.Where(u => u.IsBlocked);

                if (!string.IsNullOrWhiteSpace(txtSearchUser.Text))
                {
                    var search = txtSearchUser.Text.ToLower();
                    query = query.Where(u =>
                        u.FullName.ToLower().Contains(search) ||
                        u.Email.ToLower().Contains(search));
                }

                dgvUsers.DataSource = query.Select(u => new
                {
                    Id = u.Id,
                    ФИО = u.FullName,
                    Email = u.Email,
                    Телефон = u.Phone,
                    Роль = u.Role.ToString(),
                    Статус = u.IsBlocked ? "Заблокирован" : "Активен",
                    Дата_регистрации = u.CreatedAt.ToString("dd.MM.yyyy")
                }).ToList();

                dgvUsers.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbUserRoleFilter_SelectedIndexChanged(object sender, EventArgs e) => LoadUsers();
        private void cmbUserStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => LoadUsers();
        private void txtSearchUser_TextChanged(object sender, EventArgs e) => LoadUsers();

        /// <summary>
        /// Обработчик клика по строке таблицы пользователей
        /// </summary>
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        /// <summary>
        /// Редактирование выбранного пользователя
        /// </summary>
        private async void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            var userId = (Guid)dgvUsers.CurrentRow.Cells["Id"].Value;
            var user = await _adminService.GetUserByIdAsync(userId);

            if (user == null)
            {
                MessageBox.Show("Пользователь не найден.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var editForm = new EditUserForm(user.FullName, user.Phone);
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                await _adminService.UpdateUserAsync(userId, editForm.FullName, editForm.Phone, _currentUser.Id);
                MessageBox.Show("Данные пользователя обновлены.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
        }

        /// <summary>
        /// Блокировка/разблокировка пользователя
        /// </summary>
        private async void btnBlockUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            var userId = (Guid)dgvUsers.CurrentRow.Cells["Id"].Value;
            var isBlocked = dgvUsers.CurrentRow.Cells["Статус"].Value.ToString() == "Заблокирован";

            var action = isBlocked ? "разблокировать" : "заблокировать";
            var result = MessageBox.Show(
                $"Вы уверены, что хотите {action} этого пользователя?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (isBlocked)
                    await _adminService.UnblockUserAsync(userId);
                else
                    await _adminService.BlockUserAsync(userId);

                MessageBox.Show($"Пользователь {action}.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
        }

        /// <summary>
        /// Удаление пользователя (мягкое)
        /// </summary>
        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            var userId = (Guid)dgvUsers.CurrentRow.Cells["Id"].Value;

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить пользователя?\n" +
                "Это действие необратимо.",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                await _adminService.DeleteUserAsync(userId);
                MessageBox.Show("Пользователь удалён.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
        }

        #endregion

        #region Вкладка 4: Справочник предметов

        /// <summary>
        /// Загрузка списка предметов
        /// </summary>
        private async void LoadSubjects()
        {
            try
            {
                var subjects = await _adminService.GetAllSubjectsAsync();

                dgvSubjects.DataSource = subjects.Select(s => new
                {
                    Id = s.Id,
                    Название = s.Name,
                    Дата_добавления = s.CreatedAt.ToString("dd.MM.yyyy")
                }).ToList();

                dgvSubjects.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки предметов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Загрузка списка предметов в фильтр на вкладке репетиторов
        /// </summary>
        private async void LoadSubjectsFilter()
        {
            try
            {
                var subjects = await _adminService.GetAllSubjectsAsync();

                cmbFilterSubject.Items.Clear();
                cmbFilterSubject.Items.Add("Все предметы");
                foreach (var s in subjects)
                    cmbFilterSubject.Items.Add(s.Name);
                cmbFilterSubject.SelectedIndex = 0;
            }
            catch { }
        }

        /// <summary>
        /// Добавление нового предмета
        /// </summary>
        private async void btnAddSubject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewSubject.Text))
            {
                MessageBox.Show("Введите название предмета.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _adminService.AddSubjectAsync(txtNewSubject.Text.Trim(), _currentUser.Id);
                MessageBox.Show("Предмет добавлен.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewSubject.Clear();
                LoadSubjects();
                LoadSubjectsFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Удаление выбранного предмета
        /// </summary>
        private async void btnDeleteSubject_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow == null) return;

            var subjectId = (Guid)dgvSubjects.CurrentRow.Cells["Id"].Value;

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить этот предмет?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await _adminService.DeleteSubjectAsync(subjectId);
                MessageBox.Show("Предмет удалён.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSubjects();
                LoadSubjectsFilter();
            }
        }

        #endregion
    }
}