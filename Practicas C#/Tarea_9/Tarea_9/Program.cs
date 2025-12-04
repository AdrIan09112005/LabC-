using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double R1 = 0;
            double R2 = 0;
            double R3 = 0;
            double R4 = 0;
            double R5 = 0;
            double R6 = 0;

            Console.WriteLine("Bienvenido a la Tarea 9\nLa finalidad de nuestro programa es hacer uso del comando Math, con operaciones matematicas: ");
            Console.WriteLine("\n");

            R1 = Math.Abs(-123);
            Console.WriteLine("El valor absoluto de -123 es: " + R1);

            R2 = Math.Ceiling(3.4);
            Console.WriteLine("Si redondeamos hacia arriba 3.4, nos da: " + R2);

            R3 = Math.Pow(10 + 2.0, 4);
            Console.WriteLine("La potencia de 12 es: " + R3);

            R4 = Math.Sqrt((4.0 * 4) + (5 * 5));
            Console.WriteLine("El resultado de Sqrt ((4.0 * 4) + (5 * 5) es: " + R4);

            R5 = Math.Floor(3.4);
            Console.WriteLine("Si redondeamos 3.4 hacia abajo, nos da: " + R5);

            R6 = Math.Sqrt(Math.Pow(5.0, 4));
            Console.WriteLine("El resultado de Sqrt (5^4) es: " + R6);
        }
    }
}
