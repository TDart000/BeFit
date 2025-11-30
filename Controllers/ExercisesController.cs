using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Data;
using BeFitApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace BeFitApp.Controllers
{
    [Authorize]
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ExercisesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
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
            return View(exercises);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            var exercise = await _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);
            if (exercise == null) return Forbid();
            return View(exercise);
        }

        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            var sessions = await _context.TrainingSessions.Where(ts => ts.UserId == userId).ToListAsync();
            var types = await _context.ExerciseTypes.ToListAsync();

            ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(
                sessions.Select(s => new { s.Id, Display = s.SessionDate.ToString("dd.MM.yyyy HH:mm") }),
                "Id", "Display");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TrainingSessionId,ExerciseTypeId,Sets,Reps,Weight")] Exercise exercise)
        {
            var userId = _userManager.GetUserId(User);
            var session = await _context.TrainingSessions.FirstOrDefaultAsync(ts => ts.Id == exercise.TrainingSessionId && ts.UserId == userId);
            if (session == null) return Forbid();

            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values.SelectMany(x => x.Errors.Select(e => e.ErrorMessage)));
                ViewBag.ErrorMessage = $"Błąd walidacji: {errors}";
                var types = await _context.ExerciseTypes.ToListAsync();
                var sessions = await _context.TrainingSessions.Where(ts => ts.UserId == userId).ToListAsync();
                ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name");
                ViewData["TrainingSessionId"] = new SelectList(
                    sessions.Select(s => new { s.Id, Display = s.SessionDate.ToString("dd.MM.yyyy HH:mm") }),
                    "Id", "Display");
                return View(exercise);
            }

            try
            {
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "TrainingSessions", new { id = exercise.TrainingSessionId });
            }
            catch (DbUpdateException ex)
            {
                var innerMsg = ex.InnerException?.Message ?? "Brak szczegółów";
                ViewBag.ErrorMessage = $"Błąd bazy danych: {innerMsg}";
                var types = await _context.ExerciseTypes.ToListAsync();
                var sessions = await _context.TrainingSessions.Where(ts => ts.UserId == userId).ToListAsync();
                ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name");
                ViewData["TrainingSessionId"] = new SelectList(
                    sessions.Select(s => new { s.Id, Display = s.SessionDate.ToString("dd.MM.yyyy HH:mm") }),
                    "Id", "Display");
                return View(exercise);
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException?.Message ?? "Brak szczegółów";
                ViewBag.ErrorMessage = $"Błąd: {ex.Message} | Szczegóły: {innerMsg}";
                var types = await _context.ExerciseTypes.ToListAsync();
                var sessions = await _context.TrainingSessions.Where(ts => ts.UserId == userId).ToListAsync();
                ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name");
                ViewData["TrainingSessionId"] = new SelectList(
                    sessions.Select(s => new { s.Id, Display = s.SessionDate.ToString("dd.MM.yyyy HH:mm") }),
                    "Id", "Display");
                return View(exercise);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            var exercise = await _context.Exercises
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);
            if (exercise == null) return Forbid();

            var types = await _context.ExerciseTypes.ToListAsync();
            ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name", exercise.ExerciseTypeId);
            return View(exercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TrainingSessionId,ExerciseTypeId,Sets,Reps,Weight")] Exercise exercise)
        {
            if (id != exercise.Id) return NotFound();
            var userId = _userManager.GetUserId(User);
            var original = await _context.Exercises
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);
            if (original == null) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    original.Sets = exercise.Sets;
                    original.Reps = exercise.Reps;
                    original.Weight = exercise.Weight;
                    original.ExerciseTypeId = exercise.ExerciseTypeId;
                    _context.Update(original);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Details", "TrainingSessions", new { id = original.TrainingSessionId });
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Błąd edycji: {ex.Message}";
                    var types = await _context.ExerciseTypes.ToListAsync();
                    ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name", exercise.ExerciseTypeId);
                    return View(exercise);
                }
            }
            return View(exercise);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            var exercise = await _context.Exercises
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);
            if (exercise == null) return Forbid();
            return View(exercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var exercise = await _context.Exercises
                .Include(e => e.TrainingSession)
                .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);
            if (exercise != null)
            {
                try
                {
                    var sessionId = exercise.TrainingSessionId;
                    _context.Exercises.Remove(exercise);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Details", "TrainingSessions", new { id = sessionId });
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Błąd usuwania: {ex.Message}";
                    return View("Delete", exercise);
                }
            }
            return Forbid();
        }
    }
}
