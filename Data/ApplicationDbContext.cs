using Microsoft.EntityFrameworkCore;
using UCMS.Models;

namespace UCMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<CourseMaterial> CourseMaterials { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and cascading deletes if necessary

            // Message relationships (Multiple paths to User)
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Grade relationships
            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Lecturer)
                .WithMany(u => u.GradedSubmissions)
                .HasForeignKey(g => g.GradedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Course Lecturer relationship
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Lecturer)
                .WithMany(u => u.LecturedCourses)
                .HasForeignKey(c => c.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enrollment relationships
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Super Admin" },
                new Role { RoleId = 2, RoleName = "Lecturer" },
                new Role { RoleId = 3, RoleName = "Student" },
                new Role { RoleId = 4, RoleName = "Admin" }
            );

            // Seed Initial Super Admin User (Password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User { 
                    UserId = 99, 
                    FirstName = "System", 
                    LastName = "Admin", 
                    Email = "admin@ucms.com", 
                    PasswordHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", 
                    RoleId = 1, // Super Admin
                    IsActive = true, 
                    CreatedAt = new DateTime(2026, 1, 1) 
                }
            );
        }
    }
}
