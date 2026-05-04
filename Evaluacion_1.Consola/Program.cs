using Evaluacion_1.Back;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;


Persona persona = new Persona
{ Id = 1,
 DNI = "45348970",
Nombre = "Melisa" 
};



Alumno alumno = new Alumno
{
    Id = 2,
    DNI = "31355357",
    Nombre = "María",
    Materia = "Matemática II"
};

Empleado empleado = new Empleado
{
    Id = 3,
    DNI = "46505630",
    Nombre = "Lucas",
    Cuil = 1234567891
};

persona.MostrarInformacion();
alumno.MostrarInformacion();
empleado.MostrarInformacion();

