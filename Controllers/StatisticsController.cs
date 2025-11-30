using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Data;
using Microsoft.AspNetCore.Identity;
using BeFitApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace BeFitApp.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StatisticsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var exercises = await _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .Where(e => e.TrainingSession.UserId == userId)
                .ToListAsync();

            var stats = exercises
                .GroupBy(e => e.ExerciseType.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            ViewBag.TotalExercises = exercises.Count;
            ViewBag.ExerciseTypes = stats;
            ViewBag.MostExercised = exercises.GroupBy(e => e.ExerciseType.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            return View();
        }
    }
}
