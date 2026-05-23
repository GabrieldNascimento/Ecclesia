using Ecclesia.Infrastructure;
using Ecclesia.Application.Eventos.Commands.CreateEvento;
using Ecclesia.Infrastructure.Repositories;
using FluentValidation;
using Ecclesia.Context;
using Ecclesia.Repositories;
using Microsoft.EntityFrameworkCore;
using Ecclesia.Models;
using Ecclesia.Repositories.Interfaces;
var builder = WebApplication.CreateBuilder(args);
// =========================
// CONTROLLERS
// =========================
builder.Services.AddControllers();

// =========================
// SWAGGER
// =========================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =========================
// MEDIATR
// =========================
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateEventoCommand).Assembly);
});
// =========================
// AUTO MAPPER
// =========================
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// =========================
// FLUENT VALIDATION
// =========================
builder.Services.AddValidatorsFromAssembly(typeof(CreateEventoCommand).Assembly);

// =========================
// DB CONTEXT
// =========================
var connectionString = builder.Configuration["Database:ConnectionString"];
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(
        connectionString,  
        ServerVersion.AutoDetect(connectionString)
        );
});

// =========================
// REPOSITORIES (AddScoped MANUAL)
// =========================
builder.Services.AddScoped<IDoacoesRepository, DoacoesRepository>();
builder.Services.AddScoped<IEventoRepository, EventosRepository>();

// =========================
// UNIT OF WORK
// =========================
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// =========================
// CORS (React)
// =========================
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithOrigins("http://localhost:5173");
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    context.Database.Migrate();

    DatabaseSeeder.Seed(context);
}
// =========================
// MIDDLEWARES
// =========================
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();