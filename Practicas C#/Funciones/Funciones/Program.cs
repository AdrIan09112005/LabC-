using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Funciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double number;
            Console.WriteLine("Introduce un número para calcular su raiz: ");
            number = double.Parse(Console.ReadLine());

            Console.WriteLine("La raiz cuadrada de " + number + " es: " + Math.Sqrt(number));
            

            Console.WriteLine("Redondeo hacia arriba: " + Math.Ceiling(18.432));
            Console.WriteLine("Redondeo hacia abajo: " + Math.Floor(51.70));
            Console.WriteLine("Valor mas bajo entre {0} y {1} es: {2}", 10, 6, Math.Min(10, 6));
            Console.WriteLine("Valor mas alto entre {0} y {1} es: {2}", 10, 6, Math.Max(10, 6));
            Console.WriteLine("2 elevado a 3 es: " + Math.Pow(2,3));
            Console.WriteLine("El valor de PI es: " + Math.PI);
            Console.WriteLine("La raiz cuadrada de 12 es: " + Math.Sqrt(12));
            Console.WriteLine("El abosoluto de -10 es: " + Math.Abs(10));
            Console.WriteLine("El coseno de 5 es: " + Math.Cos(5));
        }
    }
}
