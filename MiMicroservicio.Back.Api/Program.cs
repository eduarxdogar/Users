using Microsoft.EntityFrameworkCore;
using MiMicroservicio.Back.Application.Commands.Users; // Namespace de sus Commands
using Microservicio.Back.Domain.Repositories; // Namespace de su IUserRepository
using MiMicroservicio.Back.Infrastructure; // Namespace de su DbContext
using MiMicroservicio.Back.Infrastructure.Repositories; // Namespace de su UserRepository

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar los controladores
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Configurar la Base de Datos (SQL Server LocalDB por ahora)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Inyección de Dependencias (El contrato y su implementación)
// Le decimos: "Cuando alguien pida un IUserRepository, entréguele un UserRepository"
builder.Services.AddScoped<IUserRepository, UserRepository>();

// 4. Registrar MediatR (Le decimos que busque los handlers en el proyecto de Application)
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateUserCommand).Assembly));

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();