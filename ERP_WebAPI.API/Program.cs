using ERP_WebAPI.API.Authorization;
using ERP_WebAPI.API.Extensions;
using ERP_WebAPI.Application.Abstractions.Identity;
using ERP_WebAPI.Infrastructure.Identity;
using ERP_WebAPI.Infrastructure.Persistence;
using ERP_WebAPI.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.OpenApi;
using ERP_WebAPI.Domain.Abstraction.HR;
using ERP_WebAPI.Infrastructure.Repositories.HR;
using ERP_WebAPI.Application.Abstractions.HR;
using ERP_WebAPI.Application.Services.HR;
using ERP_WebAPI.Application.Abstractions;
using System.Text.Json;
using ERP_WebAPI.Application.Exceptions;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddScoped<InitialDataSeeder>();
builder.Services.AddScoped<IIdentityService,IdentityService>();
builder.Services.AddScoped<ICurrentUserService,CurrentUserService>();
builder.Services.AddScoped<IEmployeeRepository,EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService,EmployeeService>();
builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
builder.Services.Configure<JWTSettings>(
    builder.Configuration.GetSection("JWT"));

builder.Services.AddScoped<IJwtService, JwtService>();


builder.Services.AddPermissionPolicies();
var jwtSettings = builder.Configuration
    .GetSection("JWT")
    .Get<JWTSettings>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
        )
    };
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<InitialDataSeeder>();

    await seeder.SeedAsync();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
            ?.Error;

        context.Response.ContentType = "application/json";

        if (exception is BusinessException businessException)
        {
            context.Response.StatusCode = businessException.StatusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new
                {
                    status = businessException.StatusCode,
                    message = businessException.Message
                }));

            return;
        }

        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(new
            {
                status = 500,
                message = "An unexpected error occurred."
            }));
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
