
using Microsoft.EntityFrameworkCore;
using StudentRecords.API.Models;

namespace StudentRecords.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<AcademicRecord> AcademicRecords =>
            Set<AcademicRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Each user's email address must be unique.
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Store date of birth as SQL Server DATE.
            modelBuilder.Entity<User>()
                .Property(u => u.DOB)
                .HasColumnType("date");

            // Only Student and Teacher roles are permitted.
            modelBuilder.Entity<User>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Users_Designation",
                    "[Designation] IN ('Student', 'Teacher')"));

            // Store marks with two decimal places.
            modelBuilder.Entity<AcademicRecord>()
                .Property(r => r.Marks)
                .HasPrecision(5, 2);

            // Marks must be between 0 and 100.
            modelBuilder.Entity<AcademicRecord>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_AcademicRecords_Marks",
                    "[Marks] >= 0 AND [Marks] <= 100"));

            // One student can have multiple academic records.
            modelBuilder.Entity<AcademicRecord>()
                .HasOne(r => r.Student)
                .WithMany(u => u.AcademicRecords)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
