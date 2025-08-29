using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.ISP
{
    public class EmailBasico : INotificadorEmail
    {
        public void EnviarEmail(string mensaje)
        {
            Console.WriteLine($" Email: {mensaje}");
        }
    }
}
