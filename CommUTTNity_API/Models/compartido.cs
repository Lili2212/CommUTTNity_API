// Models/Compartido.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommUTTNity_API.Models
{
    public class compartido
    {
        [Key]
        public int CompartidoID { get; set; }

        public int? NoticiaID { get; set; }

        [StringLength(50)]
        public string? Plataforma { get; set; }

        public DateTime FechaCompartido { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("NoticiaID")]
        public virtual Notice? Noticia { get; set; }
    }
}