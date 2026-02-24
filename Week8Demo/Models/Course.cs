namespace Week8Demo.Models;

// One-to-Many: Course has many Enrollments
public class Course
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Credits { get; set; }

    // Navigation property: One-to-Many (Course -> Enrollments)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
