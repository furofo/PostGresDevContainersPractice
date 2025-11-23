using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PostgresAirApp;

var builder = WebApplication.CreateBuilder(args);

// Configure to use HTTP only on port 8080
// builder.WebHost.UseUrls("http://0.0.0.0:8080");

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register DbContext
builder.Services.AddDbContext<PostgresAirContext>();

var app = builder.Build();
app.UseHttpsRedirection();
// Configure middleware
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
