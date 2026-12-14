using TutorApp.Entities.Catalogs;
using TutorApp.Entities.Common;
using TutorApp.Entities.Enums;

namespace TutorApp.Entities
{
    /// <summary>
    /// Заявка на связку ученика с репетитором.
    /// Требует одобрения администратора при первичном запросе.
    /// </summary>
    public class PairRequest : BaseAuditEntity
    {
        /// <summary>
        /// Идентификатор ученика.
        /// </summary>
        public Guid StudentId { get; set; }

        /// <summary>
        /// Навигационное свойство ученика.
        /// </summary>
        public User Student { get; set; } = null!;

        /// <summary>
        /// Идентификатор репетитора.
        /// </summary>
        public Guid TeacherId { get; set; }

        /// <summary>
        /// Навигационное свойство репетитора.
        /// </summary>
        public User Teacher { get; set; } = null!;

        /// <summary>
        /// Идентификатор предмета, по которому запрашивается связка.
        /// </summary>
        public Guid SubjectId { get; set; }

        /// <summary>
        /// Навигационное свойство предмета.
        /// </summary>
        public Subject Subject { get; set; } = null!;

        /// <summary>
        /// Комментарий ученика к заявке.
        /// </summary>
        public string? Comment { get; set; }

        /// <summary>
        /// Статус заявки.
        /// </summary>
        public PairRequestStatus Status { get; set; } = PairRequestStatus.Pending;

        /// <summary>
        /// Причина отклонения заявки.
        /// </summary>
        public string? RejectionReason { get; set; }

        /// <summary>
        /// Идентификатор администратора, рассмотревшего заявку.
        /// </summary>
        public Guid? ReviewedBy { get; set; }

        /// <summary>
        /// Дата и время рассмотрения заявки.
        /// </summary>
        public DateTime? ReviewedAt { get; set; }
    }
}