using TaskManagerAPI.DTOs;
using TaskManagerAPI.Models;


namespace TaskManagerAPI.Mappings
{
    public static class TaskMappingExtensions
    {
        // Convertit un DTO de création en Entité
        public static TodoTask ToEntity(this TaskCreateDto dto)
        {
          

            return new TodoTask
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = TaskManagerAPI.Models.TaskStatus.Todo,
                CreatedAt = DateTime.Now
            };
        }

        // Convertit un DTO de mise à jour en Entité
        public static TodoTask ToEntity(this TaskUpdateDto dto)
        {// 1. On calcule d'abord la valeur du statut dans une variable locale
            var finalStatus = TaskManagerAPI.Models.TaskStatus.Todo; // Valeur par défaut

            if (Enum.IsDefined(typeof(TaskManagerAPI.Models.TaskStatus), dto.Status))
            {
                finalStatus = (TaskManagerAPI.Models.TaskStatus)dto.Status;
            }

            // 2. On utilise cette variable pour remplir l'objet
            return new TodoTask
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = finalStatus,
                Urgency = Enum.IsDefined(typeof(Urgency), dto.Urgency)
                      ? (Urgency)dto.Urgency
                      : Urgency.Medium,
            };
        }
        // Dans TaskMappingExtensions.cs
        public static TaskReadDto ToReadDto(this TodoTask task)
        {
            return new TaskReadDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                // On peut même transformer l'Enum en String ici si on veut !
                Status = task.Status.ToString(),
                Urgency = task.Urgency.ToString(),
                CreatedAt = task.CreatedAt
            };
        }
    }

}