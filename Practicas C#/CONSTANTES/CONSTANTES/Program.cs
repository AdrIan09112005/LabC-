using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CONSTANTES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Nunca podras cambiar el valor que almacena una constante;
            Una Constante sera: Espacio en la memoria donde almacenara un valor que no se podra cambiar durante su ejecución*/

            const int VALOR = 5;

            const int VALOR2 = 7;

            Console.WriteLine("El valor de la constante es: {0}", VALOR);
            Console.WriteLine(" El valor de la constante es: {0}" , VALOR2);

            // Una forma para definir los VALORES de las constantes, dentro del metodo WriteLine como segundo parametro:
            // Console.WriteLine("El valor de la constante es: ", VALOR);

            //Para que en la consola nos refleje el valor, tendremos indicar dentro del (" "), un {0} : (" {0}");


            const double PI = 3.1416;

            Console.WriteLine("Introduce el valor del radio: ");

            double radio = double.Parse(Console.ReadLine());

            //double area = radio * radio * Pi;

            double area = Math.Pow(radio, 2) * PI;

            Console.WriteLine($"El area del circulo es: {area}");
        }
    }
}
