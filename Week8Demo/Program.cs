using Microsoft.EntityFrameworkCore;
using Week8Demo;

Console.WriteLine("=======================================================");
Console.WriteLine("  IT410 Week 8 – Entity Framework Core Relationships");
Console.WriteLine("=======================================================\n");

// Create (or update) the database schema
using var db = new AppDbContext();
db.Database.EnsureDeleted();   // start fresh each run for the demo
db.Database.EnsureCreated();

// ─────────────────────────────────────────────────────────────────────────────
// 1. ONE-TO-ONE  –  Student ↔ StudentProfile
// ─────────────────────────────────────────────────────────────────────────────
Console.WriteLine("── 1. One-to-One: Student ↔ StudentProfile ──────────────\n");

var studentsWithProfiles = db.Students
    .Include(s => s.Profile)
    .ToList();

foreach (var student in studentsWithProfiles)
{
    Console.WriteLine($"  Student : {student.FirstName} {student.LastName}  ({student.Email})");
    Console.WriteLine($"  Profile : Major={student.Profile?.Major}, GPA={student.Profile?.GPA}, " +
                      $"Enrolled={student.Profile?.EnrollmentDate:yyyy-MM-dd}");
    Console.WriteLine();
}

// ─────────────────────────────────────────────────────────────────────────────
// 2. ONE-TO-MANY  –  Course → Enrollments
// ─────────────────────────────────────────────────────────────────────────────
Console.WriteLine("── 2. One-to-Many: Course → Enrollments ─────────────────\n");

var coursesWithEnrollments = db.Courses
    .Include(c => c.Enrollments)
        .ThenInclude(e => e.Student)
    .ToList();

foreach (var course in coursesWithEnrollments)
{
    Console.WriteLine($"  Course: {course.CourseCode} – {course.Title} ({course.Credits} credits)");
    Console.WriteLine($"  Enrolled students ({course.Enrollments.Count}):");
    foreach (var enrollment in course.Enrollments)
    {
        Console.WriteLine($"    • {enrollment.Student.FirstName} {enrollment.Student.LastName}  Grade: {enrollment.Grade}");
    }
    Console.WriteLine();
}

// ─────────────────────────────────────────────────────────────────────────────
// 3. MANY-TO-MANY  –  Students ↔ Courses (via Enrollment)
// ─────────────────────────────────────────────────────────────────────────────
Console.WriteLine("── 3. Many-to-Many: Students ↔ Courses (via Enrollment) ─\n");

var studentsWithCourses = db.Students
    .Include(s => s.Enrollments)
        .ThenInclude(e => e.Course)
    .ToList();

foreach (var student in studentsWithCourses)
{
    Console.WriteLine($"  {student.FirstName} {student.LastName} is enrolled in:");
    foreach (var enrollment in student.Enrollments)
    {
        Console.WriteLine($"    • {enrollment.Course.CourseCode} – {enrollment.Course.Title}  (Grade: {enrollment.Grade})");
    }
    Console.WriteLine();
}

// ─────────────────────────────────────────────────────────────────────────────
// 4. ADD a new student with profile and enroll them in a course
// ─────────────────────────────────────────────────────────────────────────────
Console.WriteLine("── 4. Add new student, profile and enrollment ────────────\n");

var newStudent = new Week8Demo.Models.Student
{
    FirstName = "Diana",
    LastName  = "Prince",
    Email     = "diana@example.com",
    Profile   = new Week8Demo.Models.StudentProfile
    {
        Major          = "Software Engineering",
        EnrollmentDate = DateTime.Today,
        GPA            = 4.0
    },
    Enrollments = new List<Week8Demo.Models.Enrollment>
    {
        new() { CourseId = 1, Grade = null, EnrolledOn = DateTime.Today }
    }
};

db.Students.Add(newStudent);
db.SaveChanges();

Console.WriteLine($"  Added: {newStudent.FirstName} {newStudent.LastName} (StudentId = {newStudent.StudentId})");
Console.WriteLine($"  Profile major: {newStudent.Profile.Major}");
Console.WriteLine($"  Enrolled in CourseId=1\n");

// ─────────────────────────────────────────────────────────────────────────────
// 5. QUERY with projections – student names + their course count
// ─────────────────────────────────────────────────────────────────────────────
Console.WriteLine("── 5. Projection query: student course counts ────────────\n");

var summary = db.Students
    .Select(s => new
    {
        Name        = s.FirstName + " " + s.LastName,
        CourseCount = s.Enrollments.Count
    })
    .OrderByDescending(s => s.CourseCount)
    .ToList();

foreach (var row in summary)
{
    Console.WriteLine($"  {row.Name,-20} {row.CourseCount} course(s)");
}

Console.WriteLine("\n=======================================================");
Console.WriteLine("  Demo complete!");
Console.WriteLine("=======================================================");
