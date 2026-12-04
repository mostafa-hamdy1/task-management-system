using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TaskManagement.Mvc.Models;

namespace TaskManagement.Mvc.Services;

public class TaskApiClient(HttpClient httpClient) : ITaskApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<TaskViewModel>> GetTasksAsync(bool? isCompleted = null, bool sortByDueDate = false)
    {
        var query = new List<string>();
        if (isCompleted.HasValue)
        {
            query.Add($"isCompleted={isCompleted.Value.ToString().ToLowerInvariant()}");
        }

        if (sortByDueDate)
        {
            query.Add("sortByDueDate=true");
        }

        var url = "api/tasks" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
        return await SendAsync<IReadOnlyList<TaskViewModel>>(HttpMethod.Get, url) ?? [];
    }

    public Task<TaskViewModel?> GetTaskAsync(int id) => SendAsync<TaskViewModel>(HttpMethod.Get, $"api/tasks/{id}");

    public async Task CreateTaskAsync(TaskViewModel task)
    {
        await SendAsync<TaskViewModel>(HttpMethod.Post, "api/tasks", task);
    }

    public async Task<bool> UpdateTaskAsync(int id, TaskViewModel task)
    {
        using var response = await httpClient.PutAsJsonAsync($"api/tasks/{id}", task, JsonOptions);
        await EnsureSuccessAsync(response);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        using var response = await httpClient.DeleteAsync($"api/tasks/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        await EnsureSuccessAsync(response);
        return true;
    }

    private async Task<T?> SendAsync<T>(HttpMethod method, string url, object? content = null)
    {
        using var request = new HttpRequestMessage(method, url);
        if (content is not null)
        {
            request.Content = JsonContent.Create(content, options: JsonOptions);
        }

        using var response = await httpClient.SendAsync(request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await response.Content.ReadAsStringAsync();
        throw new TaskApiException(response.StatusCode, string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase ?? "The API request failed." : message.Trim('"'));
    }
}

public sealed class TaskApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
