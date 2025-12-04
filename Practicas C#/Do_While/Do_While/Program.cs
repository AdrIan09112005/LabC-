using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Do_While
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char res;

            do
            {
                Console.WriteLine("Hola, \n ¿Quiéres otro saludo? \n Presiona s para si, n para no: ");

                res = char.Parse(Console.ReadLine());
            } while (res == 's' || res == 'S');
            Console.WriteLine("Bye bye!");

            Console.WriteLine("\n");
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine("Número: " + i);
            }
        }
    }
}
