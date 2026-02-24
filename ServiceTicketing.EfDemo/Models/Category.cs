namespace ServiceTicketing.EfDemo.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // ✅ Add this
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}