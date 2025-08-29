using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.OCP
{
    public class PagoCripto : IProcesadorPago
    {
        public void Procesar(decimal monto)
        {
            Console.WriteLine($"Procesando pago con criptomonedas por ${monto}");
        }
    }
}
