using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO
{
    public class Cajero
    {
        private readonly List<Usuario1> _usuarios;
        private Usuario1 _sesionActual = null;

        public Cajero(IEnumerable<Usuario1> usuariosIniciales)
        {
            _usuarios = new List<Usuario1>(usuariosIniciales ?? Array.Empty<Usuario1>());
        }

        public void Iniciar()
        {
            Utilidades.MostrarEncabezado("Simulación Cajero - CajeroLitePOO");

            while (true)
            {
                if (_sesionActual == null)
                {
                    if (!Login()) break;
                }
                else
                {
                    MostrarMenuSesion();
                }
            }
        }

        private bool Login()
        {
            Console.WriteLine("1) Iniciar sesión   2) Salir");
            Console.Write("Selecciona opción: ");
            var opc = Console.ReadLine()?.Trim();
            if (opc == "2") return false;

            Console.Write("Ingrese ID usuario: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Utilidades.MostrarError("ID inválido");
                return true;
            }

            var usuario = _usuarios.Find(u => u.IdUsuario == id);
            if (usuario == null)
            {
                Utilidades.MostrarError("Usuario no encontrado");
                return true;
            }

            Console.Write("Ingrese PIN: ");
            var pin = Utilidades.LeerClaveOculta();

            if (!usuario.ValidarPin(pin))
            {
                Utilidades.MostrarError("PIN incorrecto");
                return true;
            }

            _sesionActual = usuario;
            Utilidades.MostrarOk($"Bienvenido {usuario.Nombre}");
            return true;
        }

        private void CerrarSesion()
        {
            Utilidades.MostrarOk($"Cerrando sesión de {_sesionActual.Nombre}");
            _sesionActual = null;
        }

        private void MostrarMenuSesion()
        {
            Utilidades.MostrarEncabezado($"Usuario: {_sesionActual.Nombre}");

            Console.WriteLine("1) Consultar saldo");
            Console.WriteLine("2) Depositar");
            Console.WriteLine("3) Retirar");
            Console.WriteLine("4) Cambiar PIN");
            Console.WriteLine("5) Cerrar sesión");
            Console.Write("Opción: ");

            var opt = Console.ReadLine()?.Trim();

            switch (opt)
            {
                case "1":
                    Console.WriteLine($"Saldo disponible: {_sesionActual.Cuenta.ObtenerSaldoFormateado()}");
                    break;

                case "2":
                    ProcesarDeposito();
                    break;

                case "3":
                    ProcesarRetiro();
                    break;

                case "4":
                    ProcesarCambioPin();
                    break;

                case "5":
                    CerrarSesion();
                    break;

                default:
                    Utilidades.MostrarError("Opción inválida");
                    break;
            }

            Utilidades.PausarEjecucion();
        }

        private void ProcesarDeposito()
        {
            Console.Write("Monto a depositar: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                Utilidades.MostrarError("Monto inválido");
                return;
            }

            if (_sesionActual.Cuenta.Depositar(monto))
                Utilidades.MostrarOk($"Depósito exitoso. Nuevo saldo: {_sesionActual.Cuenta.ObtenerSaldoFormateado()}");
            else
                Utilidades.MostrarError("No se pudo realizar el depósito");
        }

        private void ProcesarRetiro()
        {
            Console.Write("Monto a retirar: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                Utilidades.MostrarError("Monto inválido");
                return;
            }

            if (_sesionActual.Cuenta.Retirar(monto))
                Utilidades.MostrarOk($"Retiro exitoso. Nuevo saldo: {_sesionActual.Cuenta.ObtenerSaldoFormateado()}");
            else
                Utilidades.MostrarError("Saldo insuficiente o monto inválido");
        }

        private void ProcesarCambioPin()
        {
            Console.Write("PIN actual: ");
            var actual = Utilidades.LeerClaveOculta();

            Console.Write("Nuevo PIN (4-8 dígitos): ");
            var nuevo = Utilidades.LeerClaveOculta();

            if (_sesionActual.CambiarPin(actual, nuevo))
                Utilidades.MostrarOk("PIN cambiado con éxito");
            else
                Utilidades.MostrarError("No se pudo cambiar el PIN");
        }
    }
}
