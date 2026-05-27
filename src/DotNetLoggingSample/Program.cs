using CloudyWing.DotNetLogging;
using CloudyWing.DotNetLogging.Endpoints;
using CloudyWing.DotNetLogging.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<LoggingDemoOptions>(
    builder.Configuration.GetSection(LoggingDemoOptions.SectionName)
);
builder.Services.AddSingleton<IProcessedRecordCounter, ProcessedRecordCounter>();
builder.Services.AddScoped<CategoryFilterDemo>();
builder.Services.AddScoped<ExpensiveLogDemo>();
builder.Services.AddScoped<FilteredCategoryService>();
builder.Services.AddScoped<LoggerMessageDefineDemo>();
builder.Services.AddScoped<LoggerMessageSourceGeneratorDemo>();
builder.Services.AddScoped<StructuredLogDemo>();
builder.Services.AddScoped<VisibleCategoryService>();

LoggingDemoOptions? loggingDemoOptions = builder.Configuration
    .GetSection(LoggingDemoOptions.SectionName)
    .Get<LoggingDemoOptions>();

if (loggingDemoOptions?.UseJsonConsole == true) {
    builder.Logging.ClearProviders();
    builder.Logging.AddJsonConsole();
    builder.Logging.AddDebug();
}

WebApplication app = builder.Build();

app.MapGet("/", () => Results.Redirect("/api/logging"));
app.MapLoggingDemoEndpoints();

app.Run();

internal partial class Program;

