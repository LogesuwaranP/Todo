namespace LearnTodo.Server.Services;

using LearnTodo.Sdk.Models.Todos;

// In-memory store, registered as a singleton: data is shared by all requests and lost on restart.
public class TodoService
{
    private readonly Lock _lock = new();

    private readonly List<TodoResponse> _todos =
    [
        new() { Id = Guid.NewGuid(), Title = "Buy groceries", Description = "Milk, eggs, bread" },
        new() { Id = Guid.NewGuid(), Title = "Pay electricity bill" },
        new() { Id = Guid.NewGuid(), Title = "Book dentist appointment" }
    ];

    public TodoResponse[] GetAll()
    {
        lock (_lock)
        {
            return [.. _todos];
        }
    }

    public TodoResponse Add(CreateTodoRequest request)
    {
        var todo = new TodoResponse { Id = Guid.NewGuid(), Title = request.Title.Trim(), Description = request.Description };
        lock (_lock)
        {
            _todos.Add(todo);
        }

        return todo;
    }

    public TodoResponse? SetStatus(Guid id, bool isDone)
    {
        lock (_lock)
        {
            var todo = _todos.Find(t => t.Id == id);
            if (todo is not null)
            {
                todo.IsDone = isDone;
            }

            return todo;
        }
    }

    public TodoResponse? Delete(Guid id)
    {
        lock (_lock)
        {
            var todo = _todos.Find(t => t.Id == id);
            if (todo is not null)
            {
                _todos.Remove(todo);
            }

            return todo;
        }
    }
}
