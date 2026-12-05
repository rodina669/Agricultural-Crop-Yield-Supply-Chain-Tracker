using System.Security.Claims;
using CropManagement.DAL.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class NotificationsController : Controller
    {
        private readonly CropManagementDbContext _db;

        public NotificationsController(CropManagementDbContext db)
        {
            _db = db;
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The authenticated user has no identifier.");

        public async Task<IActionResult> Index()
        {
            var uid = CurrentUserId;
            var notifications = await _db.Notifications
                .Where(n => n.RecipientUserId == uid)
                .OrderByDescending(n => n.CreatedOn)
                .AsNoTracking()
                .ToListAsync();
            return View(notifications);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var uid = CurrentUserId;
            var notification = await _db.Notifications
                .FirstOrDefaultAsync(n => n.ID == id && n.RecipientUserId == uid);
            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var uid = CurrentUserId;
            var unread = await _db.Notifications
                .Where(n => n.RecipientUserId == uid && !n.IsRead)
                .ToListAsync();
            if (unread.Count > 0)
            {
                unread.ForEach(n => n.IsRead = true);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
