using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.OCP
{
    public interface IProcesadorPago
    {
        void Procesar(decimal monto);
    }
}
