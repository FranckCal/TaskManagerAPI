namespace TaskManagerAPI.DTOs
{
    public class TaskReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Ici, on peut le laisser en string pour que ce soit 
        // plus lisible dans le JSON (ex: "InProgress" au lieu de 1)
        public string Status { get; set; } = string.Empty;
        public string Urgency { get; set; } = string.Empty; // Sera "High", "Low", etc.

        public DateTime CreatedAt { get; set; }
    }
}