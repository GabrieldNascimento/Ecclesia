using Ecclesia.Models;
using Microsoft.EntityFrameworkCore;
namespace Ecclesia.Context
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Doacoes> Doacoes { get; set; }
        public DbSet<Evento> Eventos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure entity relationships and constraints here if needed.
            modelBuilder.Entity<Doacoes>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Valor).IsRequired();
                entity.Property(d => d.Data).IsRequired();
            });

            modelBuilder.Entity<Evento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.Data).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}