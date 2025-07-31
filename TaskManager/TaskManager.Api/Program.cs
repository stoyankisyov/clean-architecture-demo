using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Middlewares;
using TaskManager.Core.Repositories;
using TaskManager.Infrastructure.Entities;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Services.Interfaces;
using TaskManager.Services.Services;
using TaskManager.Services.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TaskManagerContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("SQLServerConnection") ?? 
                         throw new InvalidOperationException(
                             "Connection string 'SQLServerConnection' not found")));

// Repositories
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();

// Services
builder.Services.AddScoped<IAssignmentService, AssignmentService>();

// Validators
builder.Services.AddScoped<IAssignmentValidator, AssignmentValidator>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.Run();
