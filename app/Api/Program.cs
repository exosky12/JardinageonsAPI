using Contracts.Interfaces;
using DotNetEnv;
using DTOs;
using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using ModelToDto.Repositories;
using ModelToEntity.Repositories;
using NLog;
using NLog.Web;
using NSwag;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetLogger("nlog.config");

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    Env.Load(Path.Combine(AppContext.BaseDirectory, "../../../../../.env"));
}

var dbUser = Environment.GetEnvironmentVariable("PGUSER");
var dbPassword = Environment.GetEnvironmentVariable("PGPASSWORD");
var dbName = Environment.GetEnvironmentVariable("PGDATABASE");
var dbServer = Environment.GetEnvironmentVariable("PGSERVER");

var connectionString = $"Host={dbServer};Database={dbName};Username={dbUser};Password={dbPassword}";


if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.UseKestrel(options =>
    {
        options.ListenAnyIP(80);
    });
}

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
        document.Info = new OpenApiInfo
        {
            Version = "v1",
            Title = "My API Title",
            Description = "My API Description",
            TermsOfService = "https://terms.of.service.fr/",
            Contact = new OpenApiContact
            {
                Name = "Code Lord",
                Url = "https://code.lord.fr"
            },
            License = new OpenApiLicense
            {
                Name = "Code Lord",
                Url = "https://license.fr"
            }
        };
    };
});
builder.Services.AddOpenApi();

//Services
builder.Services.AddScoped<IGardenRepository<GardenDto, GardenDto>, GardenDtoRepository>();
builder.Services.AddScoped<IGardenRepository<GardenEntity, GardenEntity>, GardenDbManager>();
builder.Services.AddScoped<IAdviceRepository<AdviceDto, AdviceDto>, AdviceDtoRepository>();
builder.Services.AddScoped<IAdviceRepository<AdviceEntity, AdviceEntity>, AdviceDbManager>();
builder.Services.AddScoped<IVegetableRepository<VegetableDto, VegetableDto>, VegetableDtoRepository>();
builder.Services.AddScoped<IVegetableRepository<VegetableEntity, VegetableEntity>, VegetableDbManager>();
builder.Services.AddScoped<IHarvestRepository<HarvestDto, HarvestDto>, HarvestDtoRepository>();
builder.Services.AddScoped<IHarvestRepository<HarvestEntity, HarvestEntity>, HarvestDbManager>();




builder.Services.AddScoped<ISeedRepository<SeedDto, SeedDto>, SeedService>();
builder.Services.AddScoped<ISeedRepository<SeedEntity, SeedEntity>, SeedDbManager>();


var app = builder.Build();

if (!app.Environment.IsEnvironment("Swagger"))
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<JardinageonsDbContext>();
        context.Database.EnsureCreated();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}


app.UseHttpsRedirection();
app.MapControllers();

app.Run();
