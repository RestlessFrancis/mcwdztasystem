using McwdZta.Application.Interfaces;
using McwdZta.Application.Services;
using McwdZta.Infrastructure.Persistence;
using McwdZta.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Setup Database (Using SQL Server or SQLite for local dev)
builder.Services.AddDbContext<AppDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Register ZTA Services (Scoped = New instance per HTTP request)
builder.Services.AddScoped<IDeviceRepository, SqlDeviceRepository>();
builder.Services.AddScoped<ZtaProcessor>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MCWD ZTA API V1");
    // Inject custom CSS to override the default white/blue theme
    c.InjectStylesheet("/swagger-ui/custom.css"); 
    c.DocumentTitle = "MCWD ZTA - API Authority";
});

app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();