using LearnTodo.Models;
using LearnTodo.Services;
using Microsoft.AspNetCore.Components;

namespace LearnTodo.Components.Pages;

public partial class ToDo
{
    [Inject]
    private ITodoService TodoService { get; set; } = default!;

    private TodoFormModel newItem = new();

    private IReadOnlyList<TodoItem> Todos => TodoService.GetAll();

    private void AddTodo()
    {
        TodoService.Add(newItem.Title, newItem.Description);
        newItem = new();
    }

    private void Toggle(Guid id) => TodoService.Toggle(id);

    private void Delete(Guid id) => TodoService.Delete(id);
}
