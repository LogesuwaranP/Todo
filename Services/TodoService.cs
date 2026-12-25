using LearnTodo.Models;

namespace LearnTodo.Services;

public class TodoService : ITodoService
{
    private readonly List<TodoItem> _todos =
    [
        new() { Id = Guid.NewGuid(), Title = "Buy groceries", Description = "Milk, eggs, bread" },
        new() { Id = Guid.NewGuid(), Title = "Pay electricity bill" },
        new() { Id = Guid.NewGuid(), Title = "Book dentist appointment" }
    ];

    public IReadOnlyList<TodoItem> GetAll() => _todos;

    public void Add(string title, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        _todos.Add(new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description
        });
    }

    public void Toggle(Guid id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        if (todo is not null)
        {
            todo.IsDone = !todo.IsDone;
        }
    }

    public void Delete(Guid id) => _todos.RemoveAll(t => t.Id == id);
}
