using System.ComponentModel.DataAnnotations;

namespace oop_s2_3_mvc_71739.Models;

public class AttendanceRecord
{
    public int Id { get; set; }

    [Required]
    public int CourseEnrolmentId { get; set; }
    public CourseEnrolment? CourseEnrolment { get; set; }

    [Required]
    public int WeekNumber { get; set; }

    [Required]
    public DateTime SessionDate { get; set; }

    [Required]
    public bool Present { get; set; }
}
