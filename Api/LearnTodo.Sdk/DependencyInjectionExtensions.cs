// ReSharper disable once CheckNamespace - Common convention to locate HttpClient registration helpers, so using section won't be polluted.
namespace Common.Sdk.HttpClient; // do not change namespace

using Common.HttpClient;
using LearnTodo.Sdk;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
///     <see cref="ILearnTodoApi" /> HTTP Client registration helper.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    ///     Add the LearnTodo API Http client, <see cref="ILearnTodoApi" />.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <param name="configurationSectionName">
    ///     Configuration section path. Base URI will be read from <c>LearnTodo__BaseUri</c>.
    /// </param>
    /// <param name="clientSetup">Callback to configure <see cref="HttpClient" /> defaults.</param>
    /// <param name="clientBuilderSetup">Callback to configure <see cref="IHttpClientBuilder" />.</param>
    /// <param name="sdkCallerId">Sdk caller id header value.</param>
    public static void AddLearnTodoHttpClient(this IServiceCollection services, string configurationSectionName = "LearnTodo",
        ConfigureHttpClient<LearnTodoHttpClientSettings>? clientSetup = null,
        Action<IHttpClientBuilder>? clientBuilderSetup = null,
        string? sdkCallerId = null)
    {
        services.AddSdkHttpClient<LearnTodoHttpClientSettings, ILearnTodoApi, LearnTodoApi>(
            configurationSectionName, clientSetup, clientBuilderSetup, sdkCallerId);
    }
}
