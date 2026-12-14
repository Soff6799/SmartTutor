using TutorApp.Entities.Common;
using TutorApp.Entities;

namespace TutorApp.Entities.Catalogs
{
    /// <summary>
    /// Связь репетитора и предмета (многие ко многим) с указанием цены
    /// </summary>
    public class TeacherSubject : BaseAuditEntity
    {
        /// <summary>
        /// Идентификатор профиля репетитора
        /// </summary>
        public Guid TeacherId { get; set; }

        /// <summary>
        /// Навигационное свойство профиля репетитора
        /// </summary>
        public TeacherProfile Teacher { get; set; } = null!;

        /// <summary>
        /// Идентификатор предмета
        /// </summary>
        public Guid SubjectId { get; set; }

        /// <summary>
        /// Навигационное свойство предмета
        /// </summary>
        public Subject Subject { get; set; } = null!;

        /// <summary>
        /// Стоимость одного часа занятия
        /// </summary>
        public decimal PricePerHour { get; set; }
    }
}