using EstudaAI.API.Configurations;
using EstudaAI.API.Services;
using EstudaAI.API.Services.Interfaces;
using Microsoft.Extensions.Options;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IOllamaService, OllamaService>();

builder.Services.Configure<OllamaSettings>(builder.Configuration.GetSection("Ollama"));
builder.Services.AddHttpClient<IOllamaApiClient, OllamaApiClient>(
    (serviceProvider, client) =>
    {
        var settings = serviceProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;
        client.BaseAddress = new Uri(settings.BaseUrl);
        client.Timeout = TimeSpan.FromMinutes(5);
    });

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("EstudaAIPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:57034")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapSwaggerUI("swagger", options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "EstudaAI API v1");
    });
}

app.UseCors("EstudaAIPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
