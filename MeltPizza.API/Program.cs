using MeltPizza.API;
using MeltPizza.BLL.Services;
using MeltPizza.DAL.Context;
using MeltPizza.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MeltPizzaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL")));
builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<InsumoRepository>();
builder.Services.AddScoped<InsumoService>();
builder.Services.AddScoped<RecetaRepository>();
builder.Services.AddScoped<RecetaService>();
builder.Services.AddScoped<PedidoRepository>();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddScoped<CajaRepository>();
builder.Services.AddScoped<PagoRepository>();
builder.Services.AddScoped<CajaService>();
builder.Services.AddScoped<PagoService>();

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
