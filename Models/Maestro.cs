using System;

namespace ComunidadEducativa.Models
{
    public class Maestro : Docente
    {
        public string Grado { get; set; }

        public Maestro(string nombre, int edad, string materia, string grado)
            : base(nombre, edad, materia)
        {
            Grado = grado;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Grado: {Grado}");
        }
    }
}
