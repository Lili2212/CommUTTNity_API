// Models/Usuario.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommUTTNity_API.Models
{
    public class user
    {
        [Key]
        public int UsuarioID { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string CorreoElectronico { get; set; }

        [Required]
        [StringLength(255)]
        public string Contraseña { get; set; }

        public int? RolID { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("RolID")]
        public virtual Role? Rol { get; set; }

        public virtual ICollection<Notice> Noticias { get; set; } = new List<Notice>();
        public virtual ICollection<publicacion> Publicaciones { get; set; } = new List<publicacion>();
        public virtual ICollection<perfil> Perfiles { get; set; } = new List<perfil>();
        public virtual ICollection<Admin> Admins { get; set; } = new List<Admin>();
    }
}
