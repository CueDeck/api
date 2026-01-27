using Asp.Versioning;
using ContextLib;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NSwag;
using NSwag.Generation.Processors.Security;
using RegieMaster.Services;
using RegieMaster.Services.Auth;
using RegieMaster.Services.Interfaces;
using Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UnitOfWork;
using Repositories.Interfaces;
using Repositories;
using System.Security.Claims;
using RegieMaster.Services.EmailSender;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["CONNECTION_STRING"]
                       ?? builder.Configuration.GetConnectionString("DefaultConnection");

// var connectionString = "Host=localhost;Port=5432;Database=regiemaster_db;Username=admin;Password=root";



Console.WriteLine($"Chaîne de connexion utilisée : {connectionString}");

builder.Services.AddDbContext<RegieMasterDbContext>(options =>
    options.UseNpgsql(connectionString, b => b.MigrationsAssembly("ContextLib")));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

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
    .AddIdentity<UserEntity, IdentityRole<long>>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<RegieMasterDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync("{\"error\": \"Non autorisé. Token absent ou invalide.\"}");
        }
    };
});


// builder.Services.AddDbContext<ApplicationDbContext>(
//     options => options.UseInMemoryDatabase("AppDb"));


// Stubbed service
// builder.Services.AddSingleton<IFixtureRepository, StubbedFixtureRepository>();
// builder.Services.AddSingleton<IFixtureService, FixtureService>();

//builder.Services.AddScoped<ISceneRepository, StubbedSceneRepository>();
// builder.Services.AddScoped<IUserRepository, StubbedUserRepository>();
// builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddSingleton<IEmailSender<UserEntity>, NoOpEmailSender>();

// EF implementation
builder.Services.AddScoped<IRegieMasterUnitOfWork, RegieMasterUnitOfWork>();
builder.Services.AddScoped<IFixtureService, FixtureService>();
builder.Services.AddScoped<ISceneService, SceneService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISpectacleService, SpectacleService>();
builder.Services.AddScoped<ISequenceService, SequenceService>();


builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddControllers();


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


app.MapGroup("auth")
    .MapIdentityApi<UserEntity>()
    .WithTags("Auth");


//route pour recuperer l'id user, necessaire pour le php
var authGroup = app.MapGroup("auth").WithTags("Auth");

authGroup.MapGet("/me", async (ClaimsPrincipal user, UserManager<UserEntity> userManager) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (userId == null) return Results.Unauthorized();

    return Results.Ok(new { id = userId });
})
.RequireAuthorization();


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
    int retries = 10;
    bool migrationSucceeded = false;

    while (retries > 0 && !migrationSucceeded)
    {
        try
        {
            Console.WriteLine($">>> Tentative de connexion à la base ({retries} essais restants)... <<<");

            if (context.Database.CanConnect())
            {
                Console.WriteLine("Connexion établie ! Lancement de la migration...");
                context.Database.Migrate();
                Console.WriteLine(">>> MIGRATION REUSSIE ! <<<");
                migrationSucceeded = true;
            }
            else
            {
                throw new Exception("La base n'est pas encore prête.");
            }
        }
        catch (Exception ex)
        {
            retries--;
            if (retries == 0)
            {
                Console.WriteLine(">>> ERREUR DEFINITIVE : La base n'a pas répondu à temps. <<<");
                Console.WriteLine(ex.Message);
            }
            else
            {
                Console.WriteLine("La base démarre... On attend 5 secondes avant de réessayer.");
                System.Threading.Thread.Sleep(5000);
            }
        }
    }
}

app.Run();
