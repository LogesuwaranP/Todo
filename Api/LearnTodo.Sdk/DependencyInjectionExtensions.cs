namespace LearnTodo.Sdk;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

/// <summary>
///     <see cref="ILearnTodoApi" /> HTTP client registration helper.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    ///     Add the LearnTodo API HTTP client, <see cref="ILearnTodoApi" />.
    ///     The base URI is read from <c>LearnTodo:BaseUri</c>.
    /// </summary>
    public static IHttpClientBuilder AddLearnTodoHttpClient(this IServiceCollection services, string configurationSectionName = "LearnTodo")
    {
        services.AddOptions<LearnTodoHttpClientSettings>().BindConfiguration(configurationSectionName);
        services.AddScoped<TokenStore>();

        return services.AddHttpClient<ILearnTodoApi, LearnTodoApi>((serviceProvider, client) =>
            client.BaseAddress = serviceProvider.GetRequiredService<IOptions<LearnTodoHttpClientSettings>>().Value.BaseUri);
    }
}
