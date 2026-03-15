using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloodBank.Data;
using BloodBank.Models;

namespace BloodBank.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public InventoryController(ApplicationDbContext db) => _db = db;

        public IActionResult Index() => View(_db.Inventory.ToList());

        [Authorize(Roles = "Admin")]
        public IActionResult Manage() => View(_db.Inventory.ToList());

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Upsert(InventoryItem item)
        {
            if (item.Id == 0) _db.Inventory.Add(item);
            else _db.Inventory.Update(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }
    }
}
