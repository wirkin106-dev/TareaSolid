using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.LSP
{
    public abstract class VehiculoBase
    {
        public abstract void Conducir();
    }

    public interface ITieneMailetero
    {
        void AbrirMaletero();
    }

    public class BicicletaRefactorizada : VehiculoBase
    {
        public override void Conducir()
        {
            Console.WriteLine("Conducir bicicleta correctamente.");
        }
    }

    public class CocheRefactorizado : VehiculoBase, ITieneMailetero
    {
        public override void Conducir()
        {
            Console.WriteLine("Conducir coche correctamente.");
        }

        public void AbrirMaletero()
        {
            Console.WriteLine("Abriendo maletero del coche.");
        }
    }
}