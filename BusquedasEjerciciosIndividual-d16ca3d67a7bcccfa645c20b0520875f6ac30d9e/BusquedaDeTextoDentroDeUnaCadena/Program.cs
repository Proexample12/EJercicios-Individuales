using System;

namespace BusquedaDeTextoDentroDeUnaCadena
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Búsqueda de texto dentro de una cadena (conteo de palabras)");

            Console.WriteLine("Ingrese un párrafo (pulse Enter). Deje vacío para usar un ejemplo:");
            string parrafo = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(parrafo))
            {
                parrafo = "La búsqueda de palabras es útil. La palabra 'la' aparece varias veces: la, La, LA. "
                        + "También aparece dentro de otras palabras, por ejemplo 'tabla', que no debe contarse.";
                Console.WriteLine();
                Console.WriteLine("Usando párrafo de ejemplo:");
                Console.WriteLine(parrafo);
            }

            Console.WriteLine();
            Console.Write("Ingrese la palabra a buscar: ");
            string palabra = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(palabra))
            {
                Console.Write("Entrada inválida. Ingrese una palabra no vacía: ");
                palabra = Console.ReadLine();
            }

            int apariciones = ContarAparicionesPalabra(parrafo, palabra);
            Console.WriteLine();
            Console.WriteLine($"La palabra \"{palabra}\" aparece {apariciones} vez/veces .");

            Console.WriteLine();
            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }

        // Cuenta cuántas veces aparece 'palabra' como palabra completa en 'parrafo'
        // Búsqueda manual carácter por carácter, sin usar Contains ni IndexOf
        static int ContarAparicionesPalabra(string parrafo, string palabra)
        {
            if (string.IsNullOrEmpty(parrafo) || string.IsNullOrEmpty(palabra))
                return 0;

            string p = parrafo.ToLowerInvariant();
            string w = palabra.ToLowerInvariant();

            int n = p.Length;
            int m = w.Length;
            if (m > n) return 0;

            int contador = 0;

            for (int i = 0; i <= n - m; i++)
            {
                // Comparación carácter por carácter
                bool coincide = true;
                for (int j = 0; j < m; j++)
                {
                    if (p[i + j] != w[j])
                    {
                        coincide = false;
                        break;
                    }
                }

                if (!coincide)
                    continue;

                // Verificar límites de palabra: carácter anterior y posterior no deben ser letra/dígito
                bool limiteIzq = (i == 0) || !char.IsLetterOrDigit(p[i - 1]);
                bool limiteDer = (i + m == n) || !char.IsLetterOrDigit(p[i + m]);

                if (limiteIzq && limiteDer)
                    contador++;
            }

            return contador;
        }
    }
}
