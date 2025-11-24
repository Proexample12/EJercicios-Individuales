using System;
using System.Collections.Generic;

namespace Busqueda_en_Matriz_2D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rnd = new Random();
            const int filas = 10;
            const int columnas = 10;
            int[,] matriz = new int[filas, columnas];

            // Rellenar matriz con números aleatorios 0..99
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    matriz[i, j] = rnd.Next(0, 100);
                }
            }

            Console.WriteLine("Matriz 10x10 generada:");
            ImprimirMatriz(matriz);

            Console.WriteLine();
            Console.Write("Ingrese el número a buscar: ");
            int valor;
            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Entrada inválida. Ingrese un número entero: ");
            }

            var (posiciones, iteraciones) = BuscarExhaustiva(matriz, valor);

            Console.WriteLine();
            if (posiciones.Count > 0)
            {
                Console.WriteLine($"Valor {valor} encontrado en {posiciones.Count} posición(es):");
                foreach (var p in posiciones)
                {
                    // Mostrar en formato (fila, columna) 0-based y posición 1-based
                    Console.WriteLine($" - índice 0-based: ({p.Item1}, {p.Item2})  —  posición 1-based: ({p.Item1 + 1}, {p.Item2 + 1})");
                }
            }
            else
            {
                Console.WriteLine($"Valor {valor} no encontrado en la matriz.");
            }

            Console.WriteLine($"Iteraciones realizadas: {iteraciones}");
            Console.WriteLine();
            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }

        // Imprime la matriz en consola
        static void ImprimirMatriz(int[,] mat)
        {
            int filas = mat.GetLength(0);
            int columnas = mat.GetLength(1);
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"{mat[i, j],3} ");
                }
                Console.WriteLine();
            }
        }

        // Búsqueda exhaustiva: devuelve lista de posiciones encontradas y número de iteraciones realizadas
        static (List<Tuple<int,int>> posiciones, int iteraciones) BuscarExhaustiva(int[,] mat, int valor)
        {
            var posiciones = new List<Tuple<int,int>>();
            int filas = mat.GetLength(0);
            int columnas = mat.GetLength(1);
            int iteraciones = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    iteraciones++;
                    if (mat[i, j] == valor)
                    {
                        posiciones.Add(Tuple.Create(i, j));
                    }
                }
            }

            return (posiciones, iteraciones);
        }
    }
}
