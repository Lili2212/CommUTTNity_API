// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using CommUTTNity_API.Models;

namespace CommUTTNity_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<user> Usuarios { get; set; }
        public DbSet<Notice> Noticias { get; set; }
        public DbSet<publicacion> Publicaciones { get; set; }
        public DbSet<perfil> Perfiles { get; set; }
        public DbSet<Tterminos_Condiciones> TerminosCondiciones { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<compartido> Compartidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de nombres de tabla para que coincidan con SQL Server
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<user>().ToTable("Usuarios");
            modelBuilder.Entity<Notice>().ToTable("Noticias");
            modelBuilder.Entity<publicacion>().ToTable("Publicaciones");
            modelBuilder.Entity<perfil>().ToTable("Perfiles");
            modelBuilder.Entity<Tterminos_Condiciones>().ToTable("TerminosCondiciones");
            modelBuilder.Entity<Admin>().ToTable("Admin");
            modelBuilder.Entity<compartido>().ToTable("Compartidos");

            // Configuraciones adicionales
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.NombreRol)
                .IsUnique();

            modelBuilder.Entity<user>()
                .HasIndex(u => u.CorreoElectronico)
                .IsUnique();

            // Configuración de relaciones
            modelBuilder.Entity<user>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Notice>()
                .HasOne(n => n.Autor)
                .WithMany(u => u.Noticias)
                .HasForeignKey(n => n.AutorID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<publicacion>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Publicaciones)
                .HasForeignKey(p => p.UsuarioID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<perfil>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Perfiles)
                .HasForeignKey(p => p.UsuarioID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Admin>()
                .HasOne(a => a.Usuario)
                .WithMany(u => u.Admins)
                .HasForeignKey(a => a.UsuarioID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<compartido>()
                .HasOne(c => c.Noticia)
                .WithMany(n => n.Compartidos)
                .HasForeignKey(c => c.NoticiaID)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}