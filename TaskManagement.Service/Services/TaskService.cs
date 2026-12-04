using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Service.Services;

public class TaskService(ITaskRepository taskRepository) : ITaskService
{
    public Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false)
    {
        return taskRepository.GetAllAsync(isCompleted, sortByDueDate);
    }

    public Task<TaskItem?> GetByIdAsync(int id)
    {
        return taskRepository.GetByIdAsync(id);
    }

    public async Task CreateAsync(TaskItem task)
    {
        ValidateTask(task);
        task.CreatedAt = DateTime.Now;
        await taskRepository.AddAsync(task);
    }

    public async Task<bool> UpdateAsync(int id, TaskItem task)
    {
        var existingTask = await taskRepository.GetByIdAsync(id);
        if (existingTask is null)
        {
            return false;
        }

        ValidateTask(task);
        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.IsCompleted = task.IsCompleted;
        existingTask.DueDate = task.DueDate;

        await taskRepository.UpdateAsync(existingTask);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            return false;
        }

        await taskRepository.DeleteAsync(task);
        return true;
    }

    private static void ValidateTask(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            throw new ValidationException("Title must not be empty.");
        }

        if (task.DueDate.HasValue && task.DueDate.Value <= DateTime.Now)
        {
            throw new ValidationException("DueDate must be in the future.");
        }
    }
}
