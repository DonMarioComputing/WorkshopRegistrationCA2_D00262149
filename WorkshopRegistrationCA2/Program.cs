using WorkshopRegistrationCA2.Components;
using WorkshopRegistrationCA2.Services;

var builder = WebApplication.CreateBuilder(args);

//enable Blazor components and server side interactive events
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

//reuse HttpClient through dependency injection and limit waiting time
builder.Services.AddHttpClient<WorkshopApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
