using System;

namespace ComunidadEducativa.Models
{
    public class ExAlumno : MiembroDeLaComunidad
    {
        public int AñoEgreso { get; set; }

        public ExAlumno(string nombre, int edad, int añoEgreso)
            : base(nombre, edad)
        {
            AñoEgreso = añoEgreso;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Año de egreso: {AñoEgreso}");
        }
    }
}
