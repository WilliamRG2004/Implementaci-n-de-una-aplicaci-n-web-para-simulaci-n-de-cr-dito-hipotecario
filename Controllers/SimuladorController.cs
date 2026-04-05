using CreditoMiVivienda.Web.Data;
using CreditoMiVivienda.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CreditoMiVivienda.Web.Controllers
{
    [Authorize]
    public class SimuladorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SimuladorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Simulador
        [HttpGet]
        public IActionResult Index()
        {
            var model = new SimuladorCredito
            {
                Moneda = "PEN",
                FechaDesembolso = DateTime.Today
            };

            CargarListas(model);
            return View(model);
        }

        // POST: /Simulador
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(SimuladorCredito model)
        {
            // 🔹 Validar que la suma de gracias no pase el plazo
            if (model.MesesGraciaTotal + model.MesesGraciaParcial > model.PlazoMeses)
            {
                ModelState.AddModelError(string.Empty,
                    "La suma de meses de gracia no puede ser mayor al plazo total del crédito.");
            }

            if (!ModelState.IsValid)
            {
                CargarListas(model);
                return View(model);
            }

            // 1) Calcula la tabla con gracia total/parcial
            CalcularPlanFrances(model);

            // 2) Calcula VAN y TIR a partir de la tabla
            CalcularVanYTir(model);

            // 3) Guarda la simulación en la BD
            var simulacion = new SimulacionCredito
            {
                ClienteId = model.ClienteId,
                PropiedadId = model.PropiedadId,
                Monto = model.Monto,
                PlazoMeses = model.PlazoMeses,
                TasaEfectivaAnual = model.TasaEfectivaAnual,
                Moneda = model.Moneda,
                FechaDesembolso = model.FechaDesembolso,
                CuotaMensual = model.CuotaMensual,
                Van = model.Van,
                Tir = model.Tir,
                FechaSimulacion = DateTime.Now,
                Usuario = User.Identity?.Name
            };

            _context.SimulacionesCredito.Add(simulacion);
            _context.SaveChanges();

            // 4) Recargar listas y devolver la vista
            CargarListas(model);
            return View(model);
        }

        private void CargarListas(SimuladorCredito model)
        {
            model.Clientes = _context.Clientes
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            model.Propiedades = _context.Propiedades
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.NombreProyecto + " - " + p.Distrito
                })
                .ToList();
        }

        // 🔹 Método francés con gracia total y parcial
        private void CalcularPlanFrances(SimuladorCredito model)
        {
            model.PlanPagos.Clear();

            decimal monto = model.Monto;
            int nTotal = model.PlazoMeses;
            int graciaTotal = model.MesesGraciaTotal;
            int graciaParcial = model.MesesGraciaParcial;

            if (graciaTotal < 0) graciaTotal = 0;
            if (graciaParcial < 0) graciaParcial = 0;
            if (graciaTotal + graciaParcial > nTotal)
            {
                graciaParcial = Math.Max(0, nTotal - graciaTotal);
            }

            double tea = (double)model.TasaEfectivaAnual / 100.0;
            double iMensual = Math.Pow(1 + tea, 1.0 / 12.0) - 1.0;

            decimal saldo = monto;
            DateTime fecha = model.FechaDesembolso;
            int numCuota = 0;

            // 1) Gracia total: no hay pago, se capitaliza el interés
            for (int k = 0; k < graciaTotal; k++)
            {
                numCuota++;
                decimal interes = Math.Round(saldo * (decimal)iMensual, 2);
                decimal cuota = 0;
                decimal amortizacion = 0;
                decimal saldoFinal = saldo + interes;

                fecha = fecha.AddMonths(1);

                model.PlanPagos.Add(new CuotaDetalle
                {
                    NumeroCuota = numCuota,
                    FechaPago = fecha,
                    SaldoInicial = saldo,
                    Cuota = cuota,
                    Interes = interes,
                    Amortizacion = amortizacion,
                    SaldoFinal = saldoFinal
                });

                saldo = saldoFinal;
            }

            // 2) Gracia parcial: se pagan solo intereses
            for (int k = 0; k < graciaParcial; k++)
            {
                numCuota++;
                decimal interes = Math.Round(saldo * (decimal)iMensual, 2);
                decimal cuota = interes;
                decimal amortizacion = 0;
                decimal saldoFinal = saldo;

                fecha = fecha.AddMonths(1);

                model.PlanPagos.Add(new CuotaDetalle
                {
                    NumeroCuota = numCuota,
                    FechaPago = fecha,
                    SaldoInicial = saldo,
                    Cuota = cuota,
                    Interes = interes,
                    Amortizacion = amortizacion,
                    SaldoFinal = saldoFinal
                });
            }

            // 3) Periodo de amortización con cuota francesa
            int nAmortizacion = nTotal - graciaTotal - graciaParcial;
            if (nAmortizacion <= 0)
            {
                model.CuotaMensual = 0;
                return;
            }

            double cuotaDouble = (double)saldo *
                                 (iMensual / (1 - Math.Pow(1 + iMensual, -nAmortizacion)));
            decimal cuotaConstante = Math.Round((decimal)cuotaDouble, 2);
            model.CuotaMensual = cuotaConstante;

            for (int k = 0; k < nAmortizacion; k++)
            {
                numCuota++;
                decimal interes = Math.Round(saldo * (decimal)iMensual, 2);
                decimal amortizacion = Math.Round(cuotaConstante - interes, 2);
                decimal saldoFinal = saldo - amortizacion;

                // Ajuste última cuota para que el saldo termine exactamente en 0
                if (k == nAmortizacion - 1)
                {
                    amortizacion = saldo;
                    saldoFinal = 0;
                }

                fecha = fecha.AddMonths(1);

                model.PlanPagos.Add(new CuotaDetalle
                {
                    NumeroCuota = numCuota,
                    FechaPago = fecha,
                    SaldoInicial = saldo,
                    Cuota = cuotaConstante,
                    Interes = interes,
                    Amortizacion = amortizacion,
                    SaldoFinal = saldoFinal
                });

                saldo = saldoFinal;
            }
        }

        // 🔹 Cálculo de VAN y TIR
        private void CalcularVanYTir(SimuladorCredito model)
        {
            if (model.PlanPagos == null || !model.PlanPagos.Any())
            {
                model.Van = 0;
                model.Tir = 0;
                return;
            }

            // Flujo de caja: t=0 desembolso (negativo), luego cuotas (positivas)
            var flujos = new List<decimal>();
            flujos.Add(-model.Monto);
            foreach (var cuota in model.PlanPagos)
            {
                flujos.Add(cuota.Cuota);
            }

            // Usamos la misma TEA como tasa de descuento para el VAN
            double tea = (double)model.TasaEfectivaAnual / 100.0;
            double rDescMensual = Math.Pow(1 + tea, 1.0 / 12.0) - 1.0;

            // VAN
            double van = 0.0;
            for (int t = 0; t < flujos.Count; t++)
            {
                double cf = (double)flujos[t];
                van += cf / Math.Pow(1 + rDescMensual, t);
            }
            model.Van = Math.Round((decimal)van, 2);

            // TIR por bisección (tasa mensual)
            double low = 0.000001;
            double high = 1.0; // 100% mensual
            for (int iter = 0; iter < 50; iter++)
            {
                double mid = (low + high) / 2.0;
                double npvMid = 0.0;

                for (int t = 0; t < flujos.Count; t++)
                {
                    double cf = (double)flujos[t];
                    npvMid += cf / Math.Pow(1 + mid, t);
                }

                if (npvMid > 0)
                    low = mid;
                else
                    high = mid;
            }

            double tirMensual = (low + high) / 2.0;
            double tirAnual = Math.Pow(1 + tirMensual, 12.0) - 1.0;

            model.Tir = Math.Round((decimal)(tirAnual * 100.0), 2); // en %
        }
    }
}
