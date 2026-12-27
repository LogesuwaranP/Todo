using LearnTodo.Sdk.Models;
using LearnTodo.Server.Services;

namespace LearnTodo.Server.Endpoints;

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var todos = app.MapGroup("/api/todos").RequireAuthorization();

        todos.MapGet("/", (TodoService service) => service.GetAll());

        todos.MapPost("/", (CreateTodoRequest request, TodoService service) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.BadRequest("Title is required");
            }

            var todo = service.Add(request.Title, request.Description);
            return Results.Created($"/api/todos/{todo.Id}", todo);
        });

        todos.MapPut("/{id:guid}/toggle", (Guid id, TodoService service) =>
            service.Toggle(id) ? Results.NoContent() : Results.NotFound());

        todos.MapDelete("/{id:guid}", (Guid id, TodoService service) =>
            service.Delete(id) ? Results.NoContent() : Results.NotFound());
    }
}
