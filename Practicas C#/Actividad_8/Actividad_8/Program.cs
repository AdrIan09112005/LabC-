using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("(11 / 3 * 2.0 / 4) = " + (11 / 3 * 2.0 / 4));
            Console.WriteLine("((5*3+(4+3)) + 6) / 2 + 5 =" + ((5*3 + (4+3)) + 6) / 2 + 5);
            Console.WriteLine("(4 - (5 - 9) + 8 % 6) = " + (4 - (5 - 9) + 8 % 6));
            Console.WriteLine("(32 - 3 * 7 / 5 * 4 = " + (32 - 3 * 7 / 5 * 4));
            Console.WriteLine("(18 / 4 % 2 )-(6 / 4.0 * 3 / 2) = " + ((18 / 4 % 2) - (6 / 4.0 * 3 / 2)));
            Console.WriteLine("1 % 9 * 8 - 5 / 2.0 = " + (1 % 9 * 8 - 5 / 2.0));
            Console.WriteLine("1 + 6 * 2 - 7.0 / 2 = " + (1 + 6 * 2 - 7.0 / 2));
            Console.WriteLine("(8 + 5 * 4) / 7 + (13 % 2) = " + ((8 + 5 * 4) / 7 + (13 % 2)));


            Console.WriteLine("\n");
            //Verdadero o Falso; Verificación

            char a = '5';
            char b = '5';
            char c = '5';
            Console.WriteLine("a == b: " + (a == b));
            Console.WriteLine("a == c: " + (a == c));

            Console.WriteLine("\n");
            int x = 8;
            Console.WriteLine("x!= 9: " + (x!= 9));

            Console.WriteLine("\n");
            char A = '2';
            Console.WriteLine("A!= s: " + (A!= 's'));
            Console.WriteLine("A!= n: " + (A!= 'n'));

            Console.WriteLine("\n");
            int p = 11;
            Console.WriteLine("p == 11: " + (p == 11));


            Console.WriteLine("\n");
            int aux = 5;
            int temp = 8;
            Console.WriteLine("temp: " + (temp));
            Console.WriteLine("!(temp != 8): " + (!(temp !=8)));
            Console.WriteLine("aux == 4 || temp == 8: " + (aux == 4 || temp == 8));
            Console.WriteLine("(aux == 4 && temp == 8) 5: " + ((aux == 4 && temp == 8)));
            Console.WriteLine("(aux > 10) && !(temp == 13 || temp == 16): " + ((aux > 10) && !(temp == 13 || temp == 16)));

        }
    }
}
