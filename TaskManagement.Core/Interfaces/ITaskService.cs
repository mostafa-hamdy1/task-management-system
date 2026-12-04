using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false);

    Task<TaskItem?> GetByIdAsync(int id);

    Task CreateAsync(TaskItem task);

    Task<bool> UpdateAsync(int id, TaskItem task);

    Task<bool> DeleteAsync(int id);
}
