using Microsoft.EntityFrameworkCore;
using RentCar.Data;
using RentCar.Repositories;
using RentCar.Services;
;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configuration du DbContext avec SQL Server
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlServerOptions => sqlServerOptions
                .EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null)
        ));

    // Enregistrement des Repositories
    // Dans Program.cs, ajoutez ces lignes avant builder.Build()
    builder.Services.AddScoped<IClientRespository, ClientRepository>();
    builder.Services.AddScoped<IVoitureRepository, VoitureRepository>();
    builder.Services.AddScoped<ILocationResporitory, LocationResporitory>();

    // Enregistrement des Services
    builder.Services.AddScoped<IVoitureService, VoitureService>();
    builder.Services.AddScoped<ILocationService, LocationService>();

    // Add services to the container.
    builder.Services.AddControllersWithViews();

    // Configuration pour les API Controllers
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        });

    // Configuration de Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();


    var app = builder.Build();

    // Test de la connexion à la base de données au démarrage
    try
    {
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Vérifie si la base de données peut être atteinte
            if (dbContext.Database.CanConnect())
            {
                Console.WriteLine("✓ Connexion à la base de données réussie!");

                // Applique automatiquement les migrations en attente
                if (dbContext.Database.GetPendingMigrations().Any())
                {
                    Console.WriteLine("⚠ Migrations en attente détectées. Application des migrations...");
                    dbContext.Database.Migrate();
                    Console.WriteLine("✓ Migrations appliquées avec succès!");
                }
            }
        }
    }
    catch (Exception dbEx)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine("❌ ERREUR DE CONNEXION À LA BASE DE DONNÉES");
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.WriteLine($"Message: {dbEx.Message}");
        Console.WriteLine("\n📋 VÉRIFICATIONS À FAIRE:");
        Console.WriteLine("1. SQL Server est-il en cours d'exécution?");
        Console.WriteLine("2. La chaîne de connexion est-elle correcte dans appsettings.json?");
        Console.WriteLine("3. Le nom de la base de données existe-t-il?");
        Console.WriteLine("4. Les identifiants sont-ils valides?");
        Console.WriteLine("═══════════════════════════════════════════════════════");
        Console.ResetColor();

        // L'application continuera mais les opérations DB échoueront
        Console.WriteLine("\n⚠ L'application démarre quand même, mais les opérations de base de données échoueront.");
    }

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // Active Swagger uniquement en développement
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "RentCar API V1");
            c.RoutePrefix = "swagger";
        });
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    // Désactiver HTTPS redirection en développement si nécessaire
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }
    app.UseStaticFiles();
    app.UseRouting();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.MapControllers(); // Important pour les API Controllers

    Console.WriteLine("\n🚀 Application démarrée avec succès!");
    Console.WriteLine($"📍 Environment: {app.Environment.EnvironmentName}");

    if (app.Environment.IsDevelopment())
    {
        Console.WriteLine("📚 Swagger disponible sur: https://localhost:[port]/swagger");
    }

    app.Run();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n═══════════════════════════════════════════════════════");
    Console.WriteLine("❌ ERREUR CRITIQUE AU DÉMARRAGE DE L'APPLICATION");
    Console.WriteLine("═══════════════════════════════════════════════════════");
    Console.WriteLine($"Type: {ex.GetType().Name}");
    Console.WriteLine($"Message: {ex.Message}");
    Console.WriteLine($"\nStack Trace:\n{ex.StackTrace}");

    if (ex.InnerException != null)
    {
        Console.WriteLine($"\n📎 Exception interne:");
        Console.WriteLine($"Message: {ex.InnerException.Message}");
    }

    Console.WriteLine("═══════════════════════════════════════════════════════");
    Console.ResetColor();

    // Attend une entrée utilisateur avant de fermer (utile pour le débogage)
    Console.WriteLine("\nAppuyez sur une touche pour quitter...");
    Console.ReadKey();

    // Code de sortie avec erreur
    Environment.Exit(1);
}