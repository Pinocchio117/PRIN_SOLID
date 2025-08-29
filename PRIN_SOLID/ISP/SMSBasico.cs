using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.ISP
{
    public class SMSBasico : INotificadorSMS
    {
        public void EnviarSMS(string mensaje)
        {
            Console.WriteLine($" SMS: {mensaje}");
        }
    }
}
