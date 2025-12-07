var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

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
        // document.Servers.Add(new OpenApiServer() { Url = $"https://my-api-servers.fr/" });
    };
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
