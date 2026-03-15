namespace BloodBank.Models
{
    public class Donor
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public DateTime? LastDonationOn { get; set; }
        public decimal WeightKg { get; set; }
    }
}
