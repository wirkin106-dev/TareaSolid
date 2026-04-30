using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.ISP
{
    public interface ITrabajo
    {
        void Trabajar();
        void Descansar();
        void Comer();
    }

    public class Programador : ITrabajo
    {
        public void Trabajar()
        {
            Console.WriteLine("Escribiendo código...");
        }

        public void Descansar()
        {
            Console.WriteLine("Descansando...");
        }

        public void Comer()
        {
            Console.WriteLine("Comiendo...");
        }
    }

    public class Gerente : ITrabajo
    {
        public void Trabajar()
        {
            Console.WriteLine("Gestionando proyectos...");
        }

        public void Descansar()
        {
            Console.WriteLine("Descansando...");
        }

        public void Comer()
        {
            Console.WriteLine("Comiendo...");
        }
    }
}