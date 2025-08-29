using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRIN_SOLID.SRP
{
    public class Videojuego
    {
        public int IdJuego { get; }
        public string Titulo { get; }
        public decimal Precio { get; }

        public Videojuego(int idJuego, string titulo, decimal precio)
        {
            IdJuego = idJuego;
            Titulo = titulo;
            Precio = precio;
        }
    }
}
