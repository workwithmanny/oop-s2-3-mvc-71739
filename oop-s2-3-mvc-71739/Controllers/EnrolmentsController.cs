using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Controllers;

[Authorize(Roles = "Admin")]
public class EnrolmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EnrolmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Enrolments
    public async Task<IActionResult> Index()
    {
        var enrolments = _context.CourseEnrolments
            .Include(c => c.Course)
            .Include(c => c.StudentProfile);
        return View(await enrolments.ToListAsync());
    }

    // GET: Enrolments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var courseEnrolment = await _context.CourseEnrolments
            .Include(c => c.Course)
            .Include(c => c.StudentProfile)
            .Include(c => c.AttendanceRecords)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (courseEnrolment == null)
        {
            return NotFound();
        }

        return View(courseEnrolment);
    }

    // GET: Enrolments/Create
    public IActionResult Create()
    {
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name");
        ViewData["StudentProfileId"] = new SelectList(_context.StudentProfiles, "Id", "Name");
        return View();
    }

    // POST: Enrolments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,StudentProfileId,CourseId,EnrolDate,Status")] CourseEnrolment courseEnrolment)
    {
        if (ModelState.IsValid)
        {
            _context.Add(courseEnrolment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", courseEnrolment.CourseId);
        ViewData["StudentProfileId"] = new SelectList(_context.StudentProfiles, "Id", "Name", courseEnrolment.StudentProfileId);
        return View(courseEnrolment);
    }

    // GET: Enrolments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var courseEnrolment = await _context.CourseEnrolments.FindAsync(id);
        if (courseEnrolment == null)
        {
            return NotFound();
        }
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", courseEnrolment.CourseId);
        ViewData["StudentProfileId"] = new SelectList(_context.StudentProfiles, "Id", "Name", courseEnrolment.StudentProfileId);
        return View(courseEnrolment);
    }

    // POST: Enrolments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,StudentProfileId,CourseId,EnrolDate,Status")] CourseEnrolment courseEnrolment)
    {
        if (id != courseEnrolment.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(courseEnrolment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseEnrolmentExists(courseEnrolment.Id))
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
        ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", courseEnrolment.CourseId);
        ViewData["StudentProfileId"] = new SelectList(_context.StudentProfiles, "Id", "Name", courseEnrolment.StudentProfileId);
        return View(courseEnrolment);
    }

    // GET: Enrolments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var courseEnrolment = await _context.CourseEnrolments
            .Include(c => c.Course)
            .Include(c => c.StudentProfile)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (courseEnrolment == null)
        {
            return NotFound();
        }

        return View(courseEnrolment);
    }

    // POST: Enrolments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var courseEnrolment = await _context.CourseEnrolments.FindAsync(id);
        if (courseEnrolment != null)
        {
            _context.CourseEnrolments.Remove(courseEnrolment);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Enrolments/Attendance/5
    public async Task<IActionResult> Attendance(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var courseEnrolment = await _context.CourseEnrolments
            .Include(c => c.Course)
            .Include(c => c.StudentProfile)
            .Include(c => c.AttendanceRecords)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (courseEnrolment == null)
        {
            return NotFound();
        }

        return View(courseEnrolment);
    }

    // POST: Enrolments/AddAttendance
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAttendance(int courseEnrolmentId, int weekNumber, DateTime sessionDate, bool present)
    {
        var attendance = new AttendanceRecord
        {
            CourseEnrolmentId = courseEnrolmentId,
            WeekNumber = weekNumber,
            SessionDate = sessionDate,
            Present = present
        };

        _context.AttendanceRecords.Add(attendance);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Attendance), new { id = courseEnrolmentId });
    }

    // POST: Enrolments/DeleteAttendance/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAttendance(int id, int courseEnrolmentId)
    {
        var attendance = await _context.AttendanceRecords.FindAsync(id);
        if (attendance != null)
        {
            _context.AttendanceRecords.Remove(attendance);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Attendance), new { id = courseEnrolmentId });
    }

    private bool CourseEnrolmentExists(int id)
    {
        return _context.CourseEnrolments.Any(e => e.Id == id);
    }
}
