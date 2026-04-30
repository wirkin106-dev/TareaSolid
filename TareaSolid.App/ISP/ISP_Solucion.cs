using System;
using System.Collections.Generic;
using System.Text;

namespace TareaSolid.App.ISP
{
    public interface ITrabajar
    {
        void Trabajar();
    }

    public interface IDescansar
    {
        void Descansar();
    }

    public interface IComer
    {
        void Comer();
    }

    public class ProgramadorRefactorizado : ITrabajar, IDescansar, IComer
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

    public class GerenteRefactorizado : ITrabajar, IDescansar, IComer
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