using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Cuentas_de_Banco
{
    public class CuentaFactory
    {
        public static ICuenta CrearCuenta(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "ahorro":
                    return new CuentaAhorro();
                case "corriente":
                    return new CuentaCorriente();
                case "empresarial":
                    return new CuentaEmpresarial();
                default:
                    throw new ArgumentException("Tipo de cuenta no válido");
            }
        }
    }
}
