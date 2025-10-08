using System;

namespace ComunidadEducativa.Models
{
    public class Docente : Empleado
    {
        public string Materia { get; set; }

        public Docente(string nombre, int edad, string materia)
            : base(nombre, edad, "Docente")
        {
            Materia = materia;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Materia: {Materia}");
        }
    }
}
