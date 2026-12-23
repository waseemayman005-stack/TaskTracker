

using Microsoft.EntityFrameworkCore;
using TaskTrackerr.Api.Data;

var builder = WebApplication.CreateBuilder(args);

var connection = builder.Configuration.GetConnectionString("TaskTracker");

builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlite(connection));

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontEnd", policy =>
        policy.WithOrigins("http://localhost:5500")
            .AllowAnyHeader()
            .AllowAnyMethod());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontEnd");

app.UseAuthorization();

app.MapControllers();

app.Run();
