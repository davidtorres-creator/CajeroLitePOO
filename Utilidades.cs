using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO
{
    public static class Utilidades
    {
        public static bool ValidarMontoPositivo(decimal monto) => monto > 0m;

        public static bool ValidarPin(string pin) =>
            !string.IsNullOrEmpty(pin) &&
            pin.Length >= 4 &&
            pin.Length <= 8 &&
            int.TryParse(pin, out _);

        public static void MostrarEncabezado(string titulo)
        {
            Console.Clear();
            Console.WriteLine("=======================================");
            Console.WriteLine(titulo);
            Console.WriteLine("=======================================\n");
        }

        public static void MostrarError(string mensaje) =>
            Console.WriteLine($"[ERROR] {mensaje}");

        public static void MostrarOk(string mensaje) =>
            Console.WriteLine($"[OK] {mensaje}");

        public static void PausarEjecucion()
        {
            Console.WriteLine("\nPresione ENTER para continuar...");
            Console.ReadLine();
        }

        public static string LeerClaveOculta()
        {
            var sb = new StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                    break;

                if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
                {
                    sb.Length--;
                    Console.Write("\b \b");
                    continue;
                }

                if (char.IsDigit(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    Console.Write("*"); // <-- muestra asteriscos
                }
            }

            Console.WriteLine();
            return sb.ToString();
        }

    }
}
