using Microsoft.EntityFrameworkCore;
using TutorApp.Data.Context;
using TutorApp.Entities;
using TutorApp.Entities.Enums;

namespace TutorApp.Services
{
    /// <summary>
    /// Сервис администратора для модерации заявок и управления пользователями
    /// </summary>
    public class AdminService : IAdminService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        /// <summary>
        /// Конструктор сервиса администратора
        /// </summary>
        /// <param name="contextFactory">Фабрика контекстов БД</param>
        public AdminService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        #region Модерация репетиторов

        /// <inheritdoc/>
        public async Task<List<TeacherProfile>> GetPendingTeachersAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.TeacherProfiles
                .Include(tp => tp.User)
                .Where(tp => tp.Status == TeacherStatus.Pending && tp.DeletedAt == null)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<TeacherProfile?> GetTeacherProfileByIdAsync(Guid teacherProfileId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.TeacherProfiles
                .Include(tp => tp.User)
                .FirstOrDefaultAsync(tp => tp.Id == teacherProfileId);
        }

        /// <inheritdoc/>
        public async Task ApproveTeacherAsync(Guid teacherProfileId, Guid adminId)
        {
            using var context = _contextFactory.CreateDbContext();
            var profile = await context.TeacherProfiles
                .FirstOrDefaultAsync(tp => tp.Id == teacherProfileId);

            if (profile != null)
            {
                profile.Status = TeacherStatus.Approved;
                profile.ReviewedBy = adminId;
                profile.ReviewedAt = DateTime.UtcNow;
                profile.UpdatedBy = adminId;
                await context.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task RejectTeacherAsync(Guid teacherProfileId, Guid adminId, string reason)
        {
            using var context = _contextFactory.CreateDbContext();
            var profile = await context.TeacherProfiles
                .FirstOrDefaultAsync(tp => tp.Id == teacherProfileId);

            if (profile != null)
            {
                profile.Status = TeacherStatus.Rejected;
                profile.RejectionReason = reason;
                profile.ReviewedBy = adminId;
                profile.ReviewedAt = DateTime.UtcNow;
                profile.UpdatedBy = adminId;
                await context.SaveChangesAsync();
            }
        }

        #endregion

        #region Модерация связок ученик-репетитор

        /// <inheritdoc/>
        public async Task<List<PairRequest>> GetPendingPairRequestsAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.PairRequests
                .Include(pr => pr.Student)
                .Include(pr => pr.Teacher)
                .Include(pr => pr.Subject)
                .Where(pr => pr.Status == PairRequestStatus.Pending && pr.DeletedAt == null)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<PairRequest?> GetPairRequestByIdAsync(Guid pairRequestId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.PairRequests
                .Include(pr => pr.Student)
                .Include(pr => pr.Teacher)
                .Include(pr => pr.Subject)
                .FirstOrDefaultAsync(pr => pr.Id == pairRequestId);
        }

        /// <inheritdoc/>
        public async Task ApprovePairRequestAsync(Guid pairRequestId, Guid adminId)
        {
            using var context = _contextFactory.CreateDbContext();
            var request = await context.PairRequests
                .FirstOrDefaultAsync(pr => pr.Id == pairRequestId);

            if (request != null)
            {
                request.Status = PairRequestStatus.Approved;
                request.ReviewedBy = adminId;
                request.ReviewedAt = DateTime.UtcNow;
                request.UpdatedBy = adminId;
                await context.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task RejectPairRequestAsync(Guid pairRequestId, Guid adminId, string reason)
        {
            using var context = _contextFactory.CreateDbContext();
            var request = await context.PairRequests
                .FirstOrDefaultAsync(pr => pr.Id == pairRequestId);

            if (request != null)
            {
                request.Status = PairRequestStatus.Rejected;
                request.RejectionReason = reason;
                request.ReviewedBy = adminId;
                request.ReviewedAt = DateTime.UtcNow;
                request.UpdatedBy = adminId;
                await context.SaveChangesAsync();
            }
        }

        #endregion

        #region Управление пользователями

        /// <inheritdoc/>
        public async Task<List<User>> GetAllUsersAsync(UserRole? role = null, bool includeDeleted = false)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Users.AsQueryable();

            if (!includeDeleted)
                query = query.Where(u => u.DeletedAt == null);

            if (role.HasValue)
                query = query.Where(u => u.Role == role.Value);

            return await query.ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        /// <inheritdoc/>
        public async Task BlockUserAsync(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null)
            {
                user.IsBlocked = true;
                user.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task UnblockUserAsync(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null)
            {
                user.IsBlocked = false;
                user.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task DeleteUserAsync(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null)
            {
                user.DeletedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task UpdateUserAsync(Guid userId, string fullName, string phone, Guid updatedBy)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null)
            {
                user.FullName = fullName;
                user.Phone = phone;
                user.UpdatedBy = updatedBy;
                user.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
        }

        #endregion

        #region Управление предметами

        /// <inheritdoc/>
        public async Task<List<Entities.Catalogs.Subject>> GetAllSubjectsAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Subjects
                .Where(s => s.DeletedAt == null)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task AddSubjectAsync(string name, Guid adminId)
        {
            using var context = _contextFactory.CreateDbContext();
            var subject = new Entities.Catalogs.Subject
            {
                Name = name,
                CreatedBy = adminId,
                UpdatedBy = adminId
            };

            context.Subjects.Add(subject);
            await context.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeleteSubjectAsync(Guid subjectId)
        {
            using var context = _contextFactory.CreateDbContext();
            var subject = await context.Subjects.FirstOrDefaultAsync(s => s.Id == subjectId);
            if (subject != null)
            {
                subject.DeletedAt = DateTime.UtcNow;
                subject.UpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
        }

        #endregion
    }
}