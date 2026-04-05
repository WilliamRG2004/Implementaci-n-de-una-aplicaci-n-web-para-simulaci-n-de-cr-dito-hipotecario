using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CreditoMiVivienda.Web.Models
{
    public class Propiedad
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string NombreProyecto { get; set; } = null!;

        [Required, StringLength(100)]
        public string Distrito { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioVenta { get; set; }

        [Required, StringLength(3)]
        public string Moneda { get; set; } = "PEN";   // PEN / USD
    }
}
