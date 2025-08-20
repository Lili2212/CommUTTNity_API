// Models/Publicacion.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommUTTNity_API.Models
{
    public class publicacion
    {
        [Key]
        public int PublicacionID { get; set; }

        [Required]
        [StringLength(255)]
        public string Titulo { get; set; }

        [Required]
        public string Contenido { get; set; }

        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

    [Column(TypeName = "nvarchar(max)")]
    public string? Imagen { get; set; }

        public int? UsuarioID { get; set; }

        // Navegación
        [ForeignKey("UsuarioID")]
        public virtual user? Usuario { get; set; }
    }
}