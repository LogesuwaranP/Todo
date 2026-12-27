using LearnTodo.Sdk.Models;

namespace LearnTodo.Server.Services;

// In-memory store, registered as a singleton: data is shared by all requests and lost on restart.
public class TodoService
{
    private readonly Lock _lock = new();

    private readonly List<TodoItem> _todos =
    [
        new(Guid.NewGuid(), "Buy groceries", "Milk, eggs, bread", false),
        new(Guid.NewGuid(), "Pay electricity bill", null, false),
        new(Guid.NewGuid(), "Book dentist appointment", null, false)
    ];

    public IReadOnlyList<TodoItem> GetAll()
    {
        lock (_lock)
        {
            return [.. _todos];
        }
    }

    public TodoItem Add(string title, string? description)
    {
        var todo = new TodoItem(Guid.NewGuid(), title.Trim(), description, false);
        lock (_lock)
        {
            _todos.Add(todo);
        }

        return todo;
    }

    public bool Toggle(Guid id)
    {
        lock (_lock)
        {
            var index = _todos.FindIndex(t => t.Id == id);
            if (index < 0)
            {
                return false;
            }

            _todos[index] = _todos[index] with { IsDone = !_todos[index].IsDone };
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            return _todos.RemoveAll(t => t.Id == id) > 0;
        }
    }
}
