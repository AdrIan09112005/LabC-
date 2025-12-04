using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Acrtividad_12
{
    internal class Program
    {
        /*static void Main() 
        {
            int lonArr1;
            int lonArr2;

            // Inicio del Programa

            // Primer Arreglo (Programa)
            Console.WriteLine("Ingresa la longitud del Arreglo 1: ");
            lonArr1 = Int32.Parse(Console.ReadLine()); 
            int[] arr1 = new int[lonArr1];
            for (int i = 0; i < lonArr1; i++) 
            {
                Console.WriteLine("Ingresa el valor # " + (i+1));
                arr1[i] = Int32.Parse(Console.ReadLine());
            }

            // Segundo Arreglo (Programa)
            Console.WriteLine("Ingresa la Longitud del Arreglo 2: ");
            lonArr2 = Int32.Parse(Console.ReadLine());
            int[] arr2 = new int[lonArr2];
            for (int i = 0;i < lonArr2; i++) 
            {
                Console.WriteLine("Ingresa el valor # " + (i+1));
                arr2[i] = Int32.Parse(Console.ReadLine());  
            }

            // Unión de Arreglos 
            int lonTotal;
            lonTotal =lonArr1 + lonArr2;
            int[] arrTotal = new int[lonTotal];
            for (int i = 0; i < lonArr1; i++) 
            {
                arrTotal[i] = arr1[i];  
            }
            int j = 0;
            for (int i = lonArr1; i < lonTotal; i++) 
            {
                arrTotal[i] = arr2[j];
                j++;
            }

            // Desplegar Info
            Console.WriteLine("Array 1: ");
            for (int i = 0; i < lonArr1; i++) 
            {
                Console.WriteLine(arr1[i] + " ");
            }
            Console.WriteLine("\nArray 2: ");
            for (int i = 0; i < lonArr2; i++) 
            {
                Console.WriteLine(arr2[i] + " ");
            }
            Console.WriteLine("\nArray Final: ");
            for (int i = 0; i < lonTotal; i++) 
            {
                Console.WriteLine(arrTotal[i] + " ");
            }
            Console.WriteLine("\n");
        }

        // ***** EJERCECIO 2 - Programa para la impresión de asteriscos *****


        // Función para leer 10 datos en un arreglo
        static int[] lecturaDatos()
        {
            int[] entradas = new int[10];
            int dato = 0;

            for (int i = 0; i < entradas.Length; i++)
            {
                Console.WriteLine("Ingresa el dato #" + (i + 1));
                dato = Int32.Parse(Console.ReadLine());
                if (dato >= -10 && dato <= 10)
                {
                    entradas[i] = dato;
                }
                else
                {
                    Console.WriteLine("Entrada No Válida");
                    i--;
                }
            }
            return entradas;
        }
        // Función para la Impresión de Asteriscos
        static string impresionAsterix(int datos) 
        {
            switch (datos) 
            {
                case -10:
                    return "**********|";
                case -9:
                    return " *********|";
                case -8:
                    return "  ********|";
                case -7:
                    return "   *******|";
                case -6:
                    return "    ******|";
                case -5:
                    return "     *****|";
                case -4:
                    return "      ****|";
                case -3:
                    return "       ***|";
                case -2:
                    return "        **|";
                case -1:
                    return "         *|";
                case 1:
                    return "          |*";
                case 2:
                    return "          |**";
                case 3:
                    return "          |***";
                case 4:
                    return "          |****";
                case 5:
                    return "          |*****";
                case 6:
                    return "          |******";
                case 7:
                    return "          |*******";
                case 8:
                    return "          |********";
                case 9:
                    return "          |*********";
                case 10:
                    return "          |**********";

                default: return "ERROR";
            }
        }

        //Función principal del Programa
        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido al programa \n Ingresa 10 números enteros positivos o negativos");
            int[] datos = lecturaDatos();
            for (int i = 0; i < datos.Length; i++) 
            {
                Console.WriteLine(impresionAsterix(datos[i]));
            }
        }*/


        // ***** EJERCICIO 3 - ACTIVIDAD 12 ******
        static void Main() 
        {
            // Declaración de variables
            int lon;
            int valorMin = 10000;
            int posicion = 10000;

            // Inicio del Programa
            Console.WriteLine("Ingresa la longitud del array: (MIN 6)");
            lon = Int32.Parse(Console.ReadLine());
            int[] arr = new int[lon];
            if (lon >= 6) 
            {
                // Lectura de Datos 
                for (int i = 0; i < lon; i++) 
                {
                    Console.WriteLine("Ingresa el dato # " + (i + 1));
                    arr[i] = Int32.Parse(Console.ReadLine());
                }

                // Comparación de números 
                for (int i = 0; i < lon; i++) 
                {
                    if (arr[i] < valorMin) 
                    {
                        posicion = i;
                        valorMin = arr[i];
                    }
                }

                // Desplegar Información
                Console.WriteLine("Array Ingresados: ");
                for (int i = 0; i < lon; i++) 
                {
                    Console.WriteLine(arr[i] + " ");
                }
                Console.WriteLine("\n Valor Min: " + valorMin);
                Console.WriteLine("\n Posición: " + posicion);
                Console.WriteLine("\n");
            }

            else 
            {
                Console.WriteLine("Fin del Programa");
            }
        }
    }
}
