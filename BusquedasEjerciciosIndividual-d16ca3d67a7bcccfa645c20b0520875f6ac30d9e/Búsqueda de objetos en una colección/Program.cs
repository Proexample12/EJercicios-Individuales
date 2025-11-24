using System;
using System.Collections.Generic;

namespace Búsqueda_de_objetos_en_una_colección
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Estudiantes> estudiantes = new List<Estudiantes>()
            {
                new Estudiantes(1, "Carlos"),
                new Estudiantes(2, "Ana"),
                new Estudiantes(3, "Beatriz"),
                new Estudiantes(4, "Daniel"),
                new Estudiantes(5, "Elena"),
                new Estudiantes(6, "Fernando"),
                new Estudiantes(7, "Gabriel"),
                new Estudiantes(8, "Hector"),
                new Estudiantes(9, "Isabel"),
                new Estudiantes(10, "Jorge")
            };

            // Ordenar la lista alfabéticamente por nombre para la búsqueda binaria (case-insensitive)
            estudiantes.Sort((a, b) => string.Compare(a.Nombre, b.Nombre, StringComparison.InvariantCultureIgnoreCase));

            Console.WriteLine("1. Buscar por ID (búsqueda lineal)");
            Console.WriteLine("2. Buscar por Nombre (búsqueda binaria)");
            Console.Write("Seleccione opción: ");

            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        BuscarPorId(estudiantes, id);
                    }
                    else
                    {
                        Console.WriteLine("ID inválido.");
                    }
                    break;

                case 2:
                    Console.Write("Ingrese nombre: ");
                    string nombre = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nombre))
                    {
                        BuscarPorNombre(estudiantes, nombre);
                    }
                    else
                    {
                        Console.WriteLine("Nombre inválido.");
                    }
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }

        // Búsqueda lineal por ID
        static void BuscarPorId(List<Estudiantes> lista, int id)
        {
            foreach (var est in lista)
            {
                if (est.Id == id)
                {
                    Console.WriteLine($"Encontrado: {est.Id} - {est.Nombre}");
                    return;
                }
            }
            Console.WriteLine("Estudiante no encontrado.");
        }

        // Búsqueda binaria por nombre (lista ya ordenada por Nombre)
        static void BuscarPorNombre(List<Estudiantes> lista, string nombre)
        {
            int inicio = 0;
            int fin = lista.Count - 1;
            string objetivo = nombre.Trim();

            while (inicio <= fin)
            {
                int medio = (inicio + fin) / 2;
                int comparacion = string.Compare(objetivo, lista[medio].Nombre, StringComparison.InvariantCultureIgnoreCase);

                if (comparacion == 0)
                {
                    Console.WriteLine($"Encontrado: {lista[medio].Id} - {lista[medio].Nombre}");
                    return;
                }
                else if (comparacion < 0)
                {
                    fin = medio - 1;
                }
                else
                {
                    inicio = medio + 1;
                }
            }

            Console.WriteLine("Estudiante no encontrado.");
        }
    }
}
