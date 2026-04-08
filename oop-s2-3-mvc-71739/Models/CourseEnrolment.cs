using System.ComponentModel.DataAnnotations;

namespace oop_s2_3_mvc_71739.Models;

public class CourseEnrolment
{
    public int Id { get; set; }

    [Required]
    public int StudentProfileId { get; set; }
    public StudentProfile? StudentProfile { get; set; }

    [Required]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required]
    public DateTime EnrolDate { get; set; } = DateTime.UtcNow;

    [Required, StringLength(20)]
    public string Status { get; set; } = "Active"; // Active, Completed, Withdrawn

    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
}
