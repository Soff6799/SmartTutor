using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TutorApp.Data.Context;
using TutorApp.Entities.Catalogs;
using TutorApp.Services;

namespace TutorApp.Form
{
    /// <summary>
    /// Форма регистрации репетитора с блоком верификации
    /// После регистрации заявка отправляется на модерацию администратору
    /// </summary>
    public partial class TeacherRegistrationForm : System.Windows.Forms.Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly List<Subject> _allSubjects;

        /// <summary>
        /// Конструктор формы регистрации репетитора
        /// </summary>
        /// <param name="serviceProvider">Провайдер сервисов DI</param>
        public TeacherRegistrationForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            this.Text = "Регистрация репетитора — SmartTutor";

            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            _allSubjects = context.Subjects.Where(s => s.DeletedAt == null).ToList();

            chkSubjects.Items.Clear();
            foreach (var subject in _allSubjects)
            {
                chkSubjects.Items.Add(subject, false);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Отправить заявку"
        /// </summary>
        private async void btnRegisterTeacher_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            var selectedSubjects = chkSubjects.CheckedItems.Cast<Subject>().ToList();
            if (selectedSubjects.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один предмет для преподавания.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkSubjects.Focus();
                return;
            }

            var registrationService = _serviceProvider.GetRequiredService<IRegistrationService>();
            var authService = _serviceProvider.GetRequiredService<IAuthService>();

            try
            {
                if (await authService.IsEmailExistsAsync(txtTeacherEmail.Text))
                {
                    MessageBox.Show(
                        "Пользователь с таким email уже зарегистрирован. " +
                        "Введите другой email или войдите в систему.",
                        "Ошибка регистрации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var subjectIds = selectedSubjects.Select(s => s.Id).ToList();

                await registrationService.RegisterTeacherAsync(
                    txtTeacherEmail.Text.Trim(),
                    txtTeacherPassword.Text,
                    txtTeacherFullName.Text.Trim(),
                    txtEducation.Text.Trim(),
                    txtSpecialty.Text.Trim(),
                    int.TryParse(txtGraduationYear.Text, out int year) ? year : null,
                    int.TryParse(txtExperienceYears.Text, out int exp) ? exp : 0,
                    txtBio.Text.Trim(),
                    subjectIds);

                MessageBox.Show(
                    "Заявка отправлена. Ожидайте одобрения администратором.\n" +
                    "После проверки вы сможете войти в систему.",
                    "Заявка принята",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Произошла ошибка при регистрации: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Назад"
        /// </summary>
        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// UI-валидация полей формы
        /// </summary>
        /// <returns>True, если все поля корректны</returns>
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtTeacherFullName.Text))
            {
                MessageBox.Show("Введите ФИО.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeacherFullName.Focus();
                return false;
            }

            var authService = _serviceProvider.GetRequiredService<IAuthService>();

            if (!authService.IsValidEmail(txtTeacherEmail.Text))
            {
                MessageBox.Show("Введите корректный email.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeacherEmail.Focus();
                return false;
            }

            if (!authService.IsValidPassword(txtTeacherPassword.Text))
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeacherPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEducation.Text))
            {
                MessageBox.Show("Введите образование.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEducation.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSpecialty.Text))
            {
                MessageBox.Show("Введите специальность.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpecialty.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtGraduationYear.Text))
            {
                if (!int.TryParse(txtGraduationYear.Text, out int year) || year < 1950 || year > DateTime.Now.Year + 5)
                {
                    MessageBox.Show("Год окончания должен быть числом в разумном диапазоне.",
                        "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGraduationYear.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtExperienceYears.Text))
            {
                if (!int.TryParse(txtExperienceYears.Text, out int exp) || exp < 0 || exp > 60)
                {
                    MessageBox.Show("Стаж должен быть неотрицательным числом.",
                        "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtExperienceYears.Focus();
                    return false;
                }
            }

            return true;
        }
    }
}