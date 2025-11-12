using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Patterns.Repositories;
using Services.Managers;
using DotNetEnv;
using NLog;
using NLog.Web;
using NSwag;
using Patterns.Interfaces;
using Stub;

var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

var builder = WebApplication.CreateBuilder(args);

Env.Load(Path.Combine(AppContext.BaseDirectory, "../../../../../.env"));

var dbUser = Environment.GetEnvironmentVariable("POSTGRES_USER");
var dbPassword = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
var dbName = Environment.GetEnvironmentVariable("POSTGRES_DB");
var dbHost = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost";

var connectionString = $"Host={dbHost};Database={dbName};Username={dbUser};Password={dbPassword}";

builder.Services.AddDbContext<JardinageonsDbContext>(options =>
    options.UseNpgsql(connectionString)
);


builder.Logging.ClearProviders();
builder.Host.UseNLog();

builder.Services.AddControllers();
builder.Services.AddOpenApiDocument(options =>
{
    options.PostProcess = document =>
    {
        document.Info = new NSwag.OpenApiInfo
        {
            Version = "v1",
            Title = "My API Title",
            Description = "My API Description",
            TermsOfService = "https://terms.of.service.fr/",
            Contact = new NSwag.OpenApiContact
            {
                Name = "Code Lord",
                Url = "https://code.lord.fr"
            },
            License = new NSwag.OpenApiLicense
            {
                Name = "Code Lord",
                Url = "https://license.fr"
            }
        };
    };
});
builder.Services.AddOpenApi();

builder.Services.AddDbContext<JardinageonsDbContext, StubbedContext>();
builder.Services.AddTransient<SeedManager>();
builder.Services.AddTransient<VegetableManager>();
builder.Services.AddTransient<SeedDtoRepository>();
builder.Services.AddTransient<VegetableDtoRepository>();

builder.Services.AddScoped<SeedManager>();
builder.Services.AddScoped<SeedDtoRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<JardinageonsDbContext>();
}


if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();