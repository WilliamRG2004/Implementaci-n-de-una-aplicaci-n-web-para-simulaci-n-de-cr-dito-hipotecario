using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CreditoMiVivienda.Web.Models
{
    public class CuotaDetalle
    {
        public int NumeroCuota { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal Cuota { get; set; }
        public decimal Interes { get; set; }
        public decimal Amortizacion { get; set; }
        public decimal SaldoFinal { get; set; }
    }

    public class SimuladorCredito
    {
        // 🔹 Relación con cliente y propiedad
        [Display(Name = "Cliente")]
        public int? ClienteId { get; set; }

        [Display(Name = "Propiedad")]
        public int? PropiedadId { get; set; }

        public IEnumerable<SelectListItem> Clientes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Propiedades { get; set; } = new List<SelectListItem>();

        // 🔹 Datos del crédito
        [Required]
        [Display(Name = "Monto del crédito")]
        public decimal Monto { get; set; }

        [Required]
        [Display(Name = "Plazo (meses)")]
        public int PlazoMeses { get; set; }

       
        [Display(Name = "Meses de gracia total")]
        [Range(0, 120, ErrorMessage = "Ingrese un valor válido para gracia total.")]
        public int MesesGraciaTotal { get; set; }

        [Display(Name = "Meses de gracia parcial")]
        [Range(0, 120, ErrorMessage = "Ingrese un valor válido para gracia parcial.")]
        public int MesesGraciaParcial { get; set; }

        [Required]
        [Display(Name = "Tasa efectiva anual (%)")]
        public decimal TasaEfectivaAnual { get; set; }

        [Required]
        [Display(Name = "Moneda")]
        public string Moneda { get; set; } = "PEN";

        [Display(Name = "Fecha de desembolso")]
        [DataType(DataType.Date)]
        public DateTime FechaDesembolso { get; set; } = DateTime.Today;

        [Display(Name = "Cuota mensual")]
        public decimal CuotaMensual { get; set; }

       
        [Display(Name = "VAN del préstamo")]
        public decimal Van { get; set; }

        [Display(Name = "TIR del préstamo (%)")]
        public decimal Tir { get; set; }

        public List<CuotaDetalle> PlanPagos { get; set; } = new List<CuotaDetalle>();
    }
}
