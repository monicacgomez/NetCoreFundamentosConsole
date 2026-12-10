using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public enum TipoGenero
    {
        Masculino = 0,
        Femenino = 1,
        Otro = 2
    }

    public enum Paises { España, Italia, Portugal, Alemania, Polonia }

    public class Persona
    {
        private TipoGenero _Genero
        {
            get { return this._Genero; }
            set
            {
                if (value != TipoGenero.Masculino
                    && value != TipoGenero.Femenino
                    && value != TipoGenero.Otro)
                {
                    throw new Exception("El género no es válido");
                }
                else
                {
                    this._Genero = value;
                }
            }
        }

        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public TipoGenero Genero { get; set; }
        public Paises Pais { get; set; }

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