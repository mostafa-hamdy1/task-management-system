using TaskManagement.Mvc.Models;

namespace TaskManagement.Mvc.Services;

public interface ITaskApiClient
{
    Task<IReadOnlyList<TaskViewModel>> GetTasksAsync(bool? isCompleted = null, bool sortByDueDate = false);
    Task<TaskViewModel?> GetTaskAsync(int id);
    Task CreateTaskAsync(TaskViewModel task);
    Task<bool> UpdateTaskAsync(int id, TaskViewModel task);
    Task<bool> DeleteTaskAsync(int id);
}
