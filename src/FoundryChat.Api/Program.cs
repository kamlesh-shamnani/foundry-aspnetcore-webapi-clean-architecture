using FoundryChat.Application;
using FoundryChat.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Infrastructure: the AI provider (Foundry Local or Azure Foundry, chosen in appsettings.json),
//    the conversation store and the order data. With Provider = Local, this starts Foundry Local
//    and the first run downloads the model.
await builder.Services.AddInfrastructureAsync(builder.Configuration);

// 2. Application: chat, conversations and the support examples
builder.Services.AddApplication();

// 3. Web API
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 4. The web page (wwwroot/index.html) and the API endpoints
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
