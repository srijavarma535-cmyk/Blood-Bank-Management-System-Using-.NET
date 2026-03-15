namespace BloodBank.Models
{
    public class InventoryItem
    {
        public int Id { get; set; }
        public string BloodGroup { get; set; } = string.Empty;
        public int UnitsAvailable { get; set; }
    }
}
