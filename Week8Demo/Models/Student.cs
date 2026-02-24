namespace Week8Demo.Models;

// One-to-One: Student has one StudentProfile
// One-to-Many: Student has many Enrollments
public class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Navigation property: One-to-One
    public StudentProfile? Profile { get; set; }

    // Navigation property: One-to-Many (Student -> Enrollments)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
