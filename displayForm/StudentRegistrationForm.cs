using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;
using TutorApp.Services;

namespace TutorApp.Form
{
    /// <summary>
    /// Форма регистрации ученика с минимальным набором данных
    /// </summary>
    public partial class StudentRegistrationForm : System.Windows.Forms.Form
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Конструктор формы регистрации ученика
        /// </summary>
        /// <param name="serviceProvider">Провайдер сервисов DI</param>
        public StudentRegistrationForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            this.Text = "Регистрация ученика — SmartTutor";
        }

        /// <summary>
        /// Обработчик кнопки "Зарегистрироваться"
        /// </summary>
        private async void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            var registrationService = _serviceProvider.GetRequiredService<IRegistrationService>();
            var authService = _serviceProvider.GetRequiredService<IAuthService>();

            try
            {
                if (await authService.IsEmailExistsAsync(txtStudentEmail.Text))
                {
                    MessageBox.Show(
                        "Пользователь с таким email уже зарегистрирован. " +
                        "Введите другой email или войдите в систему.",
                        "Ошибка регистрации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                await registrationService.RegisterStudentAsync(
                    txtStudentEmail.Text.Trim(),
                    txtStudentPassword.Text,
                    txtStudentFullName.Text.Trim(),
                    txtGrade.Text.Trim(),
                    txtGoal.Text.Trim());

                MessageBox.Show(
                    "Регистрация успешна! Теперь вы можете войти в систему.",
                    "Успех",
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
        /// UI-валидация полей формы (проверка на пустые значения и формат)
        /// </summary>
        /// <returns>True, если все поля корректны</returns>
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtStudentFullName.Text))
            {
                MessageBox.Show("Введите ФИО.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentFullName.Focus();
                return false;
            }

            var authService = _serviceProvider.GetRequiredService<IAuthService>();

            if (!authService.IsValidEmail(txtStudentEmail.Text))
            {
                MessageBox.Show("Введите корректный email (например: user@example.com).",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentEmail.Focus();
                return false;
            }

            if (!authService.IsValidPassword(txtStudentPassword.Text))
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtGrade.Text))
            {
                MessageBox.Show("Введите класс обучения.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGrade.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtGoal.Text))
            {
                MessageBox.Show("Введите цель обучения.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGoal.Focus();
                return false;
            }

            return true;
        }
    }
}