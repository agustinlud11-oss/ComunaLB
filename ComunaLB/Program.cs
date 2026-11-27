
using ComunaLB.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("mysqlRemote");

if (string.IsNullOrEmpty(cadenaConexion))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión mysqlRemote.");
}

builder.Services.AddDbContext<LaBravaDbContext>(
    options => options.UseMySql(
        cadenaConexion,
        ServerVersion.AutoDetect(cadenaConexion)
    )
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://localhost:8000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

var app = builder.Build();

// Swagger habilitado temporalmente también en producción.
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new
{
    mensaje = "API de ComunaLB funcionando correctamente",
    estado = "Online"
}));

app.UseCors("Frontend");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();

