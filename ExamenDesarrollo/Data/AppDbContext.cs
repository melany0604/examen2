using ExamenDesarrollo.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ExamenDesarrollo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Reserva> Reservas => Set<Reserva>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .Property(x => x.Nombre)
                .HasMaxLength(15);

            modelBuilder.Entity<Usuario>()
                .Property(x => x.Apellido)
                .HasMaxLength(20);

            modelBuilder.Entity<Usuario>()
                .Property(x => x.Rol)
                .HasMaxLength(10);

            modelBuilder.Entity<Reserva>()
                .Property(x => x.Nombre)
                .HasMaxLength(20);
        }
    }
}