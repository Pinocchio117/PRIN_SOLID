using PRIN_SOLID.OCP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.LSP
{
    public static class ProcesadorPagosHelper
    {
        public static void ProcesarPago(IProcesadorPago procesador, decimal monto)
        {
            procesador.Procesar(monto);
        }
    }
}
