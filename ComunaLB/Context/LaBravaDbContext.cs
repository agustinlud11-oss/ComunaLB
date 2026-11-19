using System;
using LaBravaService.Models;
using Microsoft.EntityFrameworkCore;

namespace ComunaLB.Context
{
    public class LaBravaDbContext : DbContext
    {
        public LaBravaDbContext(DbContextOptions<LaBravaDbContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
                var connectionString = configuration.GetConnectionString("mysqlRemote");
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }


        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoUsuario> TiposUsuario { get; set; }
        public DbSet<Ordenanza> Ordenanzas { get; set; }
        public DbSet<Resolucion> Resoluciones { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<SolicitudServicio> SolicitudesServicios { get; set; }
        public DbSet<Reclamo> Reclamos { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Noticia> Noticias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Índices únicos para Usuario
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.DNI)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed TiposUsuario
            modelBuilder.Entity<TipoUsuario>().HasData(
                new TipoUsuario { TipoUsuarioID = 1, NombreRol = "Administrador", Descripcion = "Usuario con permisos totales" },
                new TipoUsuario { TipoUsuarioID = 2, NombreRol = "Vecino", Descripcion = "Usuario residente" }
            );

            // Seed Usuarios (fechas fijas para evitar cambios en migraciones)
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    UsuarioID = 1,
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    DNI = "12345678",
                    Email = "juan.perez@email.com",
                    Telefono = "123456789",
                    Direccion = "Calle Falsa 123",
                    PasswordHash = "hash1",
                    TipoUsuarioID = 1,
                    FechaRegistro = new DateTime(2024, 01, 01)
                },
                new Usuario
                {
                    UsuarioID = 2,
                    Nombre = "Ana",
                    Apellido = "García",
                    DNI = "87654321",
                    Email = "ana.garcia@email.com",
                    Telefono = "987654321",
                    Direccion = "Avenida Siempreviva 742",
                    PasswordHash = "hash2",
                    TipoUsuarioID = 2,
                    FechaRegistro = new DateTime(2024, 01, 02)
                }
            );

            // Seed Servicios
            modelBuilder.Entity<Servicio>().HasData(
                new Servicio { ServicioID = 1, Nombre = "Recolección de residuos", Descripcion = "Servicio de recolección domiciliaria", Costo = 500 },
                new Servicio { ServicioID = 2, Nombre = "Alumbrado público", Descripcion = "Mantenimiento de luminarias", Costo = 300 }
            );

            // Seed Ordenanzas
            modelBuilder.Entity<Ordenanza>().HasData(
                new Ordenanza
                {
                    OrdenanzaID = 1,
                    Numero = "ORD-2024-001",
                    Titulo = "Regulación de residuos",
                    Descripcion = "Normas para la gestión de residuos",
                    Fecha = new DateTime(2024, 1, 15),
                    DocumentoPDF = "ordenanza1.pdf",
                    PublicadoPor = 1
                }
            );

            // Seed Resoluciones
            modelBuilder.Entity<Resolucion>().HasData(
                new Resolucion
                {
                    ResolucionID = 1,
                    Numero = "RES-2024-001",
                    Titulo = "Resolución sobre luminarias",
                    Descripcion = "Resolución para el mantenimiento de luminarias",
                    Fecha = new DateTime(2024, 2, 10),
                    DocumentoPDF = "resolucion1.pdf",
                    PublicadoPor = 1
                }
            );

            // Seed Noticias
            modelBuilder.Entity<Noticia>().HasData(
                new Noticia
                {
                    NoticiaID = 1,
                    Titulo = "Nueva campaña de reciclaje",
                    Contenido = "Se lanza una nueva campaña de reciclaje en la comuna.",
                    FechaPublicacion = new DateTime(2024, 3, 5),
                    PublicadoPor = 1
                }
            );

            // Seed Reclamos (fecha fija)
            modelBuilder.Entity<Reclamo>().HasData(
                new Reclamo
                {
                    ReclamoID = 1,
                    UsuarioID = 2,
                    Titulo = "Falta de recolección",
                    Descripcion = "No se realizó la recolección de residuos en mi domicilio.",
                    FotoURL = "foto1.jpg",
                    Ubicacion = "Calle Falsa 123",
                    Estado = "Pendiente",
                    Fecha = new DateTime(2024, 3, 01)
                }
            );

            // Seed Pagos (fecha fija)
            modelBuilder.Entity<Pago>().HasData(
                new Pago
                {
                    PagoID = 1,
                    UsuarioID = 2,
                    Concepto = "Pago de servicio de residuos",
                    Monto = 500,
                    FechaPago = new DateTime(2024, 3, 10),
                    MetodoPago = "Online"
                }
            );

            // Seed SolicitudesServicios (fecha fija)
            modelBuilder.Entity<SolicitudServicio>().HasData(
                new SolicitudServicio
                {
                    SolicitudID = 1,
                    UsuarioID = 2,
                    ServicioID = 1,
                    Estado = "Pendiente",
                    FechaSolicitud = new DateTime(2024, 2, 15)
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}