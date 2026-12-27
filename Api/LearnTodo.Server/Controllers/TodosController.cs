namespace LearnTodo.Server.Controllers;

using LearnTodo.Sdk.Models;
using LearnTodo.Sdk.Models.Todos;
using LearnTodo.Sdk.Routes;
using LearnTodo.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>Manages todos. Every endpoint needs a token.</summary>
[Authorize]
[ApiController]
[Route(TodoRoutes.Base)]
[Produces("application/json")]
public class TodosController : ControllerBase
{
    [HttpGet]
    public TodoResponse[] GetTodos([FromServices] TodoService service)
        => service.GetAll();

    [HttpPost]
    public TodoResponse CreateTodo([FromBody] CreateTodoRequest request, [FromServices] TodoService service)
        => service.Add(request);

    [HttpPut(TodoRoutes.Status)]
    public SetTodoStatusResponse SetTodoStatus(Guid id, [FromBody] SetTodoStatusRequest request, [FromServices] TodoService service)
        => service.SetStatus(id, request.IsDone) is { } todo
            ? new SetTodoStatusResponse(todo)
            : new SetTodoStatusResponse(NotFoundError());

    [HttpDelete(TodoRoutes.ById)]
    public DeleteTodoResponse DeleteTodo(Guid id, [FromServices] TodoService service)
        => service.Delete(id) is { } todo
            ? new DeleteTodoResponse(todo)
            : new DeleteTodoResponse(NotFoundError());

    private static ErrorDetail NotFoundError() => new() { Code = ErrorCodes.NotFound, Message = "The todo was not found." };
}
