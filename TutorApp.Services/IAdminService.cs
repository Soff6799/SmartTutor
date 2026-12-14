using TutorApp.Entities;
using TutorApp.Entities.Enums;

namespace TutorApp.Services
{
    /// <summary>
    /// Интерфейс сервиса администратора для модерации и управления
    /// </summary>
    public interface IAdminService
    {
        #region Модерация репетиторов

        /// <summary>
        /// Получить список всех заявок репетиторов на модерацию
        /// </summary>
        /// <returns>Список профилей репетиторов со статусом Pending</returns>
        Task<List<TeacherProfile>> GetPendingTeachersAsync();

        /// <summary>
        /// Получить профиль репетитора по идентификатору вместе с пользователем
        /// </summary>
        /// <param name="teacherProfileId">Идентификатор профиля</param>
        /// <returns>Профиль репетитора или null если не найден</returns>
        Task<TeacherProfile?> GetTeacherProfileByIdAsync(Guid teacherProfileId);

        /// <summary>
        /// Одобрить профиль репетитора
        /// </summary>
        /// <param name="teacherProfileId">Идентификатор профиля репетитора</param>
        /// <param name="adminId">Идентификатор администратора</param>
        Task ApproveTeacherAsync(Guid teacherProfileId, Guid adminId);

        /// <summary>
        /// Отклонить профиль репетитора с указанием причины
        /// </summary>
        /// <param name="teacherProfileId">Идентификатор профиля репетитора</param>
        /// <param name="adminId">Идентификатор администратора</param>
        /// <param name="reason">Причина отклонения</param>
        Task RejectTeacherAsync(Guid teacherProfileId, Guid adminId, string reason);

        #endregion

        #region Модерация связок ученик-репетитор

        /// <summary>
        /// Получить список всех заявок на связку
        /// </summary>
        /// <returns>Список заявок на связку со статусом Pending</returns>
        Task<List<PairRequest>> GetPendingPairRequestsAsync();

        /// <summary>
        /// Получить заявку на связку по идентификатору со всеми навигационными свойствами
        /// </summary>
        /// <param name="pairRequestId">Идентификатор заявки</param>
        /// <returns>Заявка на связку или null если не найдена</returns>
        Task<PairRequest?> GetPairRequestByIdAsync(Guid pairRequestId);

        /// <summary>
        /// Одобрить заявку на связку
        /// </summary>
        /// <param name="pairRequestId">Идентификатор заявки</param>
        /// <param name="adminId">Идентификатор администратора</param>
        Task ApprovePairRequestAsync(Guid pairRequestId, Guid adminId);

        /// <summary>
        /// Отклонить заявку на связку
        /// </summary>
        /// <param name="pairRequestId">Идентификатор заявки</param>
        /// <param name="adminId">Идентификатор администратора</param>
        /// <param name="reason">Причина отклонения</param>
        Task RejectPairRequestAsync(Guid pairRequestId, Guid adminId, string reason);

        #endregion

        #region Управление пользователями

        /// <summary>
        /// Получить всех пользователей с фильтрацией по роли
        /// </summary>
        /// <param name="role">Роль для фильтрации (опционально)</param>
        /// <param name="includeDeleted">Включать удалённых пользователей</param>
        /// <returns>Список пользователей</returns>
        Task<List<User>> GetAllUsersAsync(UserRole? role = null, bool includeDeleted = false);

        /// <summary>
        /// Получить пользователя по идентификатору
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <returns>Пользователь или null если не найден</returns>
        Task<User?> GetUserByIdAsync(Guid userId);

        /// <summary>
        /// Заблокировать пользователя
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        Task BlockUserAsync(Guid userId);

        /// <summary>
        /// Разблокировать пользователя
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        Task UnblockUserAsync(Guid userId);

        /// <summary>
        /// Удалить пользователя (мягкое удаление)
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        Task DeleteUserAsync(Guid userId);

        /// <summary>
        /// Обновить данные пользователя
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <param name="fullName">Новое ФИО</param>
        /// <param name="phone">Новый телефон</param>
        /// <param name="updatedBy">Идентификатор администратора, внесшего изменения</param>
        Task UpdateUserAsync(Guid userId, string fullName, string phone, Guid updatedBy);

        #endregion

        #region Управление предметами

        /// <summary>
        /// Получить все активные предметы
        /// </summary>
        /// <returns>Список предметов</returns>
        Task<List<Entities.Catalogs.Subject>> GetAllSubjectsAsync();

        /// <summary>
        /// Добавить новый предмет
        /// </summary>
        /// <param name="name">Название предмета</param>
        /// <param name="adminId">Идентификатор администратора</param>
        Task AddSubjectAsync(string name, Guid adminId);

        /// <summary>
        /// Удалить предмет (мягкое удаление)
        /// </summary>
        /// <param name="subjectId">Идентификатор предмета</param>
        Task DeleteSubjectAsync(Guid subjectId);

        #endregion
    }
}