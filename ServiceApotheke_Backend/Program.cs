using Microsoft.EntityFrameworkCore;
using ServiceApotheke_Backend.Models;

var builder = WebApplication.CreateBuilder(args);

// ================== Services ==================

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Connection")
    )
);

// Repositories
//builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPharmacyRepository, PharmacyRepository>();
builder.Services.AddScoped<IPharmacistRepository, PharmacistRepository>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ================== Middleware ==================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// (مستقبلاً هتضيف Authentication هنا)
app.UseAuthorization();

app.MapControllers();

app.Run();
