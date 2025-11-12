using NSwag;
using Asp.Versioning;
using NSwag.AspNetCore;
using StubbedDtoLib;
using DTO;
using Shared;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<IService<FixtureDTO>, StubbedFixtureService>();
builder.Services.AddSingleton<IService<SceneDTO>, StubbedSceneService>();
builder.Services.AddSingleton<IService<SequenceDTO>, StubbedSequenceService>();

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
        document.Servers.Add(new OpenApiServer() { Url = $"https://my-api-servers.fr/" });
    };
});



// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//builder.Services.AddScoped<IService, StubbedDto>();

var app = builder.Build();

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


//faire enum pour le tri