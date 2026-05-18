using Microsoft.EntityFrameworkCore;
using CaisstyManager.Backend.Data;
using CaisstyManager.Backend.Repositories;
using CaisstyManager.Backend.Services;
using CaisstyManager.Backend.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Configuration des services
ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

// Configuration du pipeline
ConfigurePipeline(app);

app.Run();

void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    // DbContext
    services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("Default")));

    // Repositories
    services.AddScoped<IEtablissementRepository, EtablissementRepository>();
    services.AddScoped<ISocieteRepository, SocieteRepository>();

    // Services
    services.AddScoped<IEtablissementService, EtablissementService>();
    services.AddScoped<ISocieteService, SocieteService>();

    // AutoMapper
    services.AddAutoMapper(typeof(MappingProfile));

    // CORS (important pour le frontend MAUI)
    services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
    });

    // Controllers
    services.AddControllers();
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen();
}

void ConfigurePipeline(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowAll");
    app.UseAuthorization();
    app.MapControllers();

    // Créer la base de données au démarrage
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.EnsureCreated();
    }
}