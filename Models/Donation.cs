namespace BloodBank.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public int DonorId { get; set; }
        public Donor? Donor { get; set; }
        public int Units { get; set; } = 1;
        public DateTime DonatedOn { get; set; } = DateTime.UtcNow;
    }
}
