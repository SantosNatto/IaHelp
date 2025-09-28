namespace IaHelp.Core.Entities
{
    public class ConsentRecord
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string PolicyVersion { get; set; }
        public DateTime ConsentedAt { get; set; }
    }
}
