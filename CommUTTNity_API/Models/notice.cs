using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommUTTNity_API.Models
{
    public class Notice
    {
        [Key]
        public int NoticiaID { get; set; }

        [Required]
        [StringLength(255)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

        // Imagen puede ser un data URL base64; usar nvarchar(max)
        [Column(TypeName = "nvarchar(max)")]
        public string? Imagen { get; set; }

        public int? AutorID { get; set; }

        // Nuevas propiedades para clasificación
        [StringLength(100)]
        public string? Categoria { get; set; }

        [StringLength(100)]
        public string? Etiqueta { get; set; }

        // Navegación
        [ForeignKey("AutorID")]
        public virtual user? Autor { get; set; }

        public virtual ICollection<compartido> Compartidos { get; set; } = new List<compartido>();
    }
}
