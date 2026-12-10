using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        // Necesitamos una variable del mismo tipo que la propiedad. Dicha variable siempre será privada.
        private int _Edad;
        public int Edad
        {
            get {
                return this._Edad;
            }
            set {
                if (value < 0)
                {
                    throw new Exception ("La edad no puede ser negativa");
                }
                else
                {
                    this._Edad = value;
                }
            }
        }
    }
}