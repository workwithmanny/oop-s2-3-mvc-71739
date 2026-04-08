using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Controllers;

[Authorize(Roles = "Admin")]
public class AssignmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AssignmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Assignments
    public async Task<IActionResult> Index()
    {
        var assignments = _context.Assignments.Include(a => a.Course);
        return View(await assignments.ToListAsync());
    }

    // GET: Assignments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assignment = await _context.Assignments
            .Include(a => a.Course)
            .Include(a => a.Results)
                .ThenInclude(r => r.StudentProfile)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (assignment == null)
        {
            return NotFound();
        }

        return View(assignment);
    }

    // GET: Assignments/Create
    public IActionResult Create()
    {
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name");
        return View();
    }

    // POST: Assignments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CourseId,Title,MaxScore,DueDate")] Assignment assignment)
    {
        if (ModelState.IsValid)
        {
            _context.Add(assignment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", assignment.CourseId);
        return View(assignment);
    }

    // GET: Assignments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assignment = await _context.Assignments.FindAsync(id);
        if (assignment == null)
        {
            return NotFound();
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", assignment.CourseId);
        return View(assignment);
    }

    // POST: Assignments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,CourseId,Title,MaxScore,DueDate")] Assignment assignment)
    {
        if (id != assignment.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(assignment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AssignmentExists(assignment.Id))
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
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", assignment.CourseId);
        return View(assignment);
    }

    // GET: Assignments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assignment = await _context.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (assignment == null)
        {
            return NotFound();
        }

        return View(assignment);
    }

    // POST: Assignments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var assignment = await _context.Assignments.FindAsync(id);
        if (assignment != null)
        {
            _context.Assignments.Remove(assignment);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Assignments/Results/5
    public async Task<IActionResult> Results(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var assignment = await _context.Assignments
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assignment == null)
        {
            return NotFound();
        }

        // Get enrolled students who don't have results yet
        var enrolledStudentIds = await _context.CourseEnrolments
            .Where(e => e.CourseId == assignment.CourseId && e.Status == "Active")
            .Select(e => e.StudentProfileId)
            .ToListAsync();

        var resultsWithStudents = await _context.AssignmentResults
            .Include(ar => ar.StudentProfile)
            .Where(ar => ar.AssignmentId == id)
            .ToListAsync();

        ViewData["Assignment"] = assignment;
        ViewData["EnrolledStudentIds"] = enrolledStudentIds;
        return View(resultsWithStudents);
    }

    // POST: Assignments/AddResult
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddResult(int assignmentId, int studentProfileId, int score, string? feedback)
    {
        var assignment = await _context.Assignments.FindAsync(assignmentId);
        if (assignment == null)
        {
            return NotFound();
        }

        // Validate score
        if (score < 0 || score > assignment.MaxScore)
        {
            ModelState.AddModelError("Score", $"Score must be between 0 and {assignment.MaxScore}");
            return RedirectToAction(nameof(Results), new { id = assignmentId });
        }

        var result = new AssignmentResult
        {
            AssignmentId = assignmentId,
            StudentProfileId = studentProfileId,
            Score = score,
            Feedback = feedback
        };

        _context.AssignmentResults.Add(result);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Results), new { id = assignmentId });
    }

    // POST: Assignments/EditResult/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditResult(int id, int score, string? feedback)
    {
        var result = await _context.AssignmentResults
            .Include(ar => ar.Assignment)
            .FirstOrDefaultAsync(ar => ar.Id == id);

        if (result == null || result.Assignment == null)
        {
            return NotFound();
        }

        // Validate score
        if (score < 0 || score > result.Assignment.MaxScore)
        {
            ModelState.AddModelError("Score", $"Score must be between 0 and {result.Assignment.MaxScore}");
            return RedirectToAction(nameof(Results), new { id = result.AssignmentId });
        }

        result.Score = score;
        result.Feedback = feedback;
        _context.Update(result);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Results), new { id = result.AssignmentId });
    }

    // POST: Assignments/DeleteResult/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteResult(int id)
    {
        var result = await _context.AssignmentResults.FindAsync(id);
        if (result != null)
        {
            var assignmentId = result.AssignmentId;
            _context.AssignmentResults.Remove(result);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Results), new { id = assignmentId });
        }

        return RedirectToAction(nameof(Index));
    }

    private bool AssignmentExists(int id)
    {
        return _context.Assignments.Any(e => e.Id == id);
    }
}
