namespace BloodBank.Models
{
    public class Request
    {
        public int Id { get; set; }
        public int? RecipientId { get; set; }
        public Recipient? Recipient { get; set; }
        public string BloodGroup { get; set; } = string.Empty;
        public int UnitsRequested { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RequestedOn { get; set; } = DateTime.UtcNow;
    }
}
