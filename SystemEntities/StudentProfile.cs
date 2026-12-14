using TutorApp.Entities.Common;

namespace TutorApp.Entities
{
    /// <summary>
    /// Профиль ученика — содержит минимальный набор данных для регистрации.
    /// </summary>
    public class StudentProfile : BaseAuditEntity
    {
        /// <summary>
        /// Идентификатор связанного пользователя.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Навигационное свойство связанного пользователя.
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// Класс обучения (например, "9 класс") или уровень подготовки.
        /// </summary>
        public string Grade { get; set; } = string.Empty;

        /// <summary>
        /// Цель обучения (например, "Подготовка к ЕГЭ", "Повышение успеваемости").
        /// </summary>
        public string Goal { get; set; } = string.Empty;
    }
}