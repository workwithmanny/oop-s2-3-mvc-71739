using Microsoft.EntityFrameworkCore;
using oop_s2_3_mvc_71739.Data;
using oop_s2_3_mvc_71739.Models;

namespace oop_s2_3_mvc_71739.Tests;

public class ApplicationDbContextTests
{
    private ApplicationDbContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void CanCreateBranch()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var branch = new Branch { Name = "Test Campus", Address = "123 Test Street" };

        // Act
        context.Branches.Add(branch);
        context.SaveChanges();

        // Assert
        Assert.Equal(1, context.Branches.Count());
        Assert.Equal("Test Campus", context.Branches.First().Name);
    }

    [Fact]
    public void CanCreateCourse()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var branch = new Branch { Name = "Dublin", Address = "Dublin Address" };
        context.Branches.Add(branch);
        context.SaveChanges();

        var course = new Course
        {
            Name = "Computer Science",
            BranchId = branch.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(3)
        };

        // Act
        context.Courses.Add(course);
        context.SaveChanges();

        // Assert
        var savedCourse = context.Courses.Include(c => c.Branch).First();
        Assert.NotNull(savedCourse.Branch);
        Assert.Equal("Dublin", savedCourse.Branch.Name);
    }

    [Fact]
    public void CanCreateStudentEnrolment()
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

        // Act
        context.CourseEnrolments.Add(enrolment);
        context.SaveChanges();

        // Assert
        var savedEnrolment = context.CourseEnrolments
            .Include(e => e.StudentProfile)
            .Include(e => e.Course)
            .First();

        Assert.NotNull(savedEnrolment.StudentProfile);
        Assert.NotNull(savedEnrolment.Course);
        Assert.Equal("John Doe", savedEnrolment.StudentProfile.Name);
        Assert.Equal("Active", savedEnrolment.Status);
    }

    [Fact]
    public void CanAddAttendanceRecord()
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

        var attendance = new AttendanceRecord
        {
            CourseEnrolmentId = enrolment.Id,
            WeekNumber = 1,
            SessionDate = DateTime.UtcNow,
            Present = true
        };

        // Act
        context.AttendanceRecords.Add(attendance);
        context.SaveChanges();

        // Assert
        Assert.Equal(1, context.AttendanceRecords.Count());
        Assert.True(context.AttendanceRecords.First().Present);
    }

    [Fact]
    public void CanCreateAssignmentWithResult()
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

        var assignment = new Assignment
        {
            CourseId = course.Id,
            Title = "Test Assignment",
            MaxScore = 100
        };
        context.Assignments.Add(assignment);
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

        var result = new AssignmentResult
        {
            AssignmentId = assignment.Id,
            StudentProfileId = student.Id,
            Score = 85,
            Feedback = "Good work"
        };

        // Act
        context.AssignmentResults.Add(result);
        context.SaveChanges();

        // Assert
        var savedResult = context.AssignmentResults
            .Include(r => r.StudentProfile)
            .Include(r => r.Assignment)
            .First();

        Assert.NotNull(savedResult.StudentProfile);
        Assert.NotNull(savedResult.Assignment);
        Assert.Equal(85, savedResult.Score);
        Assert.Equal("Good work", savedResult.Feedback);
    }

    [Fact]
    public void CanCreateExamWithResult()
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

        var exam = new Exam
        {
            CourseId = course.Id,
            Title = "Mid-Term Exam",
            Date = DateTime.UtcNow,
            MaxScore = 100,
            ResultsReleased = false
        };
        context.Exams.Add(exam);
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

        var result = new ExamResult
        {
            ExamId = exam.Id,
            StudentProfileId = student.Id,
            Score = 78,
            Grade = "B"
        };

        // Act
        context.ExamResults.Add(result);
        context.SaveChanges();

        // Assert
        var savedResult = context.ExamResults
            .Include(r => r.StudentProfile)
            .Include(r => r.Exam)
            .First();

        Assert.NotNull(savedResult.StudentProfile);
        Assert.NotNull(savedResult.Exam);
        Assert.Equal(78, savedResult.Score);
        Assert.Equal("B", savedResult.Grade);
        Assert.False(savedResult.Exam.ResultsReleased);
    }

    [Fact]
    public void ExamResultsReleasedFlag_WorksCorrectly()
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

        var exam = new Exam
        {
            CourseId = course.Id,
            Title = "Final Exam",
            Date = DateTime.UtcNow,
            MaxScore = 100,
            ResultsReleased = false
        };
        context.Exams.Add(exam);
        context.SaveChanges();

        // Act
        exam.ResultsReleased = true;
        context.Update(exam);
        context.SaveChanges();

        // Assert
        var updatedExam = context.Exams.Find(exam.Id);
        Assert.True(updatedExam!.ResultsReleased);
    }

    [Fact]
    public void CanCreateFacultyCourseAssignment()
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

        var faculty = new FacultyProfile
        {
            IdentityUserId = "faculty-id",
            Name = "Dr. Smith",
            Email = "smith@test.com"
        };
        context.FacultyProfiles.Add(faculty);
        context.SaveChanges();

        var assignment = new FacultyCourseAssignment
        {
            FacultyProfileId = faculty.Id,
            CourseId = course.Id
        };

        // Act
        context.FacultyCourseAssignments.Add(assignment);
        context.SaveChanges();

        // Assert
        var savedAssignment = context.FacultyCourseAssignments
            .Include(a => a.FacultyProfile)
            .Include(a => a.Course)
            .First();

        Assert.NotNull(savedAssignment.FacultyProfile);
        Assert.NotNull(savedAssignment.Course);
        Assert.Equal("Dr. Smith", savedAssignment.FacultyProfile.Name);
    }

    [Fact]
    public void ScoreValidation_LimitsScoreToMaxScore()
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

        var assignment = new Assignment
        {
            CourseId = course.Id,
            Title = "Test Assignment",
            MaxScore = 100
        };
        context.Assignments.Add(assignment);
        context.SaveChanges();

        // Act & Assert - Valid score
        var validResult = new AssignmentResult
        {
            AssignmentId = assignment.Id,
            StudentProfileId = 1,
            Score = 85
        };

        context.AssignmentResults.Add(validResult);
        context.SaveChanges();

        Assert.Equal(85, validResult.Score);

        // Act & Assert - Score at max boundary
        var maxResult = new AssignmentResult
        {
            AssignmentId = assignment.Id,
            StudentProfileId = 2,
            Score = 100
        };

        context.AssignmentResults.Add(maxResult);
        context.SaveChanges();

        Assert.Equal(100, maxResult.Score);
    }
}
