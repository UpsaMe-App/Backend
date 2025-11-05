using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FluentValidation.AspNetCore;

using UpsaMe.UpsaMe.Api.Auth.GoogleOAuth;
using UpsaMe.UpsaMe.Api.Auth.Jwt;
using UpsaMe.UpsaMe.Api.Auth.Policies; // Roles + AuthorizationPolicies
using UpsaMe.UpsaMe.Api.Configuration;        // AppInsightsExtensions, HealthChecksExtensions, ProblemDetailsExtensions, SwaggerExtensions
using UpsaMe.UpsaMe.Api.CORS;                 // CorsExtensions
using UpsaMe.UpsaMe.Api.Filters;              // ApiExceptionFilter
using UpsaMe.UpsaMe.Infrastructure;           // AddInfrastructure
using UpsaMe.UpsaMe.Api.Mapping;              // ApiProfiles
using UpsaMe.UpsaMe.Api.Validation.Posts;     // CreatePostValidator
using UpsaMe.UpsaMe.Api.SignalR;              // ChatHub

var builder = WebApplication.CreateBuilder(args);

// ==================== SERVICES ====================

// Controllers + FluentValidation + filtro global de excepciones
builder.Services
    .AddControllers(options =>
    {
        options.Filters.Add<ApiExceptionFilter>();
    })
    .AddFluentValidation(cfg =>
    {
        // registra validators del assembly actual (Posts, Common, etc.)
        cfg.RegisterValidatorsFromAssemblyContaining<CreatePostValidator>();
    });

// AutoMapper
builder.Services.AddAutoMapper(typeof(ApiProfiles).Assembly);

// Infraestructura (EF Core, Azure, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// CORS (desde appsettings.json)
builder.Services.AddUpsaMeCors(builder.Configuration);

// ProblemDetails (DomainException → 422)
builder.Services.AddProblemDetailsWithDomainMapping();

// Swagger con soporte JWT
builder.Services.AddSwaggerWithJwt();

// HealthChecks (self + DbContext)
builder.Services.AddAppHealthChecks(builder.Configuration);

// Application Insights (telemetría opcional)
builder.Services.AddAppInsights(builder.Configuration);

// SignalR (chat tiempo real)
builder.Services.AddSignalR();

// ---------- JWT ----------
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

var jwt = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>() 
    ?? throw new InvalidOperationException("Configura la sección 'Jwt' en appsettings.json.");

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorizationPolicies();

// Servicios Auth (Google + JWT)
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddSingleton<IGoogleTokenValidator, GoogleTokenValidator>();
builder.Services.AddScoped<IGoogleAuthHandler, GoogleAuthHandler>();

// ==================== APP ====================

var app = builder.Build();

// Manejo global de excepciones
app.UseExceptionHandler();

// HTTPS
app.UseHttpsRedirection();

// CORS
app.UseUpsaMeCors();

// AuthN / AuthZ
app.UseAuthentication();
app.UseAuthorization();

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "UpsaMe API v1");
    c.RoutePrefix = string.Empty; // opcional: Swagger en raíz
});

// Endpoints
app.MapControllers();
app.MapHealthChecks("/health");
app.MapHub<ChatHub>("/hubs/chat");

app.Run();
