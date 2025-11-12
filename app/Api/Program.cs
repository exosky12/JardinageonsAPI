using EntityFramework.DbContexts;
using NLog;
using NLog.Web;
using Stub;
using ModelToEntity.Managers;
using ModelToDto.Repositories;

//var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetLogger("nlog.config");

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddTransient<SeedDtoRepository>();
builder.Services.AddTransient<GardenManager>();
builder.Services.AddTransient<GardenDtoRepository>();
builder.Services.AddTransient<AdviceManager>();
builder.Services.AddTransient<AdviceDtoRepository>();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();