namespace Week8Demo.Models;

// One-to-One: StudentProfile belongs to one Student
public class StudentProfile
{
    public int StudentProfileId { get; set; }
    public string Major { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public double GPA { get; set; }

    // Foreign key for one-to-one relationship
    public int StudentId { get; set; }

    // Navigation property back to Student
    public Student Student { get; set; } = null!;
}
