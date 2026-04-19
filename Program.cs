using Microsoft.EntityFrameworkCore;
using TodoApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// 1️⃣ Add Services
// ----------------------

// Controllers
builder.Services.AddControllers();

// Swagger (API testing)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS (Allow frontend access)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// ----------------------
// 2️⃣ Build App
// ----------------------
var app = builder.Build();

// ----------------------
// 3️⃣ Configure Middleware
// ----------------------

// Swagger (only in development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}
// Apply database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Redirect HTTP → HTTPS (optional)
app.UseHttpsRedirection();

// Enable CORS (IMPORTANT for frontend)
app.UseCors("AllowAll");

// Authorization (if used later)
app.UseAuthorization();

// Map API controllers
app.MapControllers();

// Run app
app.Run();