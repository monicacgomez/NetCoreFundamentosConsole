using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Director: Empleado
    {
        public Director()
        {
            Debug.WriteLine("Constructor director vacío");
            this.SalarioMinimo += 200;
        }
    }
}