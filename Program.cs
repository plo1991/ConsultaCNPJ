using ConsultaCNPJ.Domain.Helpers;
using ConsultaCNPJ.Service.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Inject Services
builder.Services.AddScoped<IConsultaCNPJService, ConsultaCNPJService>();

builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("token"));
builder.Services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<TokenSettings>>().Value);

// Configure Swagger
ConfigureSwagger(builder.Services);

// Configure CORS
ConfigureCors(builder.Services);

var app = builder.Build();

// Configure Pipeline
ConfigurePipeline(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

void ConfigureSwagger(IServiceCollection services)
{
    services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Api ConsultaCNPJ",
            Version = "v1",
            Description = "API ConsultaCNPJ",
            Contact = new OpenApiContact { Name = "Development Manual" },
        });

        foreach (var file in Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.AllDirectories))
        {
            c.IncludeXmlComments(file);
        }

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please insert JWT with Bearer into field",
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });
}

void ConfigureCors(IServiceCollection services)
{
    services.AddCors(options =>
    {
        options.AddPolicy("PolicyDev", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });

        options.AddPolicy("Policy", policy =>
        {
            policy.WithOrigins("*")
                  .SetIsOriginAllowedToAllowWildcardSubdomains()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });
}

void ConfigurePipeline(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Worker v1"));
    }
    else
    {
        app.UseHsts();
        app.UseSwagger();
        app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Worker v1"));
    }

    app.UseCors("PolicyDev");
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseHttpsRedirection();
    app.MapControllers();
}
