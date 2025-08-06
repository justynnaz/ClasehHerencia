using ClasehHerencia.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasehHerencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Empleado empleado = new Empleado(1, "0958163479", "Justyn Ismael", "Abad Zuñiga", 18, "mestizo", "Chef de Cocina", 1000);
            Console.WriteLine("Datos del Empleado:");
            Console.WriteLine($"ID: {empleado.Id}");
            Console.WriteLine($"Cédula: {empleado.Cedula}");
            Console.WriteLine($"Nombres: {empleado.Nombres}");
            Console.WriteLine($"Apellidos: {empleado.Apellidos}");
            Console.WriteLine($"Edad: {empleado.Edad}");
            Console.WriteLine($"Color: {empleado.Color}");
            Console.WriteLine($"Cargo: {empleado.Cargo}");
            Console.WriteLine($"Salario: {empleado.Salario}");
            Console.ReadKey();

            
            Estudiante estudiante = new Estudiante(2, "0958163479", "Justyn Ismael", "Abad Zuñiga", 18, "mestizo", "Gastronomía", 8);
            Console.WriteLine("\nDatos del Estudiante:");
            Console.WriteLine($"ID: {estudiante.Id}");
            Console.WriteLine($"Cédula: {estudiante.Cedula}");
            Console.WriteLine($"Nombres: {estudiante.Nombres}");
            Console.WriteLine($"Apellidos: {estudiante.Apellidos}");
            Console.WriteLine($"Edad: {estudiante.Edad}");
            Console.WriteLine($"Color: {estudiante.Color}");
            Console.WriteLine($"Carrera: {estudiante.Carrera}");
            Console.WriteLine($"Promedio: {estudiante.Promedio}");
            Console.ReadKey();

           
        }
    }
}
