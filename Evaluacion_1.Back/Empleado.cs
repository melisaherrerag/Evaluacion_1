using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Evaluacion_1.Back
{
    public class Empleado : IPersona
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public int Cuil { get; set; } 

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, CUIL: {Cuil}, Nombre: {Nombre}");
        }
    }
}
