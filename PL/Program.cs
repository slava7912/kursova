using DAL;
using DAL.Interfaces;
using DAL.Repositories;
using BLL.Interfaces;
using BLL.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. БАЗА ДАНИХ (Пряме підключення до MS SQL)
// ==========================================
builder.Services.AddDbContext<ElectronicScheduleDbContext>(options =>
    options.UseSqlServer("Server=.;Database=ElectronicScheduleDb;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true"));

// ==========================================
// 2. РЕЄСТРАЦІЯ СЕРВІСІВ (DAL, BLL та AutoMapper)
// ==========================================

// Додаємо AutoMapper (вказуємо прямо на збірку BLL)
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(UserService).Assembly));

// Реєструємо доступ до репозиторіїв (Unit of Work)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Реєструємо всі сервіси бізнес-логіки
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuditoriumService, AuditoriumService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IDisciplineService, DisciplineService>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IScheduleItemService, ScheduleItemService>();

// ==========================================
// 3. НАЛАШТУВАННЯ CORS
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==========================================
// 4. НАЛАШТУВАННЯ JWT АВТОРИЗАЦІЇ
// ==========================================
var jwtKey = builder.Configuration["Jwt:Key"] ?? "SuperSecretKeyForElectronicScheduleProject2026";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

var app = builder.Build();

// ==========================================
// 5. НАЛАШТУВАННЯ ПАЙПЛАЙНУ ОБРОБКИ ЗАПИТІВ
// ==========================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();