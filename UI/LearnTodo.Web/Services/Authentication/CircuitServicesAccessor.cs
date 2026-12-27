namespace LearnTodo.Services.Authentication;

// Exposes the services of the Blazor circuit that is handling the current inbound activity, so code running in another
// DI scope (an HttpClient message handler) can read the circuit's signed-in user.
internal sealed class CircuitServicesAccessor
{
    private static readonly AsyncLocal<IServiceProvider?> CircuitServices = new();

    public IServiceProvider? Services
    {
        get => CircuitServices.Value;
        set => CircuitServices.Value = value;
    }
}
