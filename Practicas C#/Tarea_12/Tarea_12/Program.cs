using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*****CUADRO MAGICO*****");

            Console.WriteLine("Ingrese el orden del cuadrado mágico: ");
            int n = int.Parse(Console.ReadLine());


            int[,] cuadradoMagico = new int[n, n];

            Console.WriteLine("Ingrese los valores de cada celda separados por espacio: ");

            // Leer los valores de cada celda
            for (int i = 0; i < n; i++)
            {
                string[] valores = Console.ReadLine().Split(' ');
                for (int j = 0; j < n; j++)
                {
                    cuadradoMagico[i, j] = int.Parse(valores[j]);
                }
            }

            // Verificar si el cuadrado mágico es correcto
            bool esCuadradoMagico = VerificarCuadradoMagico(cuadradoMagico, n);

            if (esCuadradoMagico)
            {
                Console.WriteLine("El cuadrado mágico es correcto.");
            }
            else
            {
                Console.WriteLine("El cuadrado mágico no es correcto.");
            }
        }
        static bool VerificarCuadradoMagico(int[,] cuadradoMagico, int n)
        {
            int constanteMagica = CalcularConstanteMagica(cuadradoMagico, n);

            // Verificar la suma de las filas
            for (int i = 0; i < n; i++)
            {
                int sumaFila = 0;
                for (int j = 0; j < n; j++)
                {
                    sumaFila += cuadradoMagico[i, j];
                }

                if (sumaFila != constanteMagica)
                {
                    return false;
                }
            }

            // Verificar la suma de las columnas
            for (int j = 0; j < n; j++)
            {
                int sumaColumna = 0;
                for (int i = 0; i < n; i++)
                {
                    sumaColumna += cuadradoMagico[i, j];
                }

                if (sumaColumna != constanteMagica)
                {
                    return false;
                }
            }

            // Verificar la suma de la diagonal principal
            int DiagonalPrincipal = 0;
            for (int i = 0; i < n; i++)
            {
                DiagonalPrincipal += cuadradoMagico[i, i];
            }

            if (DiagonalPrincipal != constanteMagica)
            {
                return false;
            }

            // Verificar la suma de la diagonal secundaria
            int DiagonalSecundaria = 0;
            for (int i = 0; i < n; i++)
            {
                DiagonalSecundaria += cuadradoMagico[i, n - i - 1];
            }

            if (DiagonalSecundaria != constanteMagica)
            {
                return false;
            }

            return true;
        }

        static int CalcularConstanteMagica(int[,] cuadradoMagico, int n)
        {
            // Calcular la suma de la primera fila
            int sumaFila = 0;
            for (int j = 0; j < n; j++)
            {
                sumaFila += cuadradoMagico[0, j];
            }

            return sumaFila;
        }


        /*int[,] arr = new int[3, 4] { {  1, 2, 7, 0 }, 
                                     { 3, 4, 8, 10 },
                                     { 5, 6, 9, 11 } };

        for (int i = 0; i < 3; i++) 
        {
            Console.WriteLine("Arreglo" + ( i + 1) + ": ");
            for (int j = 0; j < 4; j++) 
            {
                Console.WriteLine(arr[i, j] + " ");
            }
            Console.WriteLine();
        }*/
    }
}
