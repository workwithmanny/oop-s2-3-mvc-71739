using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Controllers;

[Authorize(Roles = "Admin")]
public class ExamsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExamsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Exams
    public async Task<IActionResult> Index()
    {
        var exams = _context.Exams.Include(e => e.Course);
        return View(await exams.ToListAsync());
    }

    // GET: Exams/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var exam = await _context.Exams
            .Include(e => e.Course)
            .Include(e => e.Results)
                .ThenInclude(r => r.StudentProfile)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (exam == null)
        {
            return NotFound();
        }

        return View(exam);
    }

    // GET: Exams/Create
    public IActionResult Create()
    {
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name");
        return View();
    }

    // POST: Exams/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CourseId,Title,Date,MaxScore,ResultsReleased")] Exam exam)
    {
        if (ModelState.IsValid)
        {
            _context.Add(exam);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", exam.CourseId);
        return View(exam);
    }

    // GET: Exams/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var exam = await _context.Exams.FindAsync(id);
        if (exam == null)
        {
            return NotFound();
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", exam.CourseId);
        return View(exam);
    }

    // POST: Exams/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,CourseId,Title,Date,MaxScore,ResultsReleased")] Exam exam)
    {
        if (id != exam.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(exam);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ExamExists(exam.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", exam.CourseId);
        return View(exam);
    }

    // GET: Exams/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var exam = await _context.Exams
            .Include(e => e.Course)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (exam == null)
        {
            return NotFound();
        }

        return View(exam);
    }

    // POST: Exams/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exam = await _context.Exams.FindAsync(id);
        if (exam != null)
        {
            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Exams/Results/5
    public async Task<IActionResult> Results(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var exam = await _context.Exams
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam == null)
        {
            return NotFound();
        }

        var resultsWithStudents = await _context.ExamResults
            .Include(er => er.StudentProfile)
            .Where(er => er.ExamId == id)
            .ToListAsync();

        ViewData["Exam"] = exam;
        return View(resultsWithStudents);
    }

    // POST: Exams/AddResult
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddResult(int examId, int studentProfileId, int score, string? grade)
    {
        var exam = await _context.Exams.FindAsync(examId);
        if (exam == null)
        {
            return NotFound();
        }

        // Validate score
        if (score < 0 || score > exam.MaxScore)
        {
            ModelState.AddModelError("Score", $"Score must be between 0 and {exam.MaxScore}");
            return RedirectToAction(nameof(Results), new { id = examId });
        }

        var result = new ExamResult
        {
            ExamId = examId,
            StudentProfileId = studentProfileId,
            Score = score,
            Grade = grade
        };

        _context.ExamResults.Add(result);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Results), new { id = examId });
    }

    // POST: Exams/EditResult/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditResult(int id, int score, string? grade)
    {
        var result = await _context.ExamResults
            .Include(er => er.Exam)
            .FirstOrDefaultAsync(er => er.Id == id);

        if (result == null || result.Exam == null)
        {
            return NotFound();
        }

        // Validate score
        if (score < 0 || score > result.Exam.MaxScore)
        {
            ModelState.AddModelError("Score", $"Score must be between 0 and {result.Exam.MaxScore}");
            return RedirectToAction(nameof(Results), new { id = result.ExamId });
        }

        result.Score = score;
        result.Grade = grade;
        _context.Update(result);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Results), new { id = result.ExamId });
    }

    // POST: Exams/DeleteResult/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResult(int id)
    {
        var result = await _context.ExamResults.FindAsync(id);
        if (result != null)
        {
            var examId = result.ExamId;
            _context.ExamResults.Remove(result);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Results), new { id = examId });
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: Exams/ToggleRelease/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRelease(int id)
    {
        var exam = await _context.Exams.FindAsync(id);
        if (exam == null)
        {
            return NotFound();
        }

        exam.ResultsReleased = !exam.ResultsReleased;
        _context.Update(exam);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool ExamExists(int id)
    {
        return _context.Exams.Any(e => e.Id == id);
    }
}
