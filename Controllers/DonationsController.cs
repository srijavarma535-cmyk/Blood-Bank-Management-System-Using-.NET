using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BloodBank.Data;
using BloodBank.Models;

namespace BloodBank.Controllers
{
    [Authorize(Roles="Donor")]
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        public DonationsController(ApplicationDbContext db, UserManager<IdentityUser> um){ _db=db; _um=um; }

        public IActionResult Create() => View(new Donation{ DonatedOn = DateTime.UtcNow, Units = 1 });

        [HttpPost]
        public async Task<IActionResult> Create(Donation d)
        {
            var userId = _um.GetUserId(User)!;
            var donor = _db.Donors.FirstOrDefault(x => x.UserId == userId);
            if (donor == null) return RedirectToAction("Index","Home"); // prompt to complete profile
            d.DonorId = donor.Id;
            _db.Donations.Add(d);

            var inv = _db.Inventory.FirstOrDefault(i => i.BloodGroup == donor.BloodGroup);
            if (inv == null) {
                inv = new InventoryItem{ BloodGroup = donor.BloodGroup, UnitsAvailable = d.Units };
                _db.Inventory.Add(inv);
            } else {
                inv.UnitsAvailable += d.Units;
                _db.Inventory.Update(inv);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("Index","Home");
        }
    }
}
