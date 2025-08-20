// Models/Perfil.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommUTTNity_API.Models
{
    public class perfil
    {
        [Key]
        public int PerfilID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        [StringLength(255)]
        public string? FotoPerfil { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        public string? Descripcion { get; set; }

        // Navegación
        [ForeignKey("UsuarioID")]
        public virtual user Usuario { get; set; }
    }
}
