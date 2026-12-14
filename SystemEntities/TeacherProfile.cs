using System;
using TutorApp.Entities.Common;
using TutorApp.Entities.Enums;

namespace TutorApp.Entities
{
    /// <summary>
    /// Профиль репетитора с расширенной информацией и статусом модерации.
    /// </summary>
    public class TeacherProfile : BaseAuditEntity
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
        /// Краткая информация о себе.
        /// </summary>
        public string Bio { get; set; } = string.Empty;

        /// <summary>
        /// Описание опыта работы.
        /// </summary>
        public string Experience { get; set; } = string.Empty;

        /// <summary>
        /// Уровень образования (школа, бакалавр, магистр, аспирант, кандидат наук и т.д.).
        /// </summary>
        public string Education { get; set; } = string.Empty;

        /// <summary>
        /// Специальность по диплому.
        /// </summary>
        public string Specialty { get; set; } = string.Empty;

        /// <summary>
        /// Год окончания учебного заведения.
        /// </summary>
        public int? GraduationYear { get; set; }

        /// <summary>
        /// Стаж работы в годах.
        /// </summary>
        public int ExperienceYears { get; set; }

        /// <summary>
        /// Текущий статус прохождения модерации
        /// </summary>
        public TeacherStatus Status { get; set; } = TeacherStatus.Pending;

        /// <summary>
        /// Причина отклонения профиля (если статус Rejected)
        /// </summary>
        public string? RejectionReason { get; set; }

        /// <summary>
        /// Идентификатор администратора, проверившего профиль.
        /// </summary>
        public Guid? ReviewedBy { get; set; }

        /// <summary>
        /// Дата и время одобрения/отклонения профиля администратором.
        /// </summary>
        public DateTime? ReviewedAt { get; set; }
    }
}