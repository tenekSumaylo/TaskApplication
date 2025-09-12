using Microsoft.EntityFrameworkCore;
using TaskApp.Data;
using TaskApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TaskApplicationContext>( options =>
{
    var connection = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connection);
});

builder.Services.AddMvcCore();

builder.Services.AddSwaggerGen();
builder.Services.AddCors( options =>
{
    options.AddPolicy("DevCors", p =>
    {
        p.WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("DevCors");
//app.UseHttpsRedirection();
app.MapControllers();
app.UseAuthorization();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TaskApplicationContext>();
    context.Database.Migrate();
    if ( !context.Tasks.Any())
    {
        context.Tasks.AddRange(
                new TaskModel
                {
                    Id = 0, Category = "Work", EstimateHours = 2, IsDone = false, DueDate = DateOnly.FromDateTime(DateTime.Now), Title = "Containerize task"
                },
                new TaskModel
                {
                    Category = "Personal",
                    EstimateHours = 3,
                    IsDone = false,
                    DueDate = DateOnly.FromDateTime(DateTime.Now),
                    Title = "play basketball"
                },
                new TaskModel
                {
                    Category = "Work",
                    EstimateHours = 3,
                    IsDone = false,
                    DueDate = DateOnly.FromDateTime(DateTime.Now),
                    Title = "Secret work"
                }
            );
        context.SaveChanges();
    }
}
app.Run();
