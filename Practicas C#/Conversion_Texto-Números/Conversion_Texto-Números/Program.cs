using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversion_Texto_Números
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Objetivo: Una conversión de tipo no compatibles, ya que...
            Objeto (Textos) --) int / double = Valor númerico.

            Valores de texto a Valores de Texto numericos ocupas= int.Parse();
            Valores de texto a Valores Decimales ocupas = double.Parse();
            
            Console.ReadLine : comando o variable donde la computadora espera a que el usuario introduzca un valor numerico*/

            Console.WriteLine("Introduce el primer número: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine(" Introduce el segundo número: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine(" El resultado es: " + (num1 + num2));
        }
    }
}
