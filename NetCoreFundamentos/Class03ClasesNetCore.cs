using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class03ClasesNetCore
    {
        public static void ExecClaseDateTime()
        {
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Fecha actual: " + fecha);
            Console.WriteLine("Año: " + fecha.Year);
            Console.WriteLine("Mes: " + fecha.Month);
            Console.WriteLine("Día: " + fecha.Day);

            // Métodos de la clase DATE TIME
            fecha = fecha.AddDays(31);
            Console.WriteLine("Fecha + 31 días: " + fecha);
            Console.WriteLine("Fecha larga: " + fecha.ToLongDateString());

            // Métodos STATICS de la clase DATE TIME
            // 10/12/2026
            // Tenemos un método llamado ISLEAPYEAR que devuelve si un año es bisiesto o no --> fecha.IsLeapYear(2035);
            // Un método se llama siempre desde la clase, no desde la clase, no desde el objeto --> DDateTime.IsLeapYear(2035);
            Console.WriteLine("El año 2035, ¿es bisiesto? " + DateTime.IsLeapYear(2035));
        }

        public static void ExecClassChar()
        {
            // Todos sus métodos son estáticos (static), sirven para averiguar el tipo de carácter
            char letra = 'a';
            Console.WriteLine("La letra " + letra + " es una letra? " + char.IsLetter(letra));
            Console.WriteLine("La letra " + letra + " es un dígito? " + char.IsDigit(letra));
            Console.WriteLine("La letra " + letra + " es un símbolo? " + char.IsSymbol(letra));
            Console.WriteLine("La letra " + letra + " es un separador? " + char.IsSeparator(letra));
        }

        public static void ExecClassString()
        {
            string texto = "Hola mundo";
            Console.WriteLine("El texto es: " + texto);
            Console.WriteLine("El texto en mayúsculas es: " + texto.ToUpper());
            Console.WriteLine("El texto en minúsculas es: " + texto.ToLower());
            Console.WriteLine("El texto tiene " + texto.Length + " caracteres");
            Console.WriteLine("El texto tiene " + texto.Trim().Length + " caracteres sin espacios al principio y al final");

            // Métodos de la clase STRING
            // IndexOf nos devuelve la posición de un carácter o una palabra dentro de un string
            int posicion = texto.IndexOf("mundo");
            Console.WriteLine("La palabra 'mundo' está en la posición: " + posicion);

            // Substring nos devuelve una parte del string, a partir de una posición y con una longitud determinada
            string Subtexto = texto.Substring(5, 5);
            Console.WriteLine("El subtexto es: " + Subtexto);

            // Tenemos un concepto de POO llamada sobrecarga de métodos
            // Un método puede tener múltiples fomas y depende de sus parámetros
            // INDEXOF busca un carácter y nos devuelve una posición.
            int pos = texto.IndexOf("mundo");
            Console.WriteLine("La palabra 'mundo' está en la posición: " + pos); // Devuelve la posición 1
            pos = texto.IndexOf("mundo", 5); 
            Console.WriteLine("La palabra 'mundo' está en la posición: " + pos); // Devuelve la posición 5
        }
    }
}