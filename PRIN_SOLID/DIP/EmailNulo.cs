using PRIN_SOLID.ISP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.DIP
{
    public class EmailNulo : INotificadorEmail
    {
        public void EnviarEmail(string mensaje) { }
    }
}
