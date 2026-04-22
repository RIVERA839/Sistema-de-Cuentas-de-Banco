using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Cuentas_de_Banco
{
    public interface ICuenta
    {
        void MostrarTipoCuenta();
    }


    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Seleccione tipo de cuenta:");
                Console.WriteLine("1. Cuenta de ahorro");
                Console.WriteLine("2. Cuenta corriente");
                Console.WriteLine("3. Cuenta empresarial");
                Console.WriteLine("4. Salir");

                string opcion = Console.ReadLine();

                if (opcion == "4")
                    break;

                string tipoCuenta = "";

                switch (opcion)
                {
                    case "1":
                        tipoCuenta = "ahorro";
                        break;
                    case "2":
                        tipoCuenta = "corriente";
                        break;
                    case "3":
                        tipoCuenta = "empresarial";
                        break;
                    default:
                        Console.WriteLine("Opción inválida");
                        continue;
                }

                ICuenta cuenta = CuentaFactory.CrearCuenta(tipoCuenta);
                cuenta.MostrarTipoCuenta();

                Console.WriteLine();
            }

            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }
    }
}