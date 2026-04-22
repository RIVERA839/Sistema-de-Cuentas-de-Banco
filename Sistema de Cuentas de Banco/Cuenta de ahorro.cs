using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Cuentas_de_Banco
{
    public class CuentaCorriente : ICuenta
    {
        public void MostrarTipoCuenta()
        {
            Console.WriteLine("Cuenta Corriente creada.");
        }
    }
}
