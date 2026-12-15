using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Empleado : Persona
    {
        protected int SalarioMinimo { get; set; }
        public Empleado()
        {
            Debug.WriteLine("Constructor Empleado vacío");
            this.SalarioMinimo = 1600;
        }

        public int GetDiasVacaciones()
        {
            Debug.WriteLine("Vacaciones Empleado");
            return 22;
        }


        public int GetSalarioMinimo()
        {
            return this.SalarioMinimo;
        }

        //public Empleado(string nombre, string apellidos)
        //    :base(nombre, apellidos)
        //{
        //    Debug.WriteLine("Constructor Empleado con nombre y apellidos");
        //    this.Nombre = nombre;
        //    this.Apellidos = apellidos;
        //}
    }
}