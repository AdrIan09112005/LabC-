using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase07_11

{
    internal class Program
    {
        // Ejercicios y explicación visual del uso de Funciones
        static double MasAlta(double[] arr)
        {
            double mayor;
            mayor = arr[0];
            for (int i = 1; i < 5; i++)
            {
                if (arr[i] > mayor)
                {
                    mayor = arr[i];
                }
            }
            return mayor;
        }

        static int Reprobatorias(double[] arr)
        {
            int califs = 0;
            Console.WriteLine("Calificaciones reprobatorias: ");
            for (int i = 0; i < arr.Length; i++) 
            {
                if ( arr[i] < 7.0) 
                {
                    Console.WriteLine(arr[i]);
                    califs++;
                }
            }
            return califs;
        }

        static double Promedio(double[] arr) 
        {
            double sum = 0;
            for (int i = 0; i < 5;i++) 
            {
                sum += arr[i];
            }
            return (sum / 5);
        }

        static void Main()
        {
            double[] califs = new double[] { 9.5, 4.6, 7.2, 10.0, 6.9 };
            Console.WriteLine("La calificación mas alta es: " + MasAlta(califs));
            Console.WriteLine("Hay " + Reprobatorias(califs) + "calificaciones reprobatorias");
            Console.WriteLine("El promedio es: " + Promedio(califs));
        }
    }
}

/*// Primer forma de almacenar datos 
double[] califs = new double[] { 9.5, 4.6, 7.2, 10.0, 8.5 };

Console.WriteLine("Calificación 1: " + califs[0]);
Console.WriteLine("Calificación 2: " + califs[1]);
Console.WriteLine("Calificación 3: " + califs[2]);
Console.WriteLine("Calificación 4: " + califs[3]);
Console.WriteLine("Calificación 5: " + califs[4]);

Console.WriteLine("\n");

// Tercer Forma de almacenar datos
double[] califs2 = new double[] { 9.5, 4.6, 7.2, 10.0, 8.5 };
for (int i = 0; i < 5; i++) 
{
    Console.WriteLine("Calificación " + ": " + califs2[i]);
}*/
