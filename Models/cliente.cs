using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CreditoMiVivienda.Web.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombres { get; set; } = null!;

        [Required, StringLength(100)]
        public string Apellidos { get; set; } = null!;

        [Required, StringLength(8, MinimumLength = 8)]
        public string Dni { get; set; } = null!;

        [Required]
        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]   // ← esto evita el warning del decimal
        public decimal IngresoMensual { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
