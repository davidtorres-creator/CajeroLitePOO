using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO
{
    class Program
    {
        static void Main(string[] args)
        {
            var usuarios = new List<Usuario1>
            {
                new Usuario1(1, "Ana Pérez", "1234", new Cuenta(150_000m)),
                new Usuario1(2, "Luis Gómez", "4321", new Cuenta(20_000m))
            };

            var cajero = new Cajero(usuarios);
            cajero.Iniciar();
        }
    }
}
