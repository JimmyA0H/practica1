using System;

namespace ComunidadEducativa.Models
{
    public class Administrador : Docente
    {
        public string Nivel { get; set; }

        public Administrador(string nombre, int edad, string materia, string nivel)
            : base(nombre, edad, materia)
        {
            Nivel = nivel;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Nivel: {Nivel}");
        }
    }
}
