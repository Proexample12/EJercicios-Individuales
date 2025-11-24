using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Busqueda_de_Maximo_y_minimo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rnd = new Random();
            var lista = new List<int>();
            for (int i = 0; i < 15; i++)
            {
                lista.Add(rnd.Next(-50, 101)); // rango -50..100
            }

            Console.WriteLine("Lista:");
            Console.WriteLine(string.Join(", ", lista));
            Console.WriteLine();

            try
            {
                var resultado = EncontrarMaxMin(lista);
                Console.WriteLine($"Valor máximo: {resultado.max}");
                Console.WriteLine($"Valor mínimo: {resultado.min}");
                Console.WriteLine($"Iteraciones realizadas: {resultado.iteraciones}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }
        static (int max, int min, int iteraciones) EncontrarMaxMin(IList<int> lista)
        {
            if (lista == null || lista.Count == 0)
                throw new ArgumentException("La lista no puede ser nula ni vacía.");

            int max = lista[0];
            int min = lista[0];
            int iteraciones = 0;

            for (int i = 0; i < lista.Count; i++)
            {
                iteraciones++;
                int valor = lista[i];

                if (valor > max)
                    max = valor;

                if (valor < min)
                    min = valor;
            }

            return (max, min, iteraciones);

        }
    }
}
