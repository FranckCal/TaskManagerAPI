using System.ComponentModel.DataAnnotations;
using TaskManagerAPI.Models;

public class TaskCreateDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required]
    public Urgency Urgency { get; set; } = Urgency.Medium;

}