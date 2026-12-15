using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Empleado: Persona
    {
        public int SalarioMinimo { get; set; }
        public Empleado()
        {
            Debug.WriteLine("Constructor empleado vacío");
            this.SalarioMinimo = 1600;
        }

        public int GetSalarioMinimo()
        {
            return this.SalarioMinimo;
        }


        //public Empleado(string nombre, string apellidos)
            //:base(nombre, apellidos)
        //{
            //this.Nombre = nombre;
            //this.Apellidos = apellidos;
            //Debug.WriteLine("Empleado con nombre y apellidos");
        //}
    }
}
