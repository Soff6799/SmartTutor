using TutorApp.Entities.Common;
using TutorApp.Entities.Enums;

namespace TutorApp.Entities
{
    /// <summary>
    /// Сущность пользователя системы (ученик, репетитор, админ)
    /// </summary>
    public class User : BaseAuditEntity
    {
        /// <summary>
        /// Электронная почта пользователя (используется как логин для входа)
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Контактный номер телефона
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Хеш пароля пользователя
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Полное имя
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Роль пользователя в системе
        /// </summary>
        public UserRole Role { get; set; }

        /// <summary>
        /// Флаг блокировки пользователя (true — заблокирован)
        /// </summary>
        public bool IsBlocked { get; set; } = false;

        /// <summary>
        /// Навигационное свойство профиля репетитора (если роль Teacher).
        /// </summary>
        public TeacherProfile? TeacherProfile { get; set; }

        /// <summary>
        /// Навигационное свойство профиля ученика (если роль Student).
        /// </summary>
        public StudentProfile? StudentProfile { get; set; }
    }
}