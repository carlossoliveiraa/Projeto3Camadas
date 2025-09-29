using Ado_Api.Aplicacacao.Services;
using Ado_Api.Infra.Data;
using Ado_Api.Infra.Repositories;
using Microsoft.OpenApi.Models;
 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SimpleOrders ADO API", Version = "v1" });
});

// DI
var cs = builder.Configuration.GetConnectionString("SqlServer")
         ?? throw new InvalidOperationException("ConnectionStrings:SqlServer não configurada.");

builder.Services.AddSingleton(new ConnectionFactory(cs));
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<PedidoService>();

var app = builder.Build();
 

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
