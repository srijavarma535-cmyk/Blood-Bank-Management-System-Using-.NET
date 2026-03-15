using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloodBank.Data;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var totals = new {
                Units = await _db.Inventory.SumAsync(i => (int?)i.UnitsAvailable) ?? 0,
                Pending = await _db.Requests.CountAsync(r => r.Status == "Pending"),
                Donors = await _db.Donors.CountAsync(),
                Hospitals = await _db.Recipients.Select(r => r.Hospital).Distinct().CountAsync()
            };
            return View(totals);
        }
    }
}
