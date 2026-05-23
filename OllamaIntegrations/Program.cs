using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("prompts", () =>
{
    // Retrieve and return stored prompts, AI responses, timestamps, and model names
    return Results.Ok(new { message = "List of prompts and responses" });
});

app.MapPost("/prompts", async (HttpRequest request) =>
{
    // Read the prompt from the request body, store: Prompt, AI Response, Timestamp, ModelName
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();
    // Process the prompt as needed
    return Results.Ok(new { message = "Prompt received", prompt = body });
});


app.MapPost("/ai/chat", async (HttpRequest request) =>
{
    // Read the prompt from the request body, send it to the AI model, and return the response
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();
    // Process the prompt and get AI response
    return Results.Ok(new { message = "AI response", response = "This is a mock AI response" });
});


app.Run();