using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.OCP
{
    public class OCP_Original
    {
        // La clase CalculadoraDeDescuentos realizara cálculos de 
        // descuentos en base al tipo de cliente.
        public double CalcularDescuento(string tipoCliente, double precio)
        {
            if (tipoCliente == "Regular")
                return precio * 0.05;
            else if (tipoCliente == "Premium")
                return precio * 0.10;
            else
                return 0;
        }
    }
}
