using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public StudentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Students (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var students = _context.StudentProfiles
            .Include(s => s.IdentityUser);
        return View(await students.ToListAsync());
    }

    // GET: Students/Details/5 (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles
            .Include(s => s.IdentityUser)
            .Include(s => s.Enrolments)
                .ThenInclude(e => e.Course)
            .Include(s => s.AssignmentResults)
                .ThenInclude(ar => ar.Assignment)
            .Include(s => s.ExamResults)
                .ThenInclude(er => er.Exam)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (studentProfile == null)
        {
            return NotFound();
        }

        return View(studentProfile);
    }

    // GET: Students/Create (Admin only)
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Students/Create (Admin only)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name,Email,Phone,Address,DateOfBirth,StudentNumber")] StudentProfile studentProfile, string password)
    {
        if (ModelState.IsValid)
        {
            // Create IdentityUser
            var user = new IdentityUser { UserName = studentProfile.Email, Email = studentProfile.Email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, password ?? "Student123!");

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Student");

                // Create StudentProfile
                studentProfile.IdentityUserId = user.Id;
                _context.Add(studentProfile);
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
        return View(studentProfile);
    }

    // GET: Students/Edit/5 (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles.FindAsync(id);
        if (studentProfile == null)
        {
            return NotFound();
        }
        return View(studentProfile);
    }

    // POST: Students/Edit/5 (Admin only)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,IdentityUserId,Name,Email,Phone,Address,DateOfBirth,StudentNumber")] StudentProfile studentProfile)
    {
        if (id != studentProfile.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(studentProfile);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentProfileExists(studentProfile.Id))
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
        return View(studentProfile);
    }

    // GET: Students/Delete/5 (Admin only)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles
            .Include(s => s.IdentityUser)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (studentProfile == null)
        {
            return NotFound();
        }

        return View(studentProfile);
    }

    // POST: Students/Delete/5 (Admin only)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var studentProfile = await _context.StudentProfiles.FindAsync(id);
        if (studentProfile != null)
        {
            // Delete the IdentityUser as well
            var user = await _userManager.FindByIdAsync(studentProfile.IdentityUserId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            _context.StudentProfiles.Remove(studentProfile);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Student self-service actions
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyProfile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles
            .Include(s => s.Enrolments)
                .ThenInclude(e => e.Course)
                    .ThenInclude(c => c.Branch)
            .FirstOrDefaultAsync(s => s.IdentityUserId == user.Id);

        if (studentProfile == null)
        {
            return NotFound();
        }

        return View(studentProfile);
    }

    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyEnrolments()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles
            .Include(s => s.Enrolments)
                .ThenInclude(e => e.Course)
                    .ThenInclude(c => c.Branch)
            .Include(s => s.Enrolments)
                .ThenInclude(e => e.AttendanceRecords)
            .FirstOrDefaultAsync(s => s.IdentityUserId == user.Id);

        if (studentProfile == null)
        {
            return NotFound();
        }

        return View(studentProfile);
    }

    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyGrades()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles
            .Include(s => s.AssignmentResults)
                .ThenInclude(ar => ar.Assignment)
                    .ThenInclude(a => a!.Course)
            .Include(s => s.ExamResults)
                .ThenInclude(er => er.Exam)
                    .ThenInclude(e => e!.Course)
            .FirstOrDefaultAsync(s => s.IdentityUserId == user.Id);

        if (studentProfile == null)
        {
            return NotFound();
        }

        return View(studentProfile);
    }

    // GET: Students/EditProfile (for students to edit their own profile)
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> EditProfile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var studentProfile = await _context.StudentProfiles
            .FirstOrDefaultAsync(s => s.IdentityUserId == user.Id);

        if (studentProfile == null)
        {
            return NotFound();
        }

        return View(studentProfile);
    }

    // POST: Students/EditProfile
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> EditProfile([Bind("Id,Name,Phone,Address,DateOfBirth")] StudentProfile studentProfile)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var existingProfile = await _context.StudentProfiles
            .FirstOrDefaultAsync(s => s.IdentityUserId == user.Id);

        if (existingProfile == null || existingProfile.Id != studentProfile.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            existingProfile.Name = studentProfile.Name;
            existingProfile.Phone = studentProfile.Phone;
            existingProfile.Address = studentProfile.Address;
            existingProfile.DateOfBirth = studentProfile.DateOfBirth;

            try
            {
                _context.Update(existingProfile);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentProfileExists(existingProfile.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(MyProfile));
        }
        return View(studentProfile);
    }

    private bool StudentProfileExists(int id)
    {
        return _context.StudentProfiles.Any(e => e.Id == id);
    }
}
