using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;
using TaskStatus = TaskManagerAPI.Models.TaskStatus;

namespace TaskManagerAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        // L'injection de dépendance se passe ici : on reçoit le DbContext
        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoTask>> GetAllTasksAsync(TaskStatus? status)
        {
            var query = _context.Tasks.AsQueryable();

            // Logique du filtre demandée par Cyberjet
            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<TodoTask?> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<TodoTask> CreateAsync(TodoTask task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task UpdateAsync(int id, TaskUpdateDto dto)
        {
            // 1. On récupère l'objet existant (il est "tracké")
            var existingTask = await _context.Tasks.FindAsync(id);

            if (existingTask == null) return;

            // 2. On met à jour ses propriétés
            existingTask.Title = dto.Title;
            existingTask.Description = dto.Description;
            existingTask.Status = dto.Status;
            existingTask.Urgency = dto.Urgency;

            // 3. Pas besoin de changer l'état (State), EF a vu les changements
            await _context.SaveChangesAsync();
  
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}