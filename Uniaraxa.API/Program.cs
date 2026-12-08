using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;
using Uniaraxa.Infra.Repositories;
using Uniaraxa.Service.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A conexão DefaultConnection não foi configurada.");

builder.Services.AddSingleton(new DatabaseInitializer(connectionString));
builder.Services.AddScoped<IJogoRepository>(_ => new JogoRepository(connectionString));
builder.Services.AddScoped<IJogoService, JogoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().Initialize();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
