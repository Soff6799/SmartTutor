using TutorApp.Entities;

namespace TutorApp.Services
{
    /// <summary>
    /// Интерфейс сервиса аутентификации пользователей
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Вход пользователя по email и паролю
        /// </summary>
        /// <param name="email">Email пользователя</param>
        /// <param name="password">Пароль в открытом виде</param>
        /// <returns>Пользователь при успехе, null при ошибке</returns>
        Task<User?> LoginAsync(string email, string password);

        /// <summary>
        /// Вход с проверкой роли и статуса (для репетиторов)
        /// Вся бизнес-логика вынесена в сервис
        /// </summary>
        /// <param name="email">Email пользователя</param>
        /// <param name="password">Пароль в открытом виде</param>
        /// <returns>Результат входа с сообщением об ошибке</returns>
        Task<LoginResult> LoginWithRoleCheckAsync(string email, string password);

        /// <summary>
        /// Регистрация нового пользователя
        /// </summary>
        /// <param name="email">Email пользователя</param>
        /// <param name="password">Пароль в открытом виде</param>
        /// <param name="fullName">ФИО пользователя</param>
        /// <param name="role">Роль пользователя</param>
        /// <returns>Созданный пользователь</returns>
        Task<User> RegisterAsync(string email, string password, string fullName, Entities.Enums.UserRole role);

        /// <summary>
        /// Проверка, существует ли пользователь с указанным email
        /// </summary>
        /// <param name="email">Email для проверки</param>
        /// <returns>True, если пользователь существует</returns>
        Task<bool> IsEmailExistsAsync(string email);

        /// <summary>
        /// Валидация email (формат)
        /// </summary>
        /// <param name="email">Email для проверки</param>
        /// <returns>True, если email корректен</returns>
        bool IsValidEmail(string email);

        /// <summary>
        /// Валидация пароля (минимальная длина)
        /// </summary>
        /// <param name="password">Пароль для проверки</param>
        /// <returns>True, если пароль соответствует требованиям</returns>
        bool IsValidPassword(string password);
    }

    /// <summary>
    /// Результат попытки входа в систему
    /// </summary>
    public class LoginResult
    {
        /// <summary>
        /// Флаг успешного входа
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Вошедший пользователь (если вход успешен)
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// Сообщение об ошибке (если вход не удался)
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;
    }
}