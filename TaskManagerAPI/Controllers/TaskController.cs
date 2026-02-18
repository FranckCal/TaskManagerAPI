using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Mappings;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;
using TaskStatus = TaskManagerAPI.Models.TaskStatus;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/tasks (avec filtre optionnel ?status=)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskReadDto>>> GetAll([FromQuery] TaskStatus? status)
        {
            var tasks = await _taskService.GetAllTasksAsync(status);
            // On transforme la liste d'entités en liste de DTOs
            var taskDtos = tasks.Select(t => t.ToReadDto());
            return Ok(taskDtos);
        }

        // GET: api/tasks/{id}
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<TaskReadDto>> GetById(int id)
        {
 
            var task = await _taskService.GetByIdAsync(id);

            if (task == null) return NotFound(new { message = $"La tâche {id} n'existe pas." });

            return Ok(task.ToReadDto());
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<ActionResult<TaskReadDto>> Create(TaskCreateDto dto)
        {

            var task = dto.ToEntity();

            // Initialisation forcée de la date si non fournie
            if (task.CreatedAt == default) task.CreatedAt = DateTime.Now;

            var createdTask = await _taskService.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask.ToReadDto());
        }

        // PUT: api/tasks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest("L'ID dans l'URL ne correspond pas à l'ID du corps de la requête.");

            var existingTask = await _taskService.GetByIdAsync(id);
            if (existingTask == null) return NotFound();

            await _taskService.UpdateAsync(id,dto);
            return NoContent(); // Réponse standard 204 pour une mise à jour réussie
        }

        // DELETE: api/tasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // 1. Validation immédiate
            if (id <= 0) return BadRequest("L'identifiant doit être supérieur à 0.");

            var task = await _taskService.GetByIdAsync(id);
            if (task == null) return NotFound();

            await _taskService.DeleteAsync(id);
            return NoContent();
        }
    }
}