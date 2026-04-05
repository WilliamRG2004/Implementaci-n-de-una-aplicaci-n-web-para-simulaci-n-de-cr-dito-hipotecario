namespace CreditoMiVivienda.Web.Models
{
    public class SimulacionHistorial
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = "";
        public string Propiedad { get; set; } = "";
        public decimal Monto { get; set; }
        public int PlazoMeses { get; set; }
        public decimal TasaEfectivaAnual { get; set; }
        public string Moneda { get; set; } = "";
        public decimal Van { get; set; }
        public decimal Tir { get; set; }
        public DateTime FechaSimulacion { get; set; }
    }
}
