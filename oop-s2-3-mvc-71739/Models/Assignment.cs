using System.ComponentModel.DataAnnotations;

namespace oop_s2_3_mvc_71739.Models;

public class Assignment
{
    public int Id { get; set; }

    [Required]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public int MaxScore { get; set; }

    public DateTime? DueDate { get; set; }

    public ICollection<AssignmentResult> Results { get; set; } = new List<AssignmentResult>();
}
