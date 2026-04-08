using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Controllers;

[Authorize(Roles = "Admin,Faculty")]
public class FacultyController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public FacultyController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Admin Actions

    // GET: Faculty (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var faculty = _context.FacultyProfiles
            .Include(f => f.IdentityUser)
            .Include(f => f.CourseAssignments)
                .ThenInclude(ca => ca.Course);
        return View(await faculty.ToListAsync());
    }

    // GET: Faculty/Details/5 (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .Include(f => f.IdentityUser)
            .Include(f => f.CourseAssignments)
                .ThenInclude(ca => ca.Course)
                    .ThenInclude(c => c!.Branch)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        return View(facultyProfile);
    }

    // GET: Faculty/Create (Admin only)
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Faculty/Create (Admin only)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name,Email,Phone")] FacultyProfile facultyProfile, string password)
    {
        if (ModelState.IsValid)
        {
            // Create IdentityUser
            var user = new IdentityUser { UserName = facultyProfile.Email, Email = facultyProfile.Email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, password ?? "Faculty123!");

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Faculty");

                // Create FacultyProfile
                facultyProfile.IdentityUserId = user.Id;
                _context.Add(facultyProfile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
        }
        return View(facultyProfile);
    }

    // GET: Faculty/Edit/5 (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles.FindAsync(id);
        if (facultyProfile == null)
        {
            return NotFound();
        }
        return View(facultyProfile);
    }

    // POST: Faculty/Edit/5 (Admin only)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,IdentityUserId,Name,Email,Phone")] FacultyProfile facultyProfile)
    {
        if (id != facultyProfile.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(facultyProfile);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacultyProfileExists(facultyProfile.Id))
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
        return View(facultyProfile);
    }

    // GET: Faculty/Delete/5 (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .Include(f => f.IdentityUser)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        return View(facultyProfile);
    }

    // POST: Faculty/Delete/5 (Admin only)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var facultyProfile = await _context.FacultyProfiles.FindAsync(id);
        if (facultyProfile != null)
        {
            // Delete the IdentityUser as well
            var user = await _userManager.FindByIdAsync(facultyProfile.IdentityUserId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            _context.FacultyProfiles.Remove(facultyProfile);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Faculty Self-Service Actions

    [Authorize(Roles = "Faculty")]
    public async Task<IActionResult> MyCourses()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .Include(f => f.CourseAssignments)
                .ThenInclude(ca => ca.Course)
                    .ThenInclude(c => c!.Branch)
            .Include(f => f.CourseAssignments)
                .ThenInclude(ca => ca.Course)
                    .ThenInclude(c => c!.Enrolments)
            .FirstOrDefaultAsync(f => f.IdentityUserId == user.Id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        return View(facultyProfile);
    }

    [Authorize(Roles = "Faculty")]
    public async Task<IActionResult> MyStudents(int? courseId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .FirstOrDefaultAsync(f => f.IdentityUserId == user.Id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        // Get courses assigned to this faculty
        var facultyCourseIds = await _context.FacultyCourseAssignments
            .Where(fca => fca.FacultyProfileId == facultyProfile.Id)
            .Select(fca => fca.CourseId)
            .ToListAsync();

        // Get students enrolled in those courses
        var enrolments = await _context.CourseEnrolments
            .Include(e => e.StudentProfile)
            .Include(e => e.Course)
            .Where(e => facultyCourseIds.Contains(e.CourseId) && e.Status == "Active")
            .ToListAsync();

        if (courseId.HasValue)
        {
            enrolments = enrolments.Where(e => e.CourseId == courseId.Value).ToList();
        }

        ViewData["FacultyId"] = facultyProfile.Id;
        return View(enrolments);
    }

    [Authorize(Roles = "Faculty")]
    public async Task<IActionResult> StudentDetails(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .FirstOrDefaultAsync(f => f.IdentityUserId == user.Id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        // Get courses assigned to this faculty
        var facultyCourseIds = await _context.FacultyCourseAssignments
            .Where(fca => fca.FacultyProfileId == facultyProfile.Id)
            .Select(fca => fca.CourseId)
            .ToListAsync();

        var studentProfile = await _context.StudentProfiles
            .Include(s => s.Enrolments)
                .ThenInclude(e => e.Course)
            .Include(s => s.AssignmentResults)
                .ThenInclude(ar => ar.Assignment)
                    .ThenInclude(a => a!.Course)
            .Include(s => s.ExamResults)
                .ThenInclude(er => er.Exam)
                    .ThenInclude(e => e!.Course)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (studentProfile == null)
        {
            return NotFound();
        }

        // Filter to only show courses this faculty teaches
        studentProfile.Enrolments = studentProfile.Enrolments
            .Where(e => facultyCourseIds.Contains(e.CourseId))
            .ToList();
        studentProfile.AssignmentResults = studentProfile.AssignmentResults
            .Where(ar => ar.Assignment != null && facultyCourseIds.Contains(ar.Assignment.CourseId))
            .ToList();
        studentProfile.ExamResults = studentProfile.ExamResults
            .Where(er => er.Exam != null && facultyCourseIds.Contains(er.Exam.CourseId))
            .ToList();

        return View(studentProfile);
    }

    [Authorize(Roles = "Faculty")]
    public async Task<IActionResult> Gradebook(int? courseId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .FirstOrDefaultAsync(f => f.IdentityUserId == user.Id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        // Get courses assigned to this faculty
        var courses = await _context.FacultyCourseAssignments
            .Where(fca => fca.FacultyProfileId == facultyProfile.Id)
            .Select(fca => fca.Course)
            .ToListAsync();

        Course? selectedCourse = null;
        List<Assignment> assignments = new List<Assignment>();
        List<CourseEnrolment> enrolments = new List<CourseEnrolment>();

        if (courseId.HasValue)
        {
            selectedCourse = courses.FirstOrDefault(c => c!.Id == courseId.Value);
            if (selectedCourse != null)
            {
                assignments = await _context.Assignments
                    .Where(a => a.CourseId == courseId.Value)
                    .ToListAsync();

                enrolments = await _context.CourseEnrolments
                    .Include(e => e.StudentProfile)
                    .Where(e => e.CourseId == courseId.Value && e.Status == "Active")
                    .ToListAsync();
            }
        }

        ViewData["Courses"] = courses;
        ViewData["SelectedCourse"] = selectedCourse;
        ViewData["Assignments"] = assignments;

        return View(enrolments);
    }

    [Authorize(Roles = "Faculty")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnterGrade(int studentProfileId, int assignmentId, int score, string? feedback)
    {
        var assignment = await _context.Assignments.FindAsync(assignmentId);
        if (assignment == null)
        {
            return NotFound();
        }

        // Validate score is within range
        if (score < 0 || score > assignment.MaxScore)
        {
            ModelState.AddModelError("Score", $"Score must be between 0 and {assignment.MaxScore}");
            return RedirectToAction(nameof(Gradebook), new { courseId = assignment.CourseId });
        }

        // Check if result already exists
        var existingResult = await _context.AssignmentResults
            .FirstOrDefaultAsync(ar => ar.StudentProfileId == studentProfileId && ar.AssignmentId == assignmentId);

        if (existingResult != null)
        {
            existingResult.Score = score;
            existingResult.Feedback = feedback;
            _context.Update(existingResult);
        }
        else
        {
            var result = new AssignmentResult
            {
                StudentProfileId = studentProfileId,
                AssignmentId = assignmentId,
                Score = score,
                Feedback = feedback
            };
            _context.AssignmentResults.Add(result);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Gradebook), new { courseId = assignment.CourseId });
    }

    [Authorize(Roles = "Faculty")]
    public async Task<IActionResult> EnterExamGrade(int? examId)
    {
        if (examId == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var facultyProfile = await _context.FacultyProfiles
            .FirstOrDefaultAsync(f => f.IdentityUserId == user.Id);

        if (facultyProfile == null)
        {
            return NotFound();
        }

        var exam = await _context.Exams
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == examId);

        if (exam == null)
        {
            return NotFound();
        }

        // Check if faculty is assigned to this course
        var isAssigned = await _context.FacultyCourseAssignments
            .AnyAsync(fca => fca.FacultyProfileId == facultyProfile.Id && fca.CourseId == exam.CourseId);

        if (!isAssigned && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var enrolments = await _context.CourseEnrolments
            .Include(e => e.StudentProfile)
                .ThenInclude(s => s.ExamResults)
            .Where(e => e.CourseId == exam.CourseId && e.Status == "Active")
            .ToListAsync();

        ViewData["Exam"] = exam;
        return View(enrolments);
    }

    [Authorize(Roles = "Faculty")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnterExamGrade(int studentProfileId, int examId, int score, string? grade)
    {
        var exam = await _context.Exams.FindAsync(examId);
        if (exam == null)
        {
            return NotFound();
        }

        // Validate score is within range
        if (score < 0 || score > exam.MaxScore)
        {
            ModelState.AddModelError("Score", $"Score must be between 0 and {exam.MaxScore}");
            return RedirectToAction(nameof(EnterExamGrade), new { examId });
        }

        // Check if result already exists
        var existingResult = await _context.ExamResults
            .FirstOrDefaultAsync(er => er.StudentProfileId == studentProfileId && er.ExamId == examId);

        if (existingResult != null)
        {
            existingResult.Score = score;
            existingResult.Grade = grade;
            _context.Update(existingResult);
        }
        else
        {
            var result = new ExamResult
            {
                StudentProfileId = studentProfileId,
                ExamId = examId,
                Score = score,
                Grade = grade
            };
            _context.ExamResults.Add(result);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(EnterExamGrade), new { examId });
    }

    private bool FacultyProfileExists(int id)
    {
        return _context.FacultyProfiles.Any(e => e.Id == id);
    }
}
