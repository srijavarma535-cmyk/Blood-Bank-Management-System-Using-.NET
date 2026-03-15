using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BloodBank.Data;
using BloodBank.Models;

namespace BloodBank.Controllers
{
    [Authorize]
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        public RequestsController(ApplicationDbContext db, UserManager<IdentityUser> um){ _db=db; _um=um; }

        public IActionResult Index() => View(_db.Requests.OrderByDescending(r=>r.RequestedOn).ToList());

        [Authorize(Roles="Recipient")]
        public IActionResult Create() => View();

        [Authorize(Roles="Recipient")]
        [HttpPost]
        public async Task<IActionResult> Create(Request model)
        {
            var userId = _um.GetUserId(User)!;
            var rec = _db.Recipients.FirstOrDefault(r=>r.UserId==userId);
            model.RecipientId = rec?.Id;
            model.Status = "Pending";
            _db.Requests.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles="Admin")]
        [HttpPost]
        public async Task<IActionResult> SetStatus(int id, string status)
        {
            var req = await _db.Requests.FindAsync(id);
            if (req != null) { req.Status = status; await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
