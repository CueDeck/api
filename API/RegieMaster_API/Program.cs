using Asp.Versioning;
using DTO;
using Microsoft.AspNetCore.Identity;
using NSwag;
using NSwag.AspNetCore;
using NSwag.Generation.Processors.Security;
using RegieMaster_API;
using Shared;
using StubbedDtoLib;
using Microsoft.EntityFrameworkCore;
using ClientService;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add Identity Services to the Dependency Injection container
builder.Services.AddAuthorization();

// Activate Identity APIs
builder.Services
    .AddIdentityApiEndpoints<UserDTO>(options =>
    {
        options.SignIn.RequireConfirmedEmail = true;
        options.User.RequireUniqueEmail = true;
        //options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseInMemoryDatabase("AppDb"));

// consommation du client
builder.Services.AddHttpClient<RegieMasterClient>();



// Injection du service stub
// Singleton car les donnes sont fixes (pas une vraie BDD)
builder.Services.AddSingleton<IGenericRespository<FixtureDTO>, StubbedFixtureService>();
builder.Services.AddSingleton<IGenericRespository<SceneDTO>, StubbedSceneService>();
builder.Services.AddSingleton<IGenericRespository<SequenceDTO>, StubbedSequenceService>();

builder.Services.AddControllers();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0); //same as ApiVersion.Default
    options.ReportApiVersions = true;
})
.AddMvc(options => { })
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
    options.AddApiVersionParametersWhenVersionNeutral = true;
});

builder.Services.AddOpenApiDocument(options =>
{
    options.PostProcess = document =>
    {
        document.Info = new NSwag.OpenApiInfo
        {
            Version = "v1",
            Title = "Regie Master API",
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
        document.Servers.Add(new OpenApiServer() { Url = $"https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master" });
    };

    options.AddSecurity("JWT", Enumerable.Empty<string>(), new NSwag.OpenApiSecurityScheme
    {
        Type = OpenApiSecuritySchemeType.ApiKey,
        Name = "Authorization",
        In = OpenApiSecurityApiKeyLocation.Header,
        Description = "IDK."
    });
    options.OperationProcessors.Add(
        new AspNetCoreOperationSecurityScopeProcessor("JWT"));
});


builder.Services.AddOpenApi();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdministratorRole",
         policy => policy.RequireRole("ADMIN"));
});

var app = builder.Build();

const string basePath = "/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master/";
app.UsePathBase(basePath);
app.UseRouting();

app.MapGroup("authentication")
    .MapIdentityApi<UserDTO>()
    .WithTags("Auth");


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.SwaggerRoutes.Add(new SwaggerUiRoute("Version 1", "/swagger/v1/swagger.json"));
        options.SwaggerRoutes.Add(new SwaggerUiRoute("Version 2", "/swagger/v2/swagger.json"));
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



app.Run();