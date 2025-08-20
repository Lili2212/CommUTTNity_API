// Models/Admin.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommUTTNity_API.Models
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        public string? ResumenActividad { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("UsuarioID")]
        public virtual user Usuario { get; set; }
    }
}