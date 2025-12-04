using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_11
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
            double t = 3.1;
            double r = 4.2;
            double a = 5.4;
            double b = 6.2;
            double c = 3.11;
            int x = 90;
            double s = 8.2;

            Console.WriteLine("El valor de a = " + a);
            Console.WriteLine("El valor de b = " + b);
            Console.WriteLine("El valor de c = " + c);
            Console.WriteLine("El valor de r = " + r);
            Console.WriteLine("El valor de s = " + s);
            Console.WriteLine("El valor de x = " + x);
            Console.WriteLine("El valor de t = " + t);

            R1 = Math.PI * Math.Pow(r, 2);
            Console.WriteLine("El resultado de PI * R^2 es: " + R1);

            R2 = (Math.PI * Math.Pow(r, 2) * a) / 2;
            Console.WriteLine("El resultado de (PI * R^2 * a) / 2: " + R2);

            R3 = Math.Exp(-t);
            Console.WriteLine("El resultado de e^-t: " + R3);

            R4 = (Math.Pow(a, 2) - Math.Pow(c, 2) - Math.Pow(b, 2)) / (-2 * a * b);
            Console.WriteLine("El resultado de (a^2 - c^2 - b^2) / (-2ab) es: " + R4);
          
            R5 = Math.Sqrt((1 + Math.Cos(x)) / 2);
            Console.WriteLine("El resultado de Sqrt ((1+Cos(x)) / 2) es: " + R5);

            R6 = Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            Console.WriteLine("El resultado de Sqrt (s * (s - a) * (s - b) * (s - c) es: " + R6);


            Console.WriteLine("\n");
            double x1, x2, y1, y2, d;

            Console.WriteLine("Bienvenido a la Calculadora de Distancia");
            Console.WriteLine("Ingresa el valor de X1: ");
            x1 = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa el valor Y1: ");
            y1 = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa el valor X2: ");
            x2 = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa el valor Y2: ");
            y2 = Int32.Parse(Console.ReadLine());

            d = Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));

            Console.WriteLine("La distancia calculada es: " + d);
        }
    }
}
