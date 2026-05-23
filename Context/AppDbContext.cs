using Ecclesia.Models;
using Microsoft.EntityFrameworkCore;
namespace Ecclesia.Context
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Doacao> Doacoes { get; set; }
        public DbSet<Evento> Eventos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doacao>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Valor).IsRequired();
                entity.Property(d => d.Data).IsRequired();
                entity.Property(d => d.Tipo).IsRequired();
                entity.Property(d => d.Nome).IsRequired();
                entity.Property(d => d.Status).IsRequired();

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