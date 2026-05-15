using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PorscheSite.Data;
using PorscheSite.Models;
using System.Security.Claims;

namespace PorscheSite.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // Load all comments grouped by car
            var comments = await _db.Comments
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var cars = CarData.Cars.Select(kvp => new CarWithCommentsViewModel
            {
                CarId = kvp.Key,
                CarName = kvp.Value.Name,
                ImageFile = kvp.Value.Image,
                Comments = comments
                    .Where(c => c.CarId == kvp.Key)
                    .Select(c => new CommentDisplayViewModel
                    {
                        Id = c.Id,
                        Text = c.Text,
                        AuthorName = c.User?.DisplayName ?? c.User?.Email ?? "Unknown",
                        CreatedAt = c.CreatedAt
                    }).ToList()
            }).ToList();

            return View(cars);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostComment(CommentViewModel model)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return RedirectToAction("Index", new { error = "Invalid comment" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var comment = new Comment
            {
                Text = model.Text,
                CarId = model.CarId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public IActionResult CarDetails(int id)
        {
            if (!CarData.Cars.TryGetValue(id, out var car))
                return NotFound();

            return View(new CarDetailsViewModel
            {
                CarId = id,
                CarName = car.Name,
                ImageFile = car.Image,
                FeaturesEn = car.FeaturesEn,
                BenefitsEn = car.BenefitsEn,
                FeaturesBg = car.FeaturesBg,
                BenefitsBg = car.BenefitsBg
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var comment = await _db.Comments.FindAsync(id);

            if (comment != null && comment.UserId == userId)
            {
                _db.Comments.Remove(comment);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Dashboard", "Account");
        }
    }
}
