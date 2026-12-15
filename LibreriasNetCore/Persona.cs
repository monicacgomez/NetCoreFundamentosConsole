using System;
using System.Diagnostics;

namespace LibreriasNetCore
{
    #region Enumeraciones

    public enum TipoGenero
    {
        Masculino = 0,
        Femenino = 1,
        Otro = 2
    }

    public enum Paises
    {
        España,
        Italia,
        Portugal,
        Alemania,
        Polonia
    }

    #endregion

    public class Persona
    {
        //public Persona(string nombre, string apellidos)
        //{
            //this.Nombre = nombre;
            //this.Apellidos = apellidos;
            //Debug.WriteLine("Constructor de la clase Persona con parámetros");
        //}

        #region Propiedades

        //private string _DescriptionThis;
        //public string this[int index]
        //{
        //get
        //{
        //  return this._DescriptionThis;
        //}
        //set
        //{
        //Random random = new Random();
        //int dato = random.Next(1, 100);
        //this._DescriptionThis = "Descripción " + dato;
        //}
        //}

        private List<string> _Descripciones;
        public string this[int index]
        {
            get
            {
                return this._Descripciones[index];
            }
            set
            {
                Random random = new Random();
                int dato = random.Next(1, 100);
                this._Descripciones.Add("Descripción + " + dato);
            }
        }


        // Constructor con nombre y apellidos
        public Persona()
        {
            Debug.WriteLine("Constructor de la clase Persona vacío");
            this._Descripciones = new List<string>();
            this.Domicilio = new Direccion();
        }

        public Direccion Domicilio { get; set; }

        public Direccion DomicilioVacaciones { get; set; }

        public string Nombre { get; set; }

        public string Apellidos { get; set; }

        private int _Edad;

        public int Edad
        {
            get
            {
                return this._Edad;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("La edad no puede ser negativa");
                }
                else
                {
                    this._Edad = value;
                }
            }
        }

        private TipoGenero _Genero;

        public TipoGenero Genero
        {
            get
            {
                return this._Genero;
            }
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

        public Paises Pais { get; set; }

        #endregion


        #region Métodos
        public string Saludar()
        {
            return "Hola soy " + this.Nombre;
        }

        public string GetNombreCompleto()
        {
            return this.Nombre + " " + this.Apellidos;
        }

        #endregion

    }
}