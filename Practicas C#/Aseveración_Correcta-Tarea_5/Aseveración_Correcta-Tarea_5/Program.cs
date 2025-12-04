using System;

namespace Aseveración_Correcta_Tarea_5
{
    class Program
    {
        static void Main(string[] args)
        {
            int edad = 10, Edad = 9;
            Console.WriteLine("La variable edad es diferente a la variable Edad");
            Console.WriteLine("de lo contrario, el compilador de c# habría reescritol");
            Console.WriteLine(" el valor de 10 por un 8, y habría, marcado un error ya que");
            Console.WriteLine("edad se estaria declarando nuevamente como variable de tipo entero");
            Console.WriteLine(" mira sus valores");
            Console.WriteLine("edad =" + edad);
            Console.WriteLine("Edad =" + Edad);
            Console.WriteLine("Ahora remplazamos valores");
            edad = 8;
            Edad = 9;
            Console.WriteLine("Mira sus valores");
            Console.WriteLine("edad =" + edad);
            Console.WriteLine("Edad =" + Edad);


            int iF= 10, If = 9; 
            Console.WriteLine("La variable de edad es diferente a la variable Edad");
            Console.WriteLine(" De lo contrario, el compilador de c# habria reescrito");
            Console.WriteLine("El valor de 10 por un 9, y habría marcado un error ya que");
            Console.WriteLine("if =" + iF);
            Console.WriteLine("If=" + If);
            Console.WriteLine("Ahora remplazamos valores");
            If = 8;
            If = 7;
            Console.WriteLine("Mira sus valores");
            Console.WriteLine("if =" + iF);
            Console.WriteLine("If =" + If);
        }
    }
}
