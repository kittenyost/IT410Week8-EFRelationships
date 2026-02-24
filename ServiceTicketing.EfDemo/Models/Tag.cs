namespace ServiceTicketing.EfDemo.Models;

public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<TicketTag> TicketTags { get; set; } = new List<TicketTag>();
}