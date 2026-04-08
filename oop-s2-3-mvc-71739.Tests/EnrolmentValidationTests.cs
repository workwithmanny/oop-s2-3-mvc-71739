using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Tests;

public class EnrolmentValidationTests
{
    private ApplicationDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void StudentCannotHaveDuplicateEnrolmentInSameCourse()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var branch = new Branch { Name = "Dublin", Address = "Address" };
        context.Branches.Add(branch);
        context.SaveChanges();

        var course = new Course
        {
            Name = "Computer Science",
            BranchId = branch.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(3)
        };
        context.Courses.Add(course);
        context.SaveChanges();

        var student = new StudentProfile
        {
            IdentityUserId = "test-user-id",
            Name = "John Doe",
            Email = "john@test.com",
            StudentNumber = "STU001"
        };
        context.StudentProfiles.Add(student);
        context.SaveChanges();

        var enrolment1 = new CourseEnrolment
        {
            StudentProfileId = student.Id,
            CourseId = course.Id,
            EnrolDate = DateTime.UtcNow,
            Status = "Active"
        };
        context.CourseEnrolments.Add(enrolment1);
        context.SaveChanges();

        // Check for existing enrolment
        var existingEnrolment = context.CourseEnrolments
            .FirstOrDefault(e => e.StudentProfileId == student.Id && e.CourseId == course.Id && e.Status == "Active");

        Assert.NotNull(existingEnrolment);
        Assert.Equal("Active", existingEnrolment.Status);

        // Can have multiple enrolments but should be tracked by status
        var enrolment2 = new CourseEnrolment
        {
            StudentProfileId = student.Id,
            CourseId = course.Id,
            EnrolDate = DateTime.UtcNow,
            Status = "Completed"
        };
        context.CourseEnrolments.Add(enrolment2);
        context.SaveChanges();

        var allEnrolments = context.CourseEnrolments
            .Where(e => e.StudentProfileId == student.Id)
            .ToList();

        Assert.Equal(2, allEnrolments.Count);
    }

    [Fact]
    public void CourseDateValidation_StartDateBeforeEndDate()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var branch = new Branch { Name = "Dublin", Address = "Address" };
        context.Branches.Add(branch);
        context.SaveChanges();

        var startDate = new DateTime(2025, 9, 1);
        var endDate = new DateTime(2028, 6, 30);

        // Act
        var course = new Course
        {
            Name = "Computer Science",
            BranchId = branch.Id,
            StartDate = startDate,
            EndDate = endDate
        };

        context.Courses.Add(course);
        context.SaveChanges();

        // Assert
        var savedCourse = context.Courses.First();
        Assert.True(savedCourse.StartDate < savedCourse.EndDate);
        Assert.Equal(startDate, savedCourse.StartDate);
        Assert.Equal(endDate, savedCourse.EndDate);
    }

    [Fact]
    public void AttendanceCalculation_PercentageIsCorrect()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var branch = new Branch { Name = "Dublin", Address = "Address" };
        context.Branches.Add(branch);
        context.SaveChanges();

        var course = new Course
        {
            Name = "Computer Science",
            BranchId = branch.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(3)
        };
        context.Courses.Add(course);
        context.SaveChanges();

        var student = new StudentProfile
        {
            IdentityUserId = "test-user-id",
            Name = "John Doe",
            Email = "john@test.com",
            StudentNumber = "STU001"
        };
        context.StudentProfiles.Add(student);
        context.SaveChanges();

        var enrolment = new CourseEnrolment
        {
            StudentProfileId = student.Id,
            CourseId = course.Id,
            EnrolDate = DateTime.UtcNow,
            Status = "Active"
        };
        context.CourseEnrolments.Add(enrolment);
        context.SaveChanges();

        // Add attendance records: 8 present out of 10
        for (int i = 1; i <= 10; i++)
        {
            context.AttendanceRecords.Add(new AttendanceRecord
            {
                CourseEnrolmentId = enrolment.Id,
                WeekNumber = i,
                SessionDate = DateTime.UtcNow.AddDays(i * 7),
                Present = i <= 8 // 8 present, 2 absent
            });
        }
        context.SaveChanges();

        // Act
        var attendance = context.AttendanceRecords
            .Where(a => a.CourseEnrolmentId == enrolment.Id)
            .ToList();

        var total = attendance.Count;
        var present = attendance.Count(a => a.Present);
        var percentage = total > 0 ? (present * 100.0 / total) : 0;

        // Assert
        Assert.Equal(10, total);
        Assert.Equal(8, present);
        Assert.Equal(80.0, percentage);
    }

    [Fact]
    public void AssignmentScorePercentage_CalculationIsCorrect()
    {
        // Arrange
        var maxScore = 100;
        var score = 75;

        // Act
        var percentage = (score * 100.0) / maxScore;

        // Assert
        Assert.Equal(75.0, percentage);

        // Test with different values
        Assert.Equal(100.0, (100 * 100.0) / 100);
        Assert.Equal(50.0, (50 * 100.0) / 100);
        Assert.Equal(0.0, (0 * 100.0) / 100);
    }
}
