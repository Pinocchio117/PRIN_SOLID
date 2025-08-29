using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.ISP
{
    public interface INotificadorSMS
    {
        void EnviarSMS(string mensaje);
    }
}
