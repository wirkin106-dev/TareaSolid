using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.SRP
{
    public class SRP_Solucion
    {
        // Al separar las responsabilidades, cumplimos el principio SRP.
    }

    public class Pedido
    {
        public void CrearPedido(string cliente, string producto)
        {
            Console.WriteLine($"Pedido creado para el cliente {cliente} con el producto {producto}.");
        }
    }

    public class GestorEnvio
    {
        public void EnviarPedido(string cliente, string direccion)
        {
            Console.WriteLine($"Pedido enviado a la dirección {direccion} para el cliente {cliente}.");
        }
    }

    public class GeneradorFactura
    {
        public void ImprimirFactura(string cliente, string producto)
        {
            Console.WriteLine($"Factura impresa para el cliente {cliente} con el producto {producto}.");
        }
    }
}