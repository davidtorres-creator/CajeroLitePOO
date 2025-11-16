using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO
{
    public class Cuenta
    {
        public decimal Saldo { get; private set; }

        public Cuenta(decimal saldoInicial = 0m)
        {
            Saldo = Math.Max(0m, saldoInicial);
        }

        public bool Depositar(decimal monto)
        {
            if (!Utilidades.ValidarMontoPositivo(monto)) return false;
            Saldo += monto;
            return true;
        }

        public bool Retirar(decimal monto)
        {
            if (!Utilidades.ValidarMontoPositivo(monto)) return false;
            if (monto > Saldo) return false;
            Saldo -= monto;
            return true;
        }

        public string ObtenerSaldoFormateado() => Saldo.ToString("C");
    }
}
