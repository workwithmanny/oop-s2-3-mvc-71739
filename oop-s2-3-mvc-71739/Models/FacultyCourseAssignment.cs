using System.ComponentModel.DataAnnotations;

namespace oop_s2_3_mvc_71739.Models;

public class FacultyCourseAssignment
{
    public int Id { get; set; }

    [Required]
    public int FacultyProfileId { get; set; }
    public FacultyProfile? FacultyProfile { get; set; }

    [Required]
    public int CourseId { get; set; }
    public Course? Course { get; set; }
}
