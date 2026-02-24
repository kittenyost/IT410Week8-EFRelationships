namespace Week8Demo.Models;

// Many-to-Many: Enrollment is the join entity between Student and Course
// It also carries additional data (Grade, EnrolledOn)
public class Enrollment
{
    public int EnrollmentId { get; set; }
    public string? Grade { get; set; }
    public DateTime EnrolledOn { get; set; }

    // Foreign keys
    public int StudentId { get; set; }
    public int CourseId { get; set; }

    // Navigation properties
    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
