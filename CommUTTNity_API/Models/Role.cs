using System.ComponentModel.DataAnnotations;

namespace CommUTTNity_API.Models
{
    public class Role
    {
        [Key]
        public int RolID { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreRol { get; set; }

        public string? DescripcionRol { get; set; }

        // Navegación
        public virtual ICollection<user> Usuarios { get; set; } = new List<user>();
    }
}