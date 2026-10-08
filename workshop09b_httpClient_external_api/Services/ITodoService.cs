using System;
using workshop09b_httpClient_external_api.Models;

namespace workshop09b_httpClient_external_api.Services;

public interface ITodoService
{
    Task<Todo> GetByIdAsync(int id);
    
    Task<List<Todo>> GetAllAsync();

    Task<IEnumerable<Todo>> GetCompletedTodoAsync();
}
