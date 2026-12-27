namespace LearnTodo.Services.Authentication;

using System.Net.Http.Headers;

// Attaches the signed-in user's token to every ILearnTodoApi request.
internal sealed class ApiAuthorizationHandler(CircuitServicesAccessor circuitServicesAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = circuitServicesAccessor.Services?.GetService<TokenStore>()?.Token;
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
