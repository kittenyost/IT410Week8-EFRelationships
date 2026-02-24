using Microsoft.EntityFrameworkCore;
using Week8Demo.Models;

namespace Week8Demo;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<StudentProfile> StudentProfiles { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=week8demo.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── One-to-One: Student ↔ StudentProfile ────────────────────────────
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Profile)
            .WithOne(p => p.Student)
            .HasForeignKey<StudentProfile>(p => p.StudentId);

        // ── One-to-Many: Student → Enrollments ──────────────────────────────
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId);

        // ── One-to-Many: Course → Enrollments ───────────────────────────────
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId);

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasData(
            new Student { StudentId = 1, FirstName = "Alice",   LastName = "Smith",   Email = "alice@example.com"   },
            new Student { StudentId = 2, FirstName = "Bob",     LastName = "Jones",   Email = "bob@example.com"     },
            new Student { StudentId = 3, FirstName = "Charlie", LastName = "Brown",   Email = "charlie@example.com" }
        );

        modelBuilder.Entity<StudentProfile>().HasData(
            new StudentProfile { StudentProfileId = 1, StudentId = 1, Major = "Computer Science", EnrollmentDate = new DateTime(2023, 9, 1), GPA = 3.8 },
            new StudentProfile { StudentProfileId = 2, StudentId = 2, Major = "Information Technology", EnrollmentDate = new DateTime(2023, 9, 1), GPA = 3.5 },
            new StudentProfile { StudentProfileId = 3, StudentId = 3, Major = "Cybersecurity", EnrollmentDate = new DateTime(2024, 1, 15), GPA = 3.2 }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId = 1, CourseCode = "IT410", Title = "Database Programming",        Credits = 3 },
            new Course { CourseId = 2, CourseCode = "IT310", Title = "Web Development",             Credits = 3 },
            new Course { CourseId = 3, CourseCode = "IT420", Title = "Cloud Architecture",          Credits = 3 }
        );

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 1, Grade = "A",  EnrolledOn = new DateTime(2024, 1, 10) },
            new Enrollment { EnrollmentId = 2, StudentId = 1, CourseId = 2, Grade = "B+", EnrolledOn = new DateTime(2024, 1, 10) },
            new Enrollment { EnrollmentId = 3, StudentId = 2, CourseId = 1, Grade = "B",  EnrolledOn = new DateTime(2024, 1, 10) },
            new Enrollment { EnrollmentId = 4, StudentId = 2, CourseId = 3, Grade = "A-", EnrolledOn = new DateTime(2024, 1, 10) },
            new Enrollment { EnrollmentId = 5, StudentId = 3, CourseId = 2, Grade = "C+", EnrolledOn = new DateTime(2024, 1, 10) },
            new Enrollment { EnrollmentId = 6, StudentId = 3, CourseId = 3, Grade = "B-", EnrolledOn = new DateTime(2024, 1, 10) }
        );
    }
}
