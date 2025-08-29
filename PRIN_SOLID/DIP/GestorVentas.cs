using PRIN_SOLID.ISP;
using PRIN_SOLID.OCP;
using PRIN_SOLID.SRP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.DIP
{
    public class GestorVentas
    {
        private readonly IProcesadorPago _procesadorPago;
        private readonly INotificadorEmail _notificadorEmail;
        private readonly INotificadorSMS _notificadorSMS;

        public GestorVentas(IProcesadorPago procesadorPago, INotificadorEmail notificadorEmail, INotificadorSMS notificadorSMS)
        {
            _procesadorPago = procesadorPago;
            _notificadorEmail = notificadorEmail;
            _notificadorSMS = notificadorSMS;
        }

        public void ProcesarVenta(Videojuego juego)
        {
            var impuestos = new CalculadoraImpuestos().Calcular(juego.Precio);
            var total = juego.Precio + impuestos;

            _procesadorPago.Procesar(total);
            _notificadorEmail.EnviarEmail($"Has comprado '{juego.Titulo}' por ${total} (incluye IVA)");
            _notificadorSMS.EnviarSMS($"Compra de '{juego.Titulo}' confirmada. Total: ${total}");
        }
    }
}
