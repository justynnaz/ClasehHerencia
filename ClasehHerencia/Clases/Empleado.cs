using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasehHerencia.Clases
{
    public class Empleado : Persona
    {
        private string cargo;
        private double salario;

        public Empleado(int id, string cedula, string nombres, string apellidos, int edad, string color, string cargo, double salario)
            : base(id, cedula, nombres, apellidos, edad, color)
        {
            this.cargo = cargo;
            this.salario = salario;
        }

        public string Cargo { get => cargo; }
        public double Salario { get => salario; }
    }
}

