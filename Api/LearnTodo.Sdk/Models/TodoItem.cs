namespace LearnTodo.Sdk.Models;

public record TodoItem(Guid Id, string Title, string? Description, bool IsDone);
