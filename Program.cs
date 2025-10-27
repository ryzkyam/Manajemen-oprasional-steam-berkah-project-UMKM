using WebApplicationSteamMotor.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- CONFIG 1: Services (Menambahkan CORS) ---

// Konfigurasi Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Tambahkan CORS Policy sebelum builder.Build()
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowAllOrigins", // Nama Policy
        policy =>
        {
            // WAJIB: Membolehkan akses dari frontend Anda (localhost/file://)
            policy.AllowAnyOrigin() 
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// Add Controllers
builder.Services.AddControllers();

// Add Open API (Swagger modern .NET 8)
builder.Services.AddOpenApi();

var app = builder.Build();

// --- CONFIG 2: Middleware Pipeline (Menggunakan CORS) ---

// DEVELOPMENT ENVIRONMENT CONFIG
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // menampilkan dokumentasi OpenAPI di browser
}

app.UseHttpsRedirection();

// 1. USE ROUTING (WAJIB Ada)
// Ini mendaftarkan rute sebelum middleware lain dijalankan
app.UseRouting(); 

// 2. CORS (WAJIB di sini, setelah UseRouting() dan sebelum MapControllers)
app.UseCors("AllowAllOrigins"); 

// 3. ENDPOINT DEFAULT (landing API)
app.MapGet("/", () => "🚀 Steam Motor Berkah Wash API is running!");

// 4. MAP CONTROLLERS (Terakhir)
app.MapControllers();

app.Run();