using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Repositories;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<ITipoEmpleadoRepository, TipoEmpleadoRepository>();
builder.Services.AddScoped<EmpleadoService>();
builder.Services.AddScoped<TipoEmpleadoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
