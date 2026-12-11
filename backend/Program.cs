using System.Text;
using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("FrontendDev", policy =>
    policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__DEFAULT")
    ?? "Host=localhost;Port=5432;Database=kontrorder;Username=postgres";
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
var jwtKey = builder.Configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT__KEY");
if (!string.IsNullOrWhiteSpace(jwtKey) && Encoding.UTF8.GetByteCount(jwtKey) >= 32)
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer=true, ValidIssuer="KontrOrder",
            ValidateAudience=true, ValidAudience="KontrOrder.Client",
            ValidateIssuerSigningKey=true, IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime=true, ClockSkew=TimeSpan.FromSeconds(30)
        };
    });
}
else
{
    throw new InvalidOperationException("JWT signing key is missing. Configure Jwt:Key or JWT__KEY with at least 32 bytes.");
}
builder.Services.AddAuthorization();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var logger=scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        DbSeeder.SeedIfEmpty(db);
    }
    catch(Exception ex)
    {
        logger.LogCritical(ex,"Не удалось выполнить миграции или заполнить PostgreSQL. Запуск API остановлен.");
        throw;
    }
}
app.Use(async (context,next) => {
    try { await next(); }
    catch(Exception ex) {
        var logger=context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex,"Необработанная ошибка запроса {Path}",context.Request.Path);
        if(!context.Response.HasStarted) { context.Response.StatusCode=500; context.Response.ContentType="application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status=500, Title="Сервер не смог обработать запрос", Detail="Произошла внутренняя ошибка. Повторите попытку позже." }); }
    }
});
if(app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors("FrontendDev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
