using Microsoft.EntityFrameworkCore;
using CamiloAngel.API.Models;

namespace CamiloAngel.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Perfil> Perfiles { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relación Perfil-Comentarios
            modelBuilder.Entity<Perfil>()
                .HasMany(p => p.Comentarios)
                .WithOne(c => c.Perfil)
                .HasForeignKey(c => c.PerfilId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar Usuario
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();
            
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique();

            // Configurar relación Usuario-Perfiles
            modelBuilder.Entity<Perfil>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configurar relación Usuario-Comentarios
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
