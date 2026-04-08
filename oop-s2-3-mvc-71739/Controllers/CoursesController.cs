using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Controllers;

[Authorize(Roles = "Admin")]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CoursesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Courses
    public async Task<IActionResult> Index()
    {
        var courses = _context.Courses.Include(c => c.Branch);
        return View(await courses.ToListAsync());
    }

    // GET: Courses/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .Include(c => c.Branch)
            .Include(c => c.Enrolments)
                .ThenInclude(e => e.StudentProfile)
            .Include(c => c.Assignments)
            .Include(c => c.Exams)
            .Include(c => c.FacultyAssignments)
                .ThenInclude(fa => fa.FacultyProfile)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    // GET: Courses/Create
    public IActionResult Create()
    {
        ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name");
        return View();
    }

    // POST: Courses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,BranchId,StartDate,EndDate")] Course course)
    {
        if (ModelState.IsValid)
        {
            _context.Add(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", course.BranchId);
        return View(course);
    }

    // GET: Courses/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }
        ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", course.BranchId);
        return View(course);
    }

    // POST: Courses/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,BranchId,StartDate,EndDate")] Course course)
    {
        if (id != course.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(course);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(course.Id))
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
        ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", course.BranchId);
        return View(course);
    }

    // GET: Courses/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .Include(c => c.Branch)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    // POST: Courses/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Courses/AssignFaculty/5
    public async Task<IActionResult> AssignFaculty(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .Include(c => c.FacultyAssignments)
                .ThenInclude(fa => fa.FacultyProfile)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        ViewData["Course"] = course;
        ViewData["FacultyProfileId"] = new SelectList(_context.FacultyProfiles, "Id", "Name");
        return View();
    }

    // POST: Courses/AssignFaculty/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignFaculty(int id, int facultyProfileId)
    {
        var existingAssignment = await _context.FacultyCourseAssignments
            .FirstOrDefaultAsync(fca => fca.CourseId == id && fca.FacultyProfileId == facultyProfileId);

        if (existingAssignment == null)
        {
            var assignment = new FacultyCourseAssignment
            {
                CourseId = id,
                FacultyProfileId = facultyProfileId
            };
            _context.FacultyCourseAssignments.Add(assignment);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: Courses/RemoveFaculty/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFaculty(int id, int facultyProfileId)
    {
        var assignment = await _context.FacultyCourseAssignments
            .FirstOrDefaultAsync(fca => fca.CourseId == id && fca.FacultyProfileId == facultyProfileId);

        if (assignment != null)
        {
            _context.FacultyCourseAssignments.Remove(assignment);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private bool CourseExists(int id)
    {
        return _context.Courses.Any(e => e.Id == id);
    }
}
