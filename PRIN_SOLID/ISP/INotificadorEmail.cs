using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.ISP
{
    public interface INotificadorEmail
    {
        void EnviarEmail(string mensaje);
    }
}
