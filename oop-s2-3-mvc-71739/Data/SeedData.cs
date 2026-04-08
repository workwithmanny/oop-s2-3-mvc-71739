using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Data;

public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Ensure database is created
        await context.Database.MigrateAsync();

        // Seed roles
        string[] roles = { "Admin", "Faculty", "Student" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Seed branches
        if (!context.Branches.Any())
        {
            var branch1 = new Branch { Name = "Dublin Campus", Address = "123 O'Connell Street, Dublin 1" };
            var branch2 = new Branch { Name = "Cork Campus", Address = "45 Patrick Street, Cork" };
            var branch3 = new Branch { Name = "Galway Campus", Address = "78 Shop Street, Galway" };

            context.Branches.AddRange(branch1, branch2, branch3);
            await context.SaveChangesAsync();

            // Seed courses
            var course1 = new Course
            {
                Name = "Computer Science BSc",
                BranchId = branch1.Id,
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2028, 6, 30)
            };
            var course2 = new Course
            {
                Name = "Business Studies BA",
                BranchId = branch1.Id,
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2028, 6, 30)
            };
            var course3 = new Course
            {
                Name = "Engineering BEng",
                BranchId = branch2.Id,
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2029, 6, 30)
            };
            var course4 = new Course
            {
                Name = "Arts & Humanities BA",
                BranchId = branch3.Id,
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2028, 6, 30)
            };

            context.Courses.AddRange(course1, course2, course3, course4);
            await context.SaveChangesAsync();

            // Seed users
            var adminUser = new IdentityUser { UserName = "admin@vgc.ie", Email = "admin@vgc.ie", EmailConfirmed = true };
            var facultyUser1 = new IdentityUser { UserName = "faculty1@vgc.ie", Email = "faculty1@vgc.ie", EmailConfirmed = true };
            var facultyUser2 = new IdentityUser { UserName = "faculty2@vgc.ie", Email = "faculty2@vgc.ie", EmailConfirmed = true };
            var studentUser1 = new IdentityUser { UserName = "student1@vgc.ie", Email = "student1@vgc.ie", EmailConfirmed = true };
            var studentUser2 = new IdentityUser { UserName = "student2@vgc.ie", Email = "student2@vgc.ie", EmailConfirmed = true };
            var studentUser3 = new IdentityUser { UserName = "student3@vgc.ie", Email = "student3@vgc.ie", EmailConfirmed = true };

            await userManager.CreateAsync(adminUser, "admin123");
            await userManager.CreateAsync(facultyUser1, "faculty123");
            await userManager.CreateAsync(facultyUser2, "faculty123");
            await userManager.CreateAsync(studentUser1, "student123");
            await userManager.CreateAsync(studentUser2, "student123");
            await userManager.CreateAsync(studentUser3, "student123");

            // Assign roles
            await userManager.AddToRoleAsync(adminUser, "Admin");
            await userManager.AddToRoleAsync(facultyUser1, "Faculty");
            await userManager.AddToRoleAsync(facultyUser2, "Faculty");
            await userManager.AddToRoleAsync(studentUser1, "Student");
            await userManager.AddToRoleAsync(studentUser2, "Student");
            await userManager.AddToRoleAsync(studentUser3, "Student");

            // Seed faculty profiles
            var facultyProfile1 = new FacultyProfile
            {
                IdentityUserId = facultyUser1.Id,
                Name = "Dr. Sarah Murphy",
                Email = facultyUser1.Email!,
                Phone = "+353-1-234-5678"
            };
            var facultyProfile2 = new FacultyProfile
            {
                IdentityUserId = facultyUser2.Id,
                Name = "Prof. John O'Brien",
                Email = facultyUser2.Email!,
                Phone = "+353-2-345-6789"
            };

            context.FacultyProfiles.AddRange(facultyProfile1, facultyProfile2);
            await context.SaveChangesAsync();

            // Seed student profiles
            var studentProfile1 = new StudentProfile
            {
                IdentityUserId = studentUser1.Id,
                Name = "Alice Kelly",
                Email = studentUser1.Email!,
                Phone = "+353-87-123-4567",
                Address = "10 Main St, Dublin",
                DateOfBirth = new DateTime(2000, 5, 15),
                StudentNumber = "STU001"
            };
            var studentProfile2 = new StudentProfile
            {
                IdentityUserId = studentUser2.Id,
                Name = "Bob Walsh",
                Email = studentUser2.Email!,
                Phone = "+353-87-234-5678",
                Address = "20 Church St, Cork",
                DateOfBirth = new DateTime(2001, 8, 22),
                StudentNumber = "STU002"
            };
            var studentProfile3 = new StudentProfile
            {
                IdentityUserId = studentUser3.Id,
                Name = "Carol Ryan",
                Email = studentUser3.Email!,
                Phone = "+353-87-345-6789",
                Address = "30 High St, Galway",
                DateOfBirth = new DateTime(2000, 12, 10),
                StudentNumber = "STU003"
            };

            context.StudentProfiles.AddRange(studentProfile1, studentProfile2, studentProfile3);
            await context.SaveChangesAsync();

            // Seed enrolments
            var enrolment1 = new CourseEnrolment
            {
                StudentProfileId = studentProfile1.Id,
                CourseId = course1.Id,
                EnrolDate = new DateTime(2025, 9, 1),
                Status = "Active"
            };
            var enrolment2 = new CourseEnrolment
            {
                StudentProfileId = studentProfile2.Id,
                CourseId = course1.Id,
                EnrolDate = new DateTime(2025, 9, 1),
                Status = "Active"
            };
            var enrolment3 = new CourseEnrolment
            {
                StudentProfileId = studentProfile3.Id,
                CourseId = course2.Id,
                EnrolDate = new DateTime(2025, 9, 1),
                Status = "Active"
            };

            context.CourseEnrolments.AddRange(enrolment1, enrolment2, enrolment3);
            await context.SaveChangesAsync();

            // Seed faculty-course assignments
            context.FacultyCourseAssignments.Add(new FacultyCourseAssignment
            {
                FacultyProfileId = facultyProfile1.Id,
                CourseId = course1.Id
            });
            context.FacultyCourseAssignments.Add(new FacultyCourseAssignment
            {
                FacultyProfileId = facultyProfile2.Id,
                CourseId = course2.Id
            });
            await context.SaveChangesAsync();

            // Seed assignments and results
            var assignment1 = new Assignment
            {
                CourseId = course1.Id,
                Title = "Programming Assignment 1",
                MaxScore = 100,
                DueDate = new DateTime(2025, 10, 15)
            };
            var assignment2 = new Assignment
            {
                CourseId = course1.Id,
                Title = "Database Design Project",
                MaxScore = 100,
                DueDate = new DateTime(2025, 11, 15)
            };

            context.Assignments.AddRange(assignment1, assignment2);
            await context.SaveChangesAsync();

            context.AssignmentResults.AddRange(
                new AssignmentResult { AssignmentId = assignment1.Id, StudentProfileId = studentProfile1.Id, Score = 85, Feedback = "Excellent work!" },
                new AssignmentResult { AssignmentId = assignment1.Id, StudentProfileId = studentProfile2.Id, Score = 72, Feedback = "Good effort, improve error handling" },
                new AssignmentResult { AssignmentId = assignment2.Id, StudentProfileId = studentProfile1.Id, Score = 90, Feedback = "Outstanding project" },
                new AssignmentResult { AssignmentId = assignment2.Id, StudentProfileId = studentProfile2.Id, Score = 68, Feedback = "Needs better documentation" }
            );
            await context.SaveChangesAsync();

            // Seed exams and results
            var exam1 = new Exam
            {
                CourseId = course1.Id,
                Title = "Mid-Term Exam",
                Date = new DateTime(2025, 11, 1),
                MaxScore = 100,
                ResultsReleased = true
            };
            var exam2 = new Exam
            {
                CourseId = course1.Id,
                Title = "Final Exam",
                Date = new DateTime(2026, 5, 15),
                MaxScore = 100,
                ResultsReleased = false
            };

            context.Exams.AddRange(exam1, exam2);
            await context.SaveChangesAsync();

            context.ExamResults.AddRange(
                new ExamResult { ExamId = exam1.Id, StudentProfileId = studentProfile1.Id, Score = 88, Grade = "A" },
                new ExamResult { ExamId = exam1.Id, StudentProfileId = studentProfile2.Id, Score = 75, Grade = "B" },
                new ExamResult { ExamId = exam2.Id, StudentProfileId = studentProfile1.Id, Score = 0, Grade = null },
                new ExamResult { ExamId = exam2.Id, StudentProfileId = studentProfile2.Id, Score = 0, Grade = null }
            );
            await context.SaveChangesAsync();

            // Seed attendance records
            context.AttendanceRecords.AddRange(
                new AttendanceRecord { CourseEnrolmentId = enrolment1.Id, WeekNumber = 1, SessionDate = new DateTime(2025, 9, 8), Present = true },
                new AttendanceRecord { CourseEnrolmentId = enrolment1.Id, WeekNumber = 2, SessionDate = new DateTime(2025, 9, 15), Present = true },
                new AttendanceRecord { CourseEnrolmentId = enrolment1.Id, WeekNumber = 3, SessionDate = new DateTime(2025, 9, 22), Present = false },
                new AttendanceRecord { CourseEnrolmentId = enrolment2.Id, WeekNumber = 1, SessionDate = new DateTime(2025, 9, 8), Present = true },
                new AttendanceRecord { CourseEnrolmentId = enrolment2.Id, WeekNumber = 2, SessionDate = new DateTime(2025, 9, 15), Present = true }
            );
            await context.SaveChangesAsync();
        }
    }
}
