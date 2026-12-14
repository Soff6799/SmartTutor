using Microsoft.EntityFrameworkCore;
using TutorApp.Data.Context;
using TutorApp.Entities;
using TutorApp.Entities.Enums;

namespace TutorApp.Services
{
    /// <summary>
    /// Сервис регистрации учеников и репетиторов.
    /// </summary>
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Конструктор сервиса регистрации.
        /// </summary>
        /// <param name="context">Контекст базы данных.</param>
        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<User> RegisterStudentAsync(string email, string password, string fullName, string grade, string goal)
        {
            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                FullName = fullName,
                Role = UserRole.Student,
                IsBlocked = false,
                CreatedBy = Guid.Empty,
                UpdatedBy = Guid.Empty
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var studentProfile = new StudentProfile
            {
                UserId = user.Id,
                Grade = grade,
                Goal = goal,
                CreatedBy = user.Id,
                UpdatedBy = user.Id
            };

            _context.StudentProfiles.Add(studentProfile);
            await _context.SaveChangesAsync();

            return user;
        }

        /// <inheritdoc/>
        public async Task<User> RegisterTeacherAsync(
            string email,
            string password,
            string fullName,
            string education,
            string specialty,
            int? graduationYear,
            int experienceYears,
            string bio,
            List<Guid> subjectIds)
        {
            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                FullName = fullName,
                Role = UserRole.Teacher,
                IsBlocked = false,
                CreatedBy = Guid.Empty,
                UpdatedBy = Guid.Empty
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var teacherProfile = new TeacherProfile
            {
                UserId = user.Id,
                Education = education,
                Specialty = specialty,
                GraduationYear = graduationYear,
                ExperienceYears = experienceYears,
                Bio = bio,
                Status = TeacherStatus.Pending,
                CreatedBy = user.Id,
                UpdatedBy = user.Id
            };

            _context.TeacherProfiles.Add(teacherProfile);
            await _context.SaveChangesAsync();

            foreach (var subjectId in subjectIds)
            {
                var teacherSubject = new Entities.Catalogs.TeacherSubject
                {
                    TeacherId = teacherProfile.Id,
                    SubjectId = subjectId,
                    PricePerHour = 0,
                    CreatedBy = user.Id,
                    UpdatedBy = user.Id
                };

                _context.TeacherSubjects.Add(teacherSubject);
            }

            await _context.SaveChangesAsync();
            return user;
        }
    }
}