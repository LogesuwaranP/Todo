namespace LearnTodo.Sdk;

using Common.HttpClient;
using LearnTodo.Sdk.Routes;

/// <summary>
///     HTTP client settings of the LearnTodo API. The base URI is read from the <c>LearnTodo</c>
///     configuration section (<c>LearnTodo__BaseUri</c>).
/// </summary>
[ExcludeFromCodeCoverage]
public class LearnTodoHttpClientSettings : HttpApiClientSettingsBase
{
    /// <summary>Relative path of the todo operations.</summary>
    public const string TodosMethodName = TodoRoutes.Base;
}
