using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Models
{
    public enum TaskStatus {
        Todo,
        InProgress,
        Done 
    }

    public enum Urgency
    {
        Low ,
        Medium,
        High ,
        Critical 
    }

    public class TodoTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis.")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        
        [Required]
        public Urgency Urgency { get; set; } = Urgency.Medium;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}