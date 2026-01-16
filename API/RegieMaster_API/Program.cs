using Asp.Versioning;
using ContextLib;
using DTO;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using NSwag;
using NSwag.Generation.Processors.Security;
using RegieMaster.Services;
using RegieMaster.Services.Interfaces;
using Repositories;
using Repositories.Interfaces;
using Services;
using Shared;
using StubbedLib;
using UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["CONNECTION_STRING"]
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");

Console.WriteLine($"Chaîne de connexion utilisée : {connectionString}");

builder.Services.AddDbContext<RegieMasterDbContext>(options =>
    options.UseNpgsql(connectionString, b => b.MigrationsAssembly("ContextLib")));

// Configuration des Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        // On retire UnknownTypeHandling car JsonDerivedType fait le travail proprement
    });

// Configuration de Swagger pour accepter le polymorphisme
builder.Services.AddSwaggerGen(c =>
{
    // Utilise le nom complet pour éviter les conflits de génération de schéma
    c.CustomSchemaIds(type => type.FullName);

    // Support indispensable pour le polymorphisme System.Text.Json
    c.UseAllOfForInheritance();
    c.UseOneOfForPolymorphism();
});

// Add services to the container.
// Activate Identity APIs
builder.Services
    .AddIdentityApiEndpoints<UserEntity>(options =>
    {
        /*options.SignIn.RequireConfirmedEmail = true;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;*/
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole<long>>()
    .AddEntityFrameworkStores<RegieMasterDbContext>()
    .AddDefaultTokenProviders(); // needed for email confirmation, password reset etc.

// builder.Services.AddDbContext<ApplicationDbContext>(
//     options => options.UseInMemoryDatabase("AppDb"));

builder.Services.AddDbContext<RegieMasterDbContext>(options =>
{
        options.UseNpgsql(connectionString);
});



// Stubbed service
// builder.Services.AddSingleton<IFixtureRepository, StubbedFixtureRepository>();
// builder.Services.AddSingleton<IFixtureService, FixtureService>();

builder.Services.AddScoped<ISceneRepository, StubbedSceneRepository>();
builder.Services.AddScoped<ISceneService, SceneService>();

// builder.Services.AddScoped<IUserRepository, StubbedUserRepository>();
// builder.Services.AddScoped<IUserService, UserService>();

// EF implementation
builder.Services.AddScoped<IRegieMasterUnitOfWork, RegieMasterUnitOfWork>();
builder.Services.AddScoped<IFixtureService, FixtureService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(2, 0); //same as ApiVersion.Default
    options.ReportApiVersions = true;
})
.AddMvc(options => { })
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
    options.AddApiVersionParametersWhenVersionNeutral = true;
});


builder.Services.AddOpenApiDocument(options => {
    options.PostProcess = document =>
    {
        document.Info = new NSwag.OpenApiInfo
        {
            Version = "v2",
            Title = "Regie Master API",
            Description = "Allows technical staff and regie assistants to " +
            "programmatically access and manage all resources related to stage productions." +
            " Through this API, you can retrieve and update fixtures, shows, configurations, " +
            "and other production-related data, streamlining setup, reducing " +
            "errors, and improving operational efficiency.",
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
        document.Servers.Add(new OpenApiServer() { Url = $"https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master/" });
    };
    options.AddSecurity("JWT", [], new NSwag.OpenApiSecurityScheme
    {
        Type = OpenApiSecuritySchemeType.ApiKey,
        Name = "Authorization",
        In = OpenApiSecurityApiKeyLocation.Header,
        Description = "IDK."
    });
    options.OperationProcessors.Add(
        new AspNetCoreOperationSecurityScopeProcessor("JWT"));
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("RequireAdministratorRole", policy => policy.RequireRole("ADMIN"));

var app = builder.Build();
/*
try
{
    app.Services.CreateScope().ServiceProvider.GetRequiredService<RegieMasterDbContext>().Database.EnsureCreated();
} catch (System.PlatformNotSupportedException)
{

}
*/

app.MapGroup("auth")
    .MapIdentityApi<UserEntity>()
    .WithTags("Auth");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RegieMasterDbContext>();
    try
    {
        Console.WriteLine(">>> DEBUT DE LA MIGRATION AUTOMATIQUE <<<");

        // On vérifie d'abord si on peut au moins contacter la base
        if (context.Database.CanConnect())
        {
            Console.WriteLine("Connexion à la base de données : OK");
            context.Database.Migrate();
            Console.WriteLine(">>> MIGRATION REUSSIE : Les tables devraient être visibles <<<");
        }
        else
        {
            Console.WriteLine("ERREUR : Impossible de contacter la base de données. Vérifiez l'IP et les identifiants.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(">>> ERREUR LORS DE LA MIGRATION <<<");
        Console.WriteLine($"Message : {ex.Message}");
        if (ex.InnerException != null)
            Console.WriteLine($"Inner Exception : {ex.InnerException.Message}");
    }
}

app.Run();
