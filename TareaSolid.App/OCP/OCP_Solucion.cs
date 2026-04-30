using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.OCP
{
    public abstract class DescuentoCliente
    {
        public abstract double CalcularDescuento(double precio);
    }

    public class ClienteRegular : DescuentoCliente
    {
        public override double CalcularDescuento(double precio)
            => precio * 0.05;
    }

    public class ClientePremium : DescuentoCliente
    {
        public override double CalcularDescuento(double precio)
            => precio * 0.10;
    }

    public class ClienteVIP : DescuentoCliente
    {
        public override double CalcularDescuento(double precio)
            => precio * 0.20;
    }
}