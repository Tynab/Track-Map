using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TrackMap.Api.Data;
using TrackMap.Api.Entities;
using TrackMap.Api.Extensions;
using TrackMap.Api.Options;
using TrackMap.Api.Repositories;
using TrackMap.Api.Repositories.Implements;
using TrackMap.Api.Validations;
using YANLib;

var builder = WebApplication.CreateBuilder(args);

var jwtSecurityKey = builder.Configuration["JwtSecurityKey"];

if (jwtSecurityKey.IsWhiteSpaceOrNull() || Encoding.UTF8.GetByteCount(jwtSecurityKey) < 32)
{
    throw new InvalidOperationException("JwtSecurityKey must be set to a secret of at least 32 bytes. Use 'dotnet user-secrets set \"JwtSecurityKey\" \"<secret>\"' in TrackMap.Api, or the environment variable JwtSecurityKey.");
}

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

_ = builder.Services.ConfigureOptions<DatabaseOptionsSetup>();
_ = builder.Services.AddDbContext<TrackMapDbContext>((p, o) => o.UseSqlServer(p.GetService<IOptions<DatabaseOptions>>()?.Value.ConnectionString));
_ = builder.Services.AddControllers();
_ = builder.Services.AddEndpointsApiExplorer();
_ = builder.Services.AddSwaggerGen(o => o.EnableAnnotations());
_ = builder.Services.AddTransient<IUserRepository, UserRepository>();
_ = builder.Services.AddTransient<IDeviceRepository, DeviceRepository>();
_ = builder.Services.AddCors(o => o.AddPolicy("CorsPolicy", b => b.WithOrigins(corsOrigins).AllowAnyMethod().AllowAnyHeader()));
_ = builder.Services.AddIdentity<User, Role>().AddEntityFrameworkStores<TrackMapDbContext>();
_ = builder.Services.AddFluentValidationAutoValidation();
_ = builder.Services.AddFluentValidationClientsideAdapters();
_ = builder.Services.AddValidatorsFromAssemblyContaining<DeviceCreateValidator>();
_ = builder.Services.AddValidatorsFromAssemblyContaining<DeviceUpdateValidator>();

_ = builder.Services.AddAuthentication(o =>
{
    o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    ValidIssuer = builder.Configuration["JwtIssuer"],
    ValidAudience = builder.Configuration["JwtAudience"],
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecurityKey))
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

_ = app.MigrateDbContext<TrackMapDbContext>((c, s) => new TrackMapDbContextSeed().SeedAsync(s.GetService<ILogger<TrackMapDbContextSeed>>(), c, app.Environment.IsDevelopment()).Wait());
_ = app.UseHttpsRedirection();
_ = app.UseCors("CorsPolicy");
_ = app.UseAuthentication();
_ = app.UseAuthorization();
_ = app.MapControllers();
app.Run();
