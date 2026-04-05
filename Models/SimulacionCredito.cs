using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CreditoMiVivienda.Web.Models
{
    public class SimulacionCredito
    {
        public int Id { get; set; }

        [Required]
        public int? ClienteId { get; set; }

        [Required]
        public int? PropiedadId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        public int PlazoMeses { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,4)")]
        public decimal TasaEfectivaAnual { get; set; }

        [Required]
        [StringLength(3)]
        public string Moneda { get; set; } = "PEN";

        [DataType(DataType.Date)]
        public DateTime FechaDesembolso { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CuotaMensual { get; set; }

        // Para más adelante (cuando hagamos VAN y TIR)
        [Column(TypeName = "decimal(18,2)")]
        public decimal Van { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Tir { get; set; }

        public DateTime FechaSimulacion { get; set; }

        [StringLength(256)]
        public string? Usuario { get; set; }
    }
}
