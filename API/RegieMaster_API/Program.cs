using Asp.Versioning;
using ContextLib;
using Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using NSwag;
using NSwag.Generation.Processors.Security;
using RegieMaster.Services;
using RegieMaster.Services.Auth;
using RegieMaster.Services.EmailSender;
using RegieMaster.Services.Interfaces;
using RegieMaster_API.IdentityCustomExtensions;
using Repositories;
using Repositories.Interfaces;
using Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

//var connectionString = builder.Configuration["CONNECTION_STRING"]
//?? builder.Configuration.GetConnectionString("DefaultConnection");

var connectionString = "Host=localhost;Port=5432;Database=regiemaster_db;Username=admin;Password=root";



Console.WriteLine($"Chaîne de connexion utilisée : {connectionString}");

builder.Services.AddDbContext<RegieMasterDbContext>(options =>
    options.UseNpgsql(connectionString, b => b.MigrationsAssembly("ContextLib")));

//JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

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
    .AddIdentityApiEndpoints<UserEntity>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole<long>>()
    .AddEntityFrameworkStores<RegieMasterDbContext>();




// EF implementation
builder.Services.AddScoped<IRegieMasterUnitOfWork, RegieMasterUnitOfWork>();
builder.Services.AddScoped<IFixtureService, FixtureService>();
builder.Services.AddScoped<ISceneService, SceneService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISpectacleService, SpectacleService>();
builder.Services.AddScoped<ISequenceService, SequenceService>();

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
        Description = "Bearer {token}."
    });
    options.OperationProcessors.Add(
        new AspNetCoreOperationSecurityScopeProcessor("JWT"));
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("UserOrAdmin",
        policy => policy.RequireRole("USER", "ADMIN"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("auth")
    .MapCustomIdentityApi<UserEntity>()
    .WithTags("Auth");

app.MapControllers();

app.Run();
