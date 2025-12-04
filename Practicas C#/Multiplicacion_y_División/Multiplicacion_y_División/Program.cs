using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiplicacion_y_División
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int resultado = 0;
            int cociente = 0;

            //Multiplicación de números

            Console.WriteLine("Multiplicación de dos numeros\nIngrese el primer valor:");
            int valor1 = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo valor: ");
            int valor2 = Int32.Parse(Console.ReadLine());

            for (int i = 0; i < valor2; i++)
            {
                resultado += valor1;
            }

            Console.WriteLine("El resultado de su multiplicación es: " + resultado);


            Console.WriteLine("\n");
            Console.WriteLine("División de dos numeros\nIngrese el primer número:");
            int num1 = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo número:");
            int num2 = Int32.Parse(Console.ReadLine());

            if (num1 < num2)
            {
                Console.WriteLine("El primer número debera ser mayor que el segundo número para realizar la división.");
            }
            else
            {

                while (num1 >= num2)
                {
                    num1 -= num2;
                    cociente++;
                }

                Console.WriteLine($"El resultado de su división es:{cociente}");

            }
        }
    }
}
