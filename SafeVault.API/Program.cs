using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SafeVault.API.Data;
using SafeVault.API.Services;
using SafeVault.API.Middleware;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =============================
// DATABASE CONFIGURATION
// =============================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// =============================
// SERVICES
// =============================

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TokenService>();

// =============================
// JWT AUTHENTICATION
// =============================

var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services.AddAuthentication()
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

// =============================
// RBAC AUTHORIZATION
// =============================

builder.Services.AddAuthorization();

// =============================
// CONTROLLERS
// =============================

builder.Services.AddControllers();

// =============================
// SWAGGER
// =============================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingrese 'Bearer' + su token JWT"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// =============================
// BUILD APP
// =============================

var app = builder.Build();

// =============================
// HTTP PIPELINE
// =============================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication BEFORE Authorization
app.UseAuthentication();

// XSS SECURITY MIDDLEWARE
app.UseMiddleware<XssMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();