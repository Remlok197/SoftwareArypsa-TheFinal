using Microsoft.EntityFrameworkCore;
using WebappArypsa.Shared;

namespace WebappArypsa.Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Partes> Partes { get; set; }
        public DbSet<Lotes> Lotes { get; set; }
        public DbSet<Movimientos> Movimientos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de traducción para la tabla Usuarios
            modelBuilder.Entity<Usuarios>(entity =>
            {
                // 1. Nombre real de la tabla en SQL
                entity.ToTable("Usuario");

                // 2. Traducciones de Columnas (C# -> SQL)

                // C# Id  -->  SQL id_usuario
                entity.Property(e => e.Id).HasColumnName("id_usuario");

                // C# Nombre --> SQL nombre_empleado
                entity.Property(e => e.Nombre).HasColumnName("nombre_empleado");

                // C# Rol --> SQL rol (este coincide, pero mejor asegurarlo)
                entity.Property(e => e.Rol).HasColumnName("rol");

                // C# Contrasena --> SQL contrasena
                entity.Property(e => e.Contrasena).HasColumnName("contrasena");

                // C# EstatusBorrado --> SQL estatus_borrado
                entity.Property(e => e.EstatusBorrado).HasColumnName("estatus_borrado");
            });

            modelBuilder.Entity<Partes>(entity => {
                entity.ToTable("Parte"); // Tabla SQL [cite: 1]
                entity.Property(e => e.Id).HasColumnName("id_parte");
                entity.Property(e => e.Numero).HasColumnName("numero_parte");
                entity.Property(e => e.Descripcion).HasColumnName("descripcion");
                entity.Property(e => e.Vigente).HasColumnName("estatus_vigencia");
                entity.Property(e => e.EstatusBorrado).HasColumnName("estatus_borrado");
            });

            // --- Mapeo de LOTES ---
            modelBuilder.Entity<Lotes>(entity => {
                entity.ToTable("Lote"); // Tabla SQL 
                entity.Property(e => e.Id).HasColumnName("id_lote");
                entity.Property(e => e.Numero).HasColumnName("numero_lote");
                entity.Property(e => e.IdParte).HasColumnName("id_parte");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad_parte");
                entity.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
                entity.Property(e => e.Situacion).HasColumnName("situacion");
                entity.Property(e => e.Calidad).HasColumnName("estatus_calidad");
                entity.Property(e => e.UltimaAprobacion).HasColumnName("ultima_aprobacion_calidad");
                entity.Property(e => e.EstatusBorrado).HasColumnName("estatus_borrado");
            });

            // --- Mapeo de MOVIMIENTOS ---
            modelBuilder.Entity<Movimientos>(entity => {
                entity.ToTable("Movimiento"); // Tabla SQL 
                entity.Property(e => e.Id).HasColumnName("id_movimiento");
                entity.Property(e => e.IdLote).HasColumnName("id_lote");
                entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
                entity.Property(e => e.Tipo).HasColumnName("tipo_movimiento");
                entity.Property(e => e.FechaHora).HasColumnName("fecha_hora_movimiento");
                entity.Property(e => e.Notas).HasColumnName("notas");
            });

        }
    }
}
