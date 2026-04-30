using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.LSP
{
    public class Vehiculo
    {
        public virtual void Conducir()
        {
            Console.WriteLine("Lógica de conducción.");
        }
    }

    public class Bicicleta : Vehiculo
    {
        public override void Conducir()
        {
            Console.WriteLine("Conducir bicicleta.");
        }
    }

    public class Coche : Vehiculo
    {
        public override void Conducir()
        {
            Console.WriteLine("Conducir coche.");
        }

        public void AbrirMaletero()
        {
            Console.WriteLine("Lógica para abrir maletero.");
        }
    }
}