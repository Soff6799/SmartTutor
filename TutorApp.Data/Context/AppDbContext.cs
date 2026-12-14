using Microsoft.EntityFrameworkCore;
using TutorApp.Entities.Catalogs;
using TutorApp.Entities.Common;
using TutorApp.Entities;

namespace TutorApp.Data.Context
{
    /// <summary>
    /// Контекст базы данных Entity Framework Core для PostgreSQL.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        /// <summary>
        /// Конструктор контекста БД.
        /// </summary>
        /// <param name="options">Параметры подключения к БД.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Port=5432;Database=TutorAppDb;Username=postgres;Password=ваш_пароль;");
            }
        }

        /// <summary>
        /// Таблица пользователей.
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Таблица профилей репетиторов.
        /// </summary>
        public DbSet<TeacherProfile> TeacherProfiles { get; set; }

        /// <summary>
        /// Таблица профилей учеников.
        /// </summary>
        public DbSet<StudentProfile> StudentProfiles { get; set; }

        /// <summary>
        /// Таблица предметов.
        /// </summary>
        public DbSet<Subject> Subjects { get; set; }

        /// <summary>
        /// Таблица связи репетиторов и предметов.
        /// </summary>
        public DbSet<TeacherSubject> TeacherSubjects { get; set; }

        /// <summary>
        /// Таблица заявок на связку ученик ↔ репетитор.
        /// </summary>
        public DbSet<PairRequest> PairRequests { get; set; }

        /// <summary>
        /// Настройка модели базы данных.
        /// </summary>
        /// <param name="modelBuilder">Построитель моделей.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<TeacherProfile>()
                .HasOne(tp => tp.User)
                .WithOne(u => u.TeacherProfile)
                .HasForeignKey<TeacherProfile>(tp => tp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentProfile>()
                .HasOne(sp => sp.User)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<StudentProfile>(sp => sp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeacherSubject>()
                .HasOne(ts => ts.Teacher)
                .WithMany()
                .HasForeignKey(ts => ts.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeacherSubject>()
                .HasOne(ts => ts.Subject)
                .WithMany()
                .HasForeignKey(ts => ts.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PairRequest>()
                .HasOne(pr => pr.Student)
                .WithMany()
                .HasForeignKey(pr => pr.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PairRequest>()
                .HasOne(pr => pr.Teacher)
                .WithMany()
                .HasForeignKey(pr => pr.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PairRequest>()
                .HasOne(pr => pr.Subject)
                .WithMany()
                .HasForeignKey(pr => pr.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        /// <summary>
        /// Заполнение базы данных начальными тестовыми данными.
        /// </summary>
        public void SeedData()
        {
            if (!Subjects.Any())
            {
                Subjects.AddRange(
                    new Subject { Name = "Математика", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Физика", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Информатика", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Английский язык", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Русский язык", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Химия", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Биология", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "История", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Обществознание", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty },
                    new Subject { Name = "Литература", CreatedBy = Guid.Empty, UpdatedBy = Guid.Empty }
                );
                SaveChanges();
            }

            if (!Users.Any(u => u.Role == Entities.Enums.UserRole.Admin))
            {
                var adminHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                Users.Add(new User
                {
                    Email = "admin@tutor.ru",
                    Phone = "+79990000000",
                    FullName = "Главный Администратор",
                    PasswordHash = adminHash,
                    Role = Entities.Enums.UserRole.Admin,
                    IsBlocked = false,
                    CreatedBy = Guid.Empty,
                    UpdatedBy = Guid.Empty
                });
                SaveChanges();
            }

            if (!Users.Any(u => u.Role == Entities.Enums.UserRole.Moderator))
            {
                string moderatorHash = BCrypt.Net.BCrypt.HashPassword("moderator123");
                Users.Add(new User
                {
                    Email = "moderator@tutor.ru",
                    Phone = "+79990000001",
                    FullName = "Иван Модератор",
                    PasswordHash = moderatorHash,
                    Role = Entities.Enums.UserRole.Moderator,
                    IsBlocked = false,
                    CreatedBy = Guid.Empty,
                    UpdatedBy = Guid.Empty
                });
                SaveChanges();
            }
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseAuditEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.DeletedAt = DateTime.UtcNow;
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}