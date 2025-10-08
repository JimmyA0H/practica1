using System;

namespace ComunidadEducativa.Models
{
    public class Administrativo : Empleado
    {
        public string Departamento { get; set; }

        public Administrativo(string nombre, int edad, string departamento)
            : base(nombre, edad, "Administrativo")
        {
            Departamento = departamento;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Departamento: {Departamento}");
        }
    }
}
