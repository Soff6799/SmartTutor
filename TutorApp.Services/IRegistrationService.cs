using TutorApp.Entities;

namespace TutorApp.Services
{
    /// <summary>
    /// Интерфейс сервиса регистрации учеников и репетиторов.
    /// </summary>
    public interface IRegistrationService
    {
        /// <summary>
        /// Регистрация ученика с минимальным набором данных.
        /// </summary>
        /// <param name="email">Email ученика.</param>
        /// <param name="password">Пароль.</param>
        /// <param name="fullName">ФИО ученика.</param>
        /// <param name="grade">Класс обучения.</param>
        /// <param name="goal">Цель обучения.</param>
        /// <returns>Созданный пользователь.</returns>
        Task<User> RegisterStudentAsync(string email, string password, string fullName, string grade, string goal);

        /// <summary>
        /// Регистрация репетитора с расширенными данными (требует модерации).
        /// </summary>
        /// <param name="email">Email репетитора.</param>
        /// <param name="password">Пароль.</param>
        /// <param name="fullName">ФИО репетитора.</param>
        /// <param name="education">Образование.</param>
        /// <param name="specialty">Специальность.</param>
        /// <param name="graduationYear">Год окончания.</param>
        /// <param name="experienceYears">Стаж работы.</param>
        /// <param name="bio">О себе.</param>
        /// <param name="subjectIds">Список идентификаторов преподаваемых предметов.</param>
        /// <param name="diplomaPath">Путь к файлу диплома (опционально).</param>
        /// <returns>Созданный пользователь.</returns>
        Task<User> RegisterTeacherAsync(
            string email,
            string password,
            string fullName,
            string education,
            string specialty,
            int? graduationYear,
            int experienceYears,
            string bio,
            List<Guid> subjectIds);
    }
}