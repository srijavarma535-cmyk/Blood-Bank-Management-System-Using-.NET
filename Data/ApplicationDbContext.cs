using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BloodBank.Models;

namespace BloodBank.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<Recipient> Recipients => Set<Recipient>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<InventoryItem> Inventory => Set<InventoryItem>();
        public DbSet<Request> Requests => Set<Request>();
    }
}
