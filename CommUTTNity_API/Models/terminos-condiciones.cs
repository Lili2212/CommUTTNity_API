// Models/TerminoCondicion.cs
using System.ComponentModel.DataAnnotations;

namespace CommUTTNity_API.Models
{
    public class Tterminos_Condiciones
    {
        [Key]
        public int TerminoID { get; set; }

        [Required]
        public string Contenido { get; set; }

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}