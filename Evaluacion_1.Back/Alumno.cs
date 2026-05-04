using System;
using System.Collections.Generic;
using System.Text;

namespace Evaluacion_1.Back
{
    public class Alumno : IPersona
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public string Materia { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, DNI: {DNI}, Nombre: {Nombre}, Materia: {Materia}");
        }
    }
}
