using System;
using System.Linq;

namespace BusquedaBinariaEnUnaListaOrdenada
{
    public class Program
    {
        static void Main(string[] args)
        {
            var rnd = new Random();

            int[] lista = new int[30];
            for (int i = 0; i < lista.Length; i++)
            {
                lista[i] = rnd.Next(0, 100);
            }

            Array.Sort(lista);

            
            Console.WriteLine(string.Join(", ", lista));
            Console.WriteLine();

            Console.Write("Ingrese el número a buscar: ");
            int numeroBuscado;
            while (!int.TryParse(Console.ReadLine(), out numeroBuscado))
            {
                Console.Write("Entrada inválida. Ingrese un número entero: ");
            }


            Console.WriteLine("¿Mostrar paso a paso (pausar en cada iteración)? (s/n): ");
            bool pasoAPaso = Console.ReadLine().Trim().ToLower() == "s";
            Console.WriteLine();
            int indice = BusquedaBinaria(lista, numeroBuscado, pasoAPaso);

            if (indice != -1)
            {
                
                Console.WriteLine();
                Console.WriteLine($"Número encontrado en el índice {indice} (posición {indice + 1}).");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Número no encontrado en la lista.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }

        // Búsqueda binaria manual que muestra el proceso paso a paso
        // Si pasoAPaso == true se pausa tras cada iteración hasta que el usuario presione Enter
        static int BusquedaBinaria(int[] arr, int valor, bool pasoAPaso)
        {
            int bajo = 0;
            int alto = arr.Length - 1;
            int iter = 1;

            while (bajo <= alto)
            {
                int medio = (bajo + alto) / 2;

                // Cabecera de la iteración
                Console.WriteLine($"--- Iteración {iter} ---");
                Console.WriteLine($"Rango de búsqueda: bajo = {bajo}, alto = {alto}");
                Console.WriteLine($"Índice medio = {medio}, valor_medio = {arr[medio]}");

                // Mostrar sublista con índices para entender la posición real
                var elementos = Enumerable.Range(bajo, alto - bajo + 1)
                                         .Select(i => $"{i}:{arr[i]}")
                                         .ToArray();
                Console.WriteLine("Sublista actual (índice:valor): " + string.Join(", ", elementos));

                // Comparación y decisión
                if (arr[medio] == valor)
                {
                    Console.WriteLine("-> Coincidencia encontrada en la mitad.");
                    return medio;
                }
                else if (arr[medio] < valor)
                {
                    Console.WriteLine($"-> {valor} > {arr[medio]}  => Buscamos a la derecha (nuevo bajo = {medio + 1}).");
                    bajo = medio + 1;
                }
                else
                {
                    Console.WriteLine($"-> {valor} < {arr[medio]}  => Buscamos a la izquierda (nuevo alto = {medio - 1}).");
                    alto = medio - 1;
                }

                Console.WriteLine(); 

                if (pasoAPaso)
                {
                    Console.Write("Pulse Enter para continuar a la siguiente iteración...");
                    Console.ReadLine();
                }

                iter++;
            }

            Console.WriteLine("Se agotó el rango sin encontrar el valor.");
            return -1;
        }
    }
}
