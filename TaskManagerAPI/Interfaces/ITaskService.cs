using TaskManagerAPI.Models;
using TaskStatus = TaskManagerAPI.Models.TaskStatus;

namespace TaskManagerAPI.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TodoTask>> GetAllTasksAsync(TaskStatus? status);
        Task<TodoTask?> GetByIdAsync(int id);
        Task<TodoTask> CreateAsync(TodoTask task);
        Task UpdateAsync(int id,TaskUpdateDto dto);
        Task DeleteAsync(int id);
    }
}