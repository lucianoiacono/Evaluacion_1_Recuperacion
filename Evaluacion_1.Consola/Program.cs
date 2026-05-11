using System.Net;
using Evaluacion_1.Back;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Solución del ejercicio");
Console.WriteLine("----------------------");

Generica<Empleado> empleadoGenerica = new Generica<Empleado>();
Generica<Alumno> alumnoGenerica = new Generica<Alumno>();
Generica<Persona> personaGenerica = new Generica<Persona>();





empleadoGenerica._Guardar = {Id}= 1, {DNI} = "12345679", {Nombre} = "Miguel Sosa", {Materia} = "Matemáticas";

alumnoGenerica = ( {Id} = 2, {DNI} = "12345678", {Nombre} = "Juan Pérez", {Materia} = "Lengua" );

personaGenerica = (Id = 3, DNI = "12345666", {Nombre} = "Lucia Rosa", {Materia} = "Ingles" );




empleadoGenerica.MostrarInformacion();
alumnoGenerica.MostrarInformacion();
personaGenerica.MostrarInformacion();
