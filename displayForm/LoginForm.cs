using displayForm;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;
using TutorApp.Entities;
using TutorApp.Entities.Enums;
using TutorApp.Services;

namespace TutorApp.Form
{
    /// <summary>
    /// Форма входа в систему SmartTutor
    /// Предоставляет вход для всех ролей и регистрацию для учеников/репетиторов
    /// </summary>
    public partial class LoginForm : System.Windows.Forms.Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAuthService _authService;

        /// <summary>
        /// Конструктор формы входа
        /// </summary>
        /// <param name="serviceProvider">Провайдер сервисов DI</param>
        public LoginForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.Icon = new Icon("tutor.ico");
            _serviceProvider = serviceProvider;
            _authService = serviceProvider.GetRequiredService<IAuthService>();
            this.Text = "Вход в систему";
        }

        /// <summary>
        /// Обработчик кнопки "Войти"
        /// Вся логика проверки ролей и статусов вынесена в сервис
        /// </summary>
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateLoginFields())
                return;

            try
            {
                var loginResult = await _authService.LoginWithRoleCheckAsync(
                    txtEmail.Text.Trim(),
                    txtPassword.Text);

                if (loginResult.Success)
                {
                    MessageBox.Show(
                        $"Добро пожаловать, {loginResult.User.FullName}!",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    OpenFormByRole(loginResult.User);
                    this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        loginResult.ErrorMessage,
                        "Ошибка входа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Произошла непредвиденная ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Регистрация ученика"
        /// </summary>
        private void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            using var form = new StudentRegistrationForm(_serviceProvider);
            form.ShowDialog(this);
        }

        /// <summary>
        /// Обработчик кнопки "Регистрация репетитора"
        /// </summary>
        private void btnRegisterTeacher_Click(object sender, EventArgs e)
        {
            using var form = new TeacherRegistrationForm(_serviceProvider);
            form.ShowDialog(this);
        }

        /// <summary>
        /// Валидация полей формы входа
        /// </summary>
        /// <returns>True, если поля корректны</returns>
        private bool ValidateLoginFields()
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Введите email.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!_authService.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show(
                    "Введите корректный email (например: user@example.com).",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Введите пароль.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Открытие соответствующей формы в зависимости от роли пользователя
        /// </summary>
        /// <param name="user">Вошедший пользователь</param>
        private void OpenFormByRole(User user)
        {
            System.Windows.Forms.Form mainForm;

            switch (user.Role)
            {
                case UserRole.Admin:
                case UserRole.Moderator:
                    mainForm = _serviceProvider.GetRequiredService<AdminMainForm>();
                    ((AdminMainForm)mainForm).SetCurrentUser(user);
                    break;

                case UserRole.Student:
                    mainForm = _serviceProvider.GetRequiredService<DefoltForm>();
                    break;

                case UserRole.Teacher:
                    mainForm = _serviceProvider.GetRequiredService<DefoltForm>();
                    break;

                default:
                    MessageBox.Show(
                        "Неизвестная роль пользователя.",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
            }

            mainForm.FormClosed += (s, args) => this.Close();
            mainForm.Show();
        }
    }
}