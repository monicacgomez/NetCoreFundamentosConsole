using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Director : Empleado
    {
        //Sobreescribimos el método de vacaciones
        public new int GetDiasVacaciones()
        {
            // Capturamos las vacaciones de un empleado
            int vacasempleado = base.GetDiasVacaciones();
            Debug.WriteLine("Vacaciones Director");
            return vacasempleado + 8;
        }

        public Director()
        {
            Debug.WriteLine("Constructor Director vacío");
            this.SalarioMinimo += 200;
        }
    }
}