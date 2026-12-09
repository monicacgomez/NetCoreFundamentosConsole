using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class01Prueba
    {
        // LOS MÉTODOS DE EJECUCIÓN NOS PERMITEN LLAMARLOS DESDE OTRAS CLASES
        public static void MensajePrueba() 
        {
            Console.WriteLine("Soy un método de prueba de la clase Class01Prueba");
        }
        public static string MensajeBienvenida(string nombre)
        {
            return "Bienvenido " + nombre;
        }
        public static int SumarNumeros(int numero1, int numero2)
        {
            return numero1 + numero2;
        }
    }
}
