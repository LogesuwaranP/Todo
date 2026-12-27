using System.Text.Json;
using Common.HttpClient;
using Common.Sdk.HttpClient;
using Common.Serialization.Json;
using LearnTodo.Components;
using LearnTodo.Services.Authentication;
using Microsoft.AspNetCore.Components.Server.Circuits;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<CircuitServicesAccessor>();
builder.Services.AddScoped<CircuitHandler, ServicesAccessorCircuitHandler>();
builder.Services.AddTransient<ApiAuthorizationHandler>();

builder.Services.AddSanitizingJsonSerializer();
builder.Services.ConfigureJsonHttpClientSettings((serviceProvider, settings) =>
{
    settings.LoggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
    settings.JsonSerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
});
builder.Services.AddLearnTodoHttpClient(clientBuilderSetup: client => client.AddHttpMessageHandler<ApiAuthorizationHandler>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
