namespace BloodBank.Models
{
    public class Recipient
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string BloodGroupNeeded { get; set; } = string.Empty;
        public string Hospital { get; set; } = string.Empty;
    }
}
