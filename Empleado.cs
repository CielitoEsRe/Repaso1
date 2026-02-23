using System;
using System.Collections.Generic;
using System.Text;

namespace Repaso1
{
    internal class Empleado
    {
        int numEmpleado;
        string nombre;
        string apellido;
        decimal sueldoHora;

        public int NumEmpleado { get => numEmpleado; set => numEmpleado = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public decimal SueldoHora { get => sueldoHora; set => sueldoHora = value; }
    }
}
