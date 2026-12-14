using TutorApp.Entities.Common;

namespace TutorApp.Entities.Catalogs
{
    /// <summary>
    /// Справочник предметов
    /// </summary>
    public class Subject : BaseAuditEntity
    {
        /// <summary>
        /// Наименование предмета
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Переопределение ToString для отображения названия в UI
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}