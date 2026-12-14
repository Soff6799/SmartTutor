namespace TutorApp.Entities.Enums
{
    /// <summary>
    /// Роли пользователей в системе
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Ученик
        /// </summary>
        Student = 1,

        /// <summary>
        /// Репетитор
        /// </summary>
        Teacher = 2,

        /// <summary>
        /// Администратор системы
        /// </summary>
        Admin = 3,

        /// <summary>
        /// Модератор доступ только к заявкам (репетиторы и связки)
        /// </summary>
        Moderator = 4

    }

    /// <summary>
    /// Статусы прохождения модерации профиля репетитора
    /// </summary>
    public enum TeacherStatus
    {
        /// <summary>
        /// Профиль находится на проверке у администратора
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Профиль одобрен и доступен для поиска
        /// </summary>
        Approved = 2,

        /// <summary>
        /// Профиль отклонён
        /// </summary>
        Rejected = 3
    }

    /// <summary>
    /// Статусы заявки на связку ученик - репетитор
    /// </summary>
    public enum PairRequestStatus
    {
        /// <summary>
        /// Заявка на рассмотрении
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Заявка одобрена администратором
        /// </summary>
        Approved = 2,

        /// <summary>
        /// Заявка отклонена
        /// </summary>
        Rejected = 3
    }
}