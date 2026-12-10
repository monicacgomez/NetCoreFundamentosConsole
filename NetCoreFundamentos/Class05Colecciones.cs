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
        public void GenerarColeccionNumeros()
        {
            // Creación de colección de números
            List<int> numeros = new List<int>();

            // Creación del generador aleatorio
            Random generador = new Random();

            // Número de elementos a generar
            int cantidad = 10;

            // Generación de números aleatorios
            for (int i = 0; i < cantidad; i++)
            {
                int numeroAleatorio = generador.Next(1, 101); // Genera un número aleatorio entre 1 y 100
                numeros.Add(numeroAleatorio);
            }

            // Mostrar los números generados
            Console.WriteLine("Números generados:");
            foreach (int numero in numeros)
            {
                Console.Write(numero);
            }

            // Calcular la suma, el máximo y el mínimo
            int suma = 0;
            int maximo = numeros[0];
            int minimo = numeros[0];

            foreach (int numero in numeros)
            {
                suma += numero;
                if (numero > maximo)
                    maximo = numero;
                if (numero < minimo)
                    minimo = numero;
            }

            // Mostrar los resultados
            Console.WriteLine("Suma: " + suma);
            Console.WriteLine("Máximo: " + maximo);
            Console.WriteLine("Mínimo: " + minimo);
        }
    }
}