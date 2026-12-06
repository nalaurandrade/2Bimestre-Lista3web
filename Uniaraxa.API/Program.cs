
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Repositories;
using Uniaraxa.Service;
using Uniaraxa.Service.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{s
    throw new InvalidOperationException(
        "A connection string 'DefaultConnection' não foi configurada."
    );
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Student
builder.Services.AddScoped<IStudentRepository>(
    _ => new StudentRepository(connectionString)
);
builder.Services.AddScoped<IStudentService, StudentService>();

// Teacher
builder.Services.AddScoped<ITeacherRepository>(
    _ => new TeacherRepository(connectionString)
);
builder.Services.AddScoped<ITeacherService, TeacherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();