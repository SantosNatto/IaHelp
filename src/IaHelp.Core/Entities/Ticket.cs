namespace IaHelp.Core.Entities
{
    public class Ticket
    {
        public Guid Id { get; set; }
        public string Title { get; set; }    // título breve
        public string Description { get; set; }
        public Guid RequesterId { get; set; }
        public Guid? TechnicianId { get; set; }
        public int Priority { get; set; }    // 1=Alta, 2=Média, 3=Baixa
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
