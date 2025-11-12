using EntityFramework.DbContexts;
using Patterns.Repositories;
using Services.Managers;
using NLog;
using NLog.Web;
using NSwag;
using Patterns.Interfaces;
using Stub;

var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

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
        document.Servers.Add(new OpenApiServer() { Url = $"https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-jardinageons/jardinageons/" });
    };
});
builder.Services.AddOpenApi();

builder.Services.AddDbContext<JardinageonsDbContext, StubbedContext>();
builder.Services.AddTransient<SeedManager>();
builder.Services.AddTransient<VegetableManager>();
builder.Services.AddTransient<SeedDtoRepository>();
builder.Services.AddTransient<VegetableDtoRepository>();



var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();