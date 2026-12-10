using System;
using System.Collections.Generic;
using System.Text;


// Enunciado: Quiero un método que se llamará GenerarColeccionNumeros()
// Dicho método, generará números aleatorios.
// Lo que quiero es ver todos los números y visualizar la suma, el máximo y el mínimo
// Lo haremos con una colección.
// List<int> numeros = new List<int>

namespace NetCoreFundamentos
{
    internal class Class05Colecciones
    {
        public static void GenerarColeccionNumeros()
        {
            Random random = new Random();
            List<int> numeros = new List<int>();
            for (int i = 1; i <= 5; i++)
            {
                int aleat = random.Next(1, 255);
                numeros.Add(aleat);
            }
            Console.WriteLine("Colección de números generada:");
            int suma = 0;
            int maximo = 0;
            int minimo = 255;
            foreach (int numero in numeros)
            {
                maximo = Math.Max(maximo, numero);
                minimo = Math.Min(minimo, numero);
                suma += numero;
                Console.WriteLine(numero);
            }
            Console.WriteLine("Suma de los números: " + suma);
            Console.WriteLine("Máximo: " + maximo);
            Console.WriteLine("Mínimo: " + minimo);
        }
    }
}