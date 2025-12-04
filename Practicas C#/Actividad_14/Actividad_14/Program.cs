using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_14
{
    internal class Program
    {
        static void Main() 
        {
            Console.WriteLine("Por favor, ingrese el tamaño de las matrices:");
            int n = int.Parse(Console.ReadLine());

            int[,] matriz1 = new int[n, n];
            int[,] matriz2 = new int[n, n];
            int[,] producto = new int[n, n];

            Console.WriteLine("Ahora, ingrese los elementos de la primera matriz:");
            LeectMatriz(matriz1);

            Console.WriteLine("Ahora, ingrese los elementos de la segunda matriz:");
            LeectMatriz(matriz2);

            CalculoProdc(matriz1, matriz2, producto);

            Console.WriteLine("El producto de las matrices es:");
            MostrarMatriz(producto);
        }

        static void LeectMatriz(int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.WriteLine($"Ingrese el elemento [{i}, {j}]:");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        static void CalculoProdc(int[,] matriz1, int[,] matriz2, int[,] producto)
        {
            int filas = matriz1.GetLength(0);
            int columnas = matriz2.GetLength(1);
            int dimension = matriz1.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    producto[i, j] = 0;
                    for (int k = 0; k < dimension; k++)
                    {
                        producto[i, j] += matriz1[i, k] * matriz2[k, j];
                    }
                }
            }
        }

        static void MostrarMatriz(int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
     

        /*static void Main(string[] args)
        {
            Console.WriteLine("****¡Bienvenido!****\nPor favor, Ingrese el tamaño de las matrices: ");
            int n = int.Parse(Console.ReadLine());

            // Generador de matrices
            int[,] matriz1 = new int[n, n];
            int[,] matriz2 = new int[n, n];

            // Solicitud de elemetos de la primera matriz al usuario
            Console.WriteLine("Ahora ingrese los elemetos de su primera matriz: ");
            for (int i = 0; i < n; i++) 
            {
                for (int j = 0; j < n; j++) 
                {
                    Console.WriteLine($"Elemento [{i}, {j}]: ");
                    matriz1[i, j] = int.Parse(Console.ReadLine());
                }
            }

            // Solicitud de elemetos de la segunda matriz al usuario
            Console.WriteLine("A continuación ingrese los elementos de su segunda matriz: ");
            for ( int i = 0; i < n; i++) 
            {
                for ( int j = 0; j < n; j++) 
                {
                    Console.WriteLine($"Elemto[{i}, {j}]");
                    matriz2[i, j] = int.Parse(Console.ReadLine());
                }
            }

            // Calculo de Suma de las Matrices
            int[,] suma = new int[n, n];
            for (int i = 0; i < n; i++) 
            {
                for (int j = 0; j < n; j++) 
                {
                    suma[i, j] = matriz1[i, j] + matriz2[i, j];
                }
            }

            // Se muestra el resulatado de la suma de las matrices
            Console.WriteLine("La suma de las matrices es: ");
            for ( int i = 0;i < n; i++) 
            {
                for (int j= 0; j < n; j++) 
                {
                    Console.WriteLine($"{suma[i, j]} ");         
                }
                Console.WriteLine();
            } 
        }*/
    }
}
