using System.Diagnostics;
using System.Net.Http.Json;
using Task_Manager.Core.Common;
using Task_Manager.Core.DTO;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;

namespace Task_Manager.Infrastructure.Services;

public class TaskApiService : ITaskApiService
{
    private readonly HttpClient _client;

    public TaskApiService(HttpClient client)
    {
        _client = client;
    }


    public async Task<List<TaskItem>> GetAll(string? search,string? priority)
    {
        Debug.WriteLine("TaskApiService.GetAll()");
        var url = "api/tasks";
        bool isNotFirst = false;
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"?search={Uri.EscapeDataString(search)}";
            isNotFirst = true;
        }
        if(!string.IsNullOrWhiteSpace(priority))
        {
            if(isNotFirst)
            {
                url += "&";
            }
            else if(!isNotFirst)
            {
                url += "?";
            }
            url += $"priority={Uri.EscapeDataString(priority)}";
        }
            
        var result = await _client.GetFromJsonAsync<List<TaskItem>>(url);

        return result ?? new List<TaskItem>();
    }


    public async Task<TaskItem?> GetById(int id)
    {
        return await _client.GetFromJsonAsync<TaskItem>($"api/tasks/{id}");
    }


    public async Task<Result> Add(CreateTaskDto item)
    {
        var response = await _client.PostAsJsonAsync("api/tasks", item);

        if (!response.IsSuccessStatusCode)
        {
            return Result.Fail(
                $"API error: {response.StatusCode}");
        }

        return Result.Ok();
    }


    public async Task<Result> Update(UpdateTaskDto item)
    {
        var response = await _client.PutAsJsonAsync($"api/tasks/{item.id}", item);

        if (!response.IsSuccessStatusCode)
        {
            return Result.Fail(
                $"API error: {response.StatusCode}");
        }

        return Result.Ok();
    }

        
    public async Task<Result> Delete(int id)
    {
        var response = await _client.DeleteAsync($"api/tasks/{id}/");

        if (!response.IsSuccessStatusCode)
        {
            return Result.Fail(
                $"API error: {response.StatusCode}");
        }

        return Result.Ok();
    }
}