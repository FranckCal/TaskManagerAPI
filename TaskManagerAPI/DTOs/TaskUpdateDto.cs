using System.ComponentModel.DataAnnotations;
using TaskManagerAPI.Models;
using TaskStatus = TaskManagerAPI.Models.TaskStatus;

public class TaskUpdateDto : TaskCreateDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "L'ID doit être un entier supérieur à 0.")]
    public int Id { get; set; }

    [Required]
    public TaskStatus Status { get; set; }

} 