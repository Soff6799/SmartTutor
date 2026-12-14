namespace TutorApp.Entities.Common
{
    /// <summary>
    /// Базовый класс для всех сущностей базы данных
    /// Содержит поля аудита и мягкого удаления
    /// </summary>
    public abstract class BaseAuditEntity
    {
        /// <summary>
        /// Уникальный идентификатор записи
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Дата и время создания записи
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Идентификатор пользователя, создавшего запись
        /// </summary>
        public Guid CreatedBy { get; set; }

        /// <summary>
        /// Дата и время последнего обновления записи
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Идентификатор пользователя, последним обновившим запись
        /// </summary>
        public Guid UpdatedBy { get; set; }

        /// <summary>
        /// Дата и время удаления записи. Если null — запись активна
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// Идентификатор пользователя, удалившего запись (опционально)
        /// </summary>
        public Guid? DeletedBy { get; set; }
    }
}
