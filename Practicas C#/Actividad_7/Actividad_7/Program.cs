using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2, num3;
            char a, b, c;

            //instrucción de lectura
            //instrucción para desplegar el valor asignado de las variables
            num1 = Int32.Parse(Console.ReadLine());

            /* El valor asignado de las variables no sale por un error al introducir ABCD
            a = char.Parse(Console.ReadLine());*/

            /* El valor asignado de las variables no sale por un error: 
            num1 = Int32.Parse(Console.ReadLine());
            a = char.Parse(Console.ReadLine());
            num2 = Int32.Parse(Console.ReadLine());*/

            num1 = Int32.Parse(Console.ReadLine());
            a = char.Parse(Console.ReadLine()); 
            num2 = Int32.Parse(Console.ReadLine());

            /* El valor asignado de las variables no sale por un error al introducir ABC
            a = char.Parse(Console.ReadLine());
            b = char.Parse(Console.ReadLine());
            c= char.Parse(Console.ReadLine());*/

            a = char.Parse(Console.ReadLine());
            b = char.Parse(Console.ReadLine());
            c = char.Parse(Console.ReadLine());

            /* El valor asignado de las variables no sale por un eror al introducir 10 20 30
            num1 = Int32.Parse(Console.ReadLine());
            num2 = Int32.Parse(Console.ReadLine());
            num3 = Int32.Parse(Console.ReadLine());*/

            num1 = Int32.Parse(Console.ReadLine());
            num2 = Int32.Parse(Console.ReadLine());
            num3 = Int32.Parse(Console.ReadLine()); 
        }
    }
}
