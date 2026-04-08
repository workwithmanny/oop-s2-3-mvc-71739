using System.ComponentModel.DataAnnotations;

namespace oop_s2_3_mvc_71739.Models;

public class Exam
{
    public int Id { get; set; }

    [Required]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int MaxScore { get; set; }

    [Required]
    public bool ResultsReleased { get; set; } = false;

    public ICollection<ExamResult> Results { get; set; } = new List<ExamResult>();
}
