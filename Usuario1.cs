using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;


namespace CajeroLitePOO
{
    public class Usuario1
    {
        public int IdUsuario { get; }
        public string Nombre { get; set; }
        public Cuenta Cuenta { get; set; }

        private string PinHash { get; set; }

        public Usuario1(int id, string nombre, string pinInicial, Cuenta cuenta)
        {
            IdUsuario = id;
            Nombre = nombre ?? "SinNombre";
            Cuenta = cuenta ?? new Cuenta();
            PinHash = HashPin(pinInicial);
        }

        public bool ValidarPin(string pin) => HashPin(pin) == PinHash;

        public bool CambiarPin(string pinActual, string nuevoPin)
        {
            if (!ValidarPin(pinActual)) return false;
            if (!Utilidades.ValidarPin(nuevoPin)) return false;
            PinHash = HashPin(nuevoPin);
            return true;
        }

        private static string HashPin(string pin)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(pin));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
