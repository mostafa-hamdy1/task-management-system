using Microsoft.AspNetCore.Mvc;
using System.Net;
using TaskManagement.Mvc.Models;
using TaskManagement.Mvc.Services;

namespace TaskManagement.Mvc.Controllers;

public class TasksController(ITaskApiClient taskApiClient) : Controller
{
    public async Task<IActionResult> Index(bool? isCompleted, bool sortByDueDate = false)
    {
        var tasks = await taskApiClient.GetTasksAsync(isCompleted, sortByDueDate);
        ViewBag.IsCompleted = isCompleted;
        ViewBag.SortByDueDate = sortByDueDate;
        return View(tasks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var task = await taskApiClient.GetTaskAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpGet]
    public IActionResult Create() => View(new TaskViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskViewModel task)
    {
        if (!ModelState.IsValid)
        {
            return View(task);
        }

        try
        {
            await taskApiClient.CreateTaskAsync(task);
            return RedirectToAction(nameof(Index));
        }
        catch (TaskApiException exception)
        {
            AddApiError(exception);
            return View(task);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await taskApiClient.GetTaskAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskViewModel task)
    {
        if (id != task.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(task);
        }

        try
        {
            if (!await taskApiClient.UpdateTaskAsync(id, task))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
        catch (TaskApiException exception)
        {
            AddApiError(exception);
            return View(task);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await taskApiClient.GetTaskAsync(id);
        return task is null ? NotFound() : View(task);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await taskApiClient.DeleteTaskAsync(id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    private void AddApiError(TaskApiException exception)
    {
        var message = exception.StatusCode == HttpStatusCode.BadRequest
            ? exception.Message
            : "The API could not process your request.";
        ModelState.AddModelError(string.Empty, message);
    }
}
