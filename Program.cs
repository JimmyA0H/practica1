using System;
using ComunidadEducativa.Models;

namespace ComunidadEducativa
{
    class Program
    {
        static void Main(string[] args)
        {
            Estudiante e1 = new Estudiante("Carlos Pérez", 20, "Informática");
            e1.MostrarInformacion();

            Console.WriteLine("\n---\n");

            Maestro m1 = new Maestro("Ana Gómez", 35, "Matemáticas", "Secundaria");
            m1.MostrarInformacion();
        }
    }
}
