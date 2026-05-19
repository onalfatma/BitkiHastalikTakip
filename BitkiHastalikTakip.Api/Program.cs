using BitkiHastalikTakip.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controller sýnýflarýný API projesine dahil eder.
builder.Services.AddControllers();

// AppDbContext sýnýfýný SQL Server baðlantýsý ile projeye tanýtýr.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger/OpenAPI desteðini aktif eder.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Geliþtirme ortamýnda Swagger arayüzünü açar.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS yönlendirmesini aktif eder.
app.UseHttpsRedirection();

// Yetkilendirme altyapýsýný aktif eder.
app.UseAuthorization();

// Controller endpointlerini kullanýma açar.
app.MapControllers();

app.Run();