using System;
using System.Net.Http.Json;
using workshop09b_httpClient_external_api.Models;

namespace workshop09b_httpClient_external_api.Services;

public class TodoService : ITodoService
{
    private readonly HttpClient _httpClient;
    private readonly string url = "https://jsonplaceholder.typicode.com/todos";

    public TodoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Todo> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Todo>($"{url}/{id}") ?? new Todo();
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Todo>>(url) ?? new List<Todo>();
    }

    public async Task<IEnumerable<Todo>> GetCompletedTodoAsync()
    {
        var todos = await GetAllAsync();

        return todos.Where(t => t.Completed) ?? new List<Todo>(); 
    }
}
