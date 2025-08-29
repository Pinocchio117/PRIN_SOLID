using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.SRP
{
    public class CalculadoraImpuestos
    {
        public decimal Calcular(decimal monto)
        {
            return monto * 0.12m; // IVA 12%
        }
    }
}
