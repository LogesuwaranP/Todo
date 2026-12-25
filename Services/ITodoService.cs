using LearnTodo.Models;

namespace LearnTodo.Services;

public interface ITodoService
{
    IReadOnlyList<TodoItem> GetAll();
    void Add(string title, string? description = null);
    void Toggle(Guid id);
    void Delete(Guid id);
}
