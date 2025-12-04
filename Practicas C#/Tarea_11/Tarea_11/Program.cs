using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_11
{
    internal class Program
    {
        static bool Vocal(char letra)
        {
            string vocales = "aeiouAEIOU";
            return vocales.Contains(letra);
        }
        static void Main()
        {
            Console.WriteLine("************");
            Console.WriteLine("¡Bienvenido!");
            Console.WriteLine("************");
            Console.WriteLine("La lección del día es ingresar una letra, si es vocal o no");
            while (true)
            {
                Console.Write("Ingresa una letra del abecedario: ");
                char letra = char.Parse(Console.ReadLine());

                if (Char.IsLetter(letra))
                {
                    if (Vocal(letra))
                    {
                        Console.WriteLine($"\n¡{letra} Es una vocal!\n¡Se concluye el programa!");
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"\n{letra} No es una vocal. Intenta nuevamente.");
                    }
                }
                else
                {
                    Console.WriteLine("\nPor favor, ingresa una única letra.");
                }
            }
        }
    }
}
