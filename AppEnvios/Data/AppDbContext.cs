using AppEnvios.Models;
using Microsoft.EntityFrameworkCore;

namespace AppEnvios.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ======================
        // DbSets (Tablas)
        // ======================

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Destinatario> Destinatarios { get; set; }
        public DbSet<EstadoEnvio> EstadosEnvio { get; set; }
        public DbSet<Envio> Envios { get; set; }
        public DbSet<Paquete> Paquetes { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }

        // ======================
        // Relaciones
        // ======================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Cliente)
                .WithMany() // 👈 sin colección
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Destinatario)
                .WithMany()
                .HasForeignKey(e => e.DestinatarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Envio>()
                .HasOne(e => e.Estado)
                .WithMany()
                .HasForeignKey(e => e.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paquete>()
                .HasOne(p => p.Envio)
                .WithMany()
                .HasForeignKey(p => p.EnvioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Envio)
                .WithMany()
                .HasForeignKey(p => p.EnvioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Destinatario>()
                .HasOne(d => d.Cliente)
                .WithMany(c => c.Destinatarios)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Cliente)
                .WithMany()
                .HasForeignKey(u => u.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pago>()
                .Property(p => p.Monto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Paquete>()
                .Property(p => p.Peso)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Envio>()
                .Property(e => e.Costo)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Envio>()
                .Property(e => e.MontoComision)
                .HasPrecision(18, 2);


        }
    }
}