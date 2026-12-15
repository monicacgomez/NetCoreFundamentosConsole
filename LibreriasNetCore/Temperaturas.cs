using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{
    public class Temperaturas
    {
        public string Nombre { get; set; }
        public int TemperaturaMaxima { get; set; }
        public int TemperaturaMinima { get; set; }

        public int GetTemperaturaMedia()
        {
            return (TemperaturaMaxima + TemperaturaMinima) / 2;
        }
    }
}