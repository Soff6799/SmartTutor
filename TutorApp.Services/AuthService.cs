using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TutorApp.Data.Context;
using TutorApp.Entities;
using TutorApp.Entities.Enums;

namespace TutorApp.Services
{
    /// <summary>
    /// Сервис аутентификации и регистрации пользователей
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        /// <summary>
        /// Конструктор сервиса аутентификации
        /// </summary>
        /// <param name="contextFactory">Фабрика контекстов БД</param>
        public AuthService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <inheritdoc/>
        public async Task<User?> LoginAsync(string email, string password)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.DeletedAt == null);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            if (user.IsBlocked)
                return null;

            return user;
        }

        /// <inheritdoc/>
        public async Task<LoginResult> LoginWithRoleCheckAsync(string email, string password)
        {
            using var context = _contextFactory.CreateDbContext();

            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.DeletedAt == null);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return new LoginResult
                {
                    Success = false,
                    ErrorMessage = "Неверный email или пароль, либо пользователь заблокирован."
                };
            }

            if (user.Role == UserRole.Teacher)
            {
                var teacherProfile = await context.TeacherProfiles
                    .FirstOrDefaultAsync(tp => tp.UserId == user.Id);

                if (teacherProfile == null || teacherProfile.Status == TeacherStatus.Pending)
                {
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = "Ваша заявка на регистрацию ещё находится на рассмотрении администратора."
                    };
                }

                if (teacherProfile.Status == TeacherStatus.Rejected)
                {
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = $"Ваша заявка отклонена.\nПричина: {teacherProfile.RejectionReason}"
                    };
                }
            }

            return new LoginResult
            {
                Success = true,
                User = user
            };
        }

        /// <inheritdoc/>
        public async Task<User> RegisterAsync(string email, string password, string fullName, UserRole role)
        {
            using var context = _contextFactory.CreateDbContext();

            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                FullName = fullName,
                Role = role,
                IsBlocked = false,
                CreatedBy = Guid.Empty,
                UpdatedBy = Guid.Empty
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        /// <inheritdoc/>
        public async Task<bool> IsEmailExistsAsync(string email)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users.AnyAsync(u => u.Email == email && u.DeletedAt == null);
        }

        /// <inheritdoc/>
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }

        /// <inheritdoc/>
        public bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }
    }
}