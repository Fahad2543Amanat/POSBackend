//using Microsoft.EntityFrameworkCore;
//using PosBackendAPI.Data;
//using System;
//using Microsoft.Extensions.Hosting.WindowsServices;
//var builder = WebApplication.CreateBuilder(args);

//// ⭐ WINDOWS SERVICE ENABLE
//builder.Host.UseWindowsService();

//// 🔹 Controllers
//builder.Services.AddControllers();

//// 🔹 Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// CORS CONFIG
////builder.Services.AddCors(options =>
////{
////    options.AddPolicy("AllowFrontend", policy =>
////    {
////        policy.WithOrigins(
////                "https://code-sync-lab-pos-front-end.vercel.app",
////                "http://localhost:3000",
////                "http://localhost:5173"
////            )
////            .AllowAnyHeader()
////            .AllowAnyMethod();
////    });
////});

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy
//            .AllowAnyOrigin()
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});

//// 🔹 MySQL + AppDbContext REGISTER (MOST IMPORTANT)
//builder.Services.AddDbContext<AppDbContext>(options =>
//{
//    options.UseMySql(
//        builder.Configuration.GetConnectionString("DefaultConnection"),
//        ServerVersion.AutoDetect(
//            builder.Configuration.GetConnectionString("DefaultConnection")
//        ),
//        mySqlOptions => mySqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)
//    );
//});

//// ⭐ IMPORTANT: Safe startup timeout
//builder.Services.Configure<HostOptions>(options =>
//{
//    options.StartupTimeout = TimeSpan.FromSeconds(60);
//});

////builder.WebHost.UseUrls("http://localhost:5008"); // ✅ Forces backend to correct port

//// ⚠ IMPORTANT FOR WINDOWS SERVICE
////builder.WebHost.UseUrls("http://0.0.0.0:5008");
//builder.WebHost.UseUrls(Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://0.0.0.0:5000");
//var app = builder.Build();

//// ✅ Ensure DB and tables are created automatically
////using (var scope = app.Services.CreateScope())
////{
////    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
////    db.Database.EnsureCreated();  
////}

//// ⭐ SAFE DB INITIALIZATION (NO CRASH)
//try
//{
//    using var scope = app.Services.CreateScope();
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

//    db.Database.EnsureCreated();
//}
//catch (Exception ex)
//{
//    // ⚠ log error instead of crashing service
//    File.WriteAllText(
//        Path.Combine(AppContext.BaseDirectory, "startup-error.txt"),
//        ex.ToString()
//    );
//}

//// 🔹 HTTP pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}



//// app.UseHttpsRedirection();

////app.UseCors("AllowFrontend");
//app.UseCors("AllowAll");

//app.UseDefaultFiles();
//app.UseStaticFiles();
//app.MapFallbackToFile("index.html");

//app.UseAuthorization();



//app.MapControllers();

//app.Run();






using Microsoft.EntityFrameworkCore;
using PosBackendAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Windows Service support
builder.Host.UseWindowsService();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// DB Context (CLEAN & SAFE)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var conn = builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseMySql(
        conn,
        ServerVersion.AutoDetect(conn),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            5,
            TimeSpan.FromSeconds(10),
            null
        )
    );
});

// REMOVE HARD PORT FIX ❌ (VERY IMPORTANT)
// builder.WebHost.UseUrls("http://0.0.0.0:5008");

var app = builder.Build();

// DB SAFE INIT (NO CRASH)
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    //db.Database.Migrate(); // ✅ BEST PRACTICE (replaces EnsureCreated)
    db.Database.EnsureCreated();
}
catch (Exception ex)
{
    File.WriteAllText(
        Path.Combine(AppContext.BaseDirectory, "startup-error.txt"),
        ex.ToString()
    );
}

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();