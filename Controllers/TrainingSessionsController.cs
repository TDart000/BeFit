using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Data;
using BeFitApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace BeFitApp.Controllers
{
    [Authorize]
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TrainingSessionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var sessions = await _context.TrainingSessions
                .Where(ts => ts.UserId == userId)
                .Include(ts => ts.Exercises)
                .OrderByDescending(ts => ts.SessionDate)
                .ToListAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            var session = await _context.TrainingSessions
                .Include(ts => ts.Exercises).ThenInclude(e => e.ExerciseType)
                .FirstOrDefaultAsync(ts => ts.Id == id && ts.UserId == userId);
            if (session == null) return Forbid();
            return View(session);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SessionDate,DurationMinutes")] TrainingSession session)
        {
            var userId = _userManager.GetUserId(User);

            // DEBUG
            System.Diagnostics.Debug.WriteLine($"UserId zalogowanego użytkownika: {userId}");
            System.Diagnostics.Debug.WriteLine($"User.Identity.Name: {User.Identity?.Name}");

            if (string.IsNullOrEmpty(userId))
            {
                ViewBag.ErrorMessage = "Błąd: Nie można znaleźć UserId zalogowanego użytkownika!";
                return View(session);
            }

            session.UserId = userId;

            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values.SelectMany(x => x.Errors.Select(e => e.ErrorMessage)));
                ViewBag.ErrorMessage = $"Błąd walidacji: {errors}";
                return View(session);
            }

            try
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                var innerMsg = ex.InnerException?.Message ?? "Brak szczegółów";
                ViewBag.ErrorMessage = $"Błąd bazy danych: {innerMsg}";
                return View(session);
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException?.Message ?? "Brak szczegółów";
                ViewBag.ErrorMessage = $"Błąd zapisu: {ex.Message} | Szczegóły: {innerMsg}";
                return View(session);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            var session = await _context.TrainingSessions.FirstOrDefaultAsync(ts => ts.Id == id && ts.UserId == userId);
            if (session == null) return Forbid();
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SessionDate,DurationMinutes,UserId")] TrainingSession session)
        {
            if (id != session.Id) return NotFound();
            var userId = _userManager.GetUserId(User);
            if (session.UserId != userId) return Forbid();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(session);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Błąd edycji: {ex.Message}";
                    return View(session);
                }
            }
            return View(session);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            var session = await _context.TrainingSessions.FirstOrDefaultAsync(ts => ts.Id == id && ts.UserId == userId);
            if (session == null) return Forbid();
            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var session = await _context.TrainingSessions.FirstOrDefaultAsync(ts => ts.Id == id && ts.UserId == userId);
            if (session != null)
            {
                try
                {
                    _context.TrainingSessions.Remove(session);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Błąd usuwania: {ex.Message}";
                    return View("Delete", session);
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
