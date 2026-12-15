using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace LibreriasNetCore
{
    public class Direccion
    {
        public string Calle { get; set; }
        public string Ciudad { get; set; }
        public string CodigoPostal { get; set; }

        // Vamos a crear algunos constructores
        // Sin parámetros
        public Direccion()
        {
            Debug.WriteLine("Constructor sin parámetros");
        }

        // Con parámetros
        public Direccion(string calle, string ciudad, string codigoPostal)
        {
            this.Calle = calle;
            this.Ciudad = ciudad;
            this.CodigoPostal = codigoPostal;
            Debug.WriteLine("Constructor con parámetros");
        }

        // Con dos parámetros
        public Direccion(string calle, string ciudad)
        {
            this.Calle = calle;
            this.Ciudad = ciudad;
            Debug.WriteLine("Constructor con dos parámetros");
        }
    }
}
