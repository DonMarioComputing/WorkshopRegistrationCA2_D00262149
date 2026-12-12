using WorkshopRegistrationCA2.Components;
using WorkshopRegistrationCA2.Services;

var builder = WebApplication.CreateBuilder(args);

//enable Blazor components and server side interactive events
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

//reuse HttpClient through dependency injection and limit waiting time
//to prevents the application from waiting too long
//when an external API isn't available
//so it keeps the API service separate from the Blazor page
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
