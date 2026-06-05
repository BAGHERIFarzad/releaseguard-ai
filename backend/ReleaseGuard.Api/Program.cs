using ReleaseGuard.Api.Configurations;
using ReleaseGuard.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<GeminiOptions>(
    builder.Configuration.GetSection("Gemini")
);

builder.Services.Configure<GitLabOptions>(
    builder.Configuration.GetSection("GitLab")
);

builder.Services.AddSingleton<DemoDataService>();
builder.Services.AddSingleton<ReportService>();

builder.Services.AddHttpClient<GeminiAgentService>();
builder.Services.AddHttpClient<GitLabActionService>();

builder.Services.AddScoped<ReleaseAnalysisService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();

        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => "ReleaseGuard AI API is running.");

app.Run();