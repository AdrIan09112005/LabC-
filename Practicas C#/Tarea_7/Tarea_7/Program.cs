using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Tarea_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Expresiones aritmetricas

            Console.WriteLine("(10 / 4.0): " + (10 / 4.0));
            Console.WriteLine("(30 + (10 / 4)): " + (30 + (10 / 4)));
            Console.WriteLine("(100.0 / 8): " + (100.0 / 8));
            Console.WriteLine("(34 - 2 * 3.3: " + (34 - 2 * 3.3));
            Console.WriteLine("(40 + 0.5 - 30 * 2): " + (40 + .5 - 30 * 2));
            Console.WriteLine("(75 % 6 * -1): " + (75 % 6 * -1));
            Console.WriteLine("(1 % 5 * 3) / 6): " + (1 % 5 * 3) / 6);

            // Expresiones aritmetricas; expresiones A= 3 y B= 10
            int A = 3;
            int B = 10;

            Console.WriteLine("\n");
            Console.WriteLine("Expresione aritmetricas A= 3, B= 10...");
            Console.WriteLine("(A % (B + 14)): " + (A % (B + 14) / B));
            Console.WriteLine("(1 / (6- (1 + A))): " + (1 / (6 - (1 + A))));
            Console.WriteLine("(8 / 2.5 + 35 / 3): " + (8 / 2.5 + 35 / 3));
            Console.WriteLine("(50 / 2.5 + 13.0 / 8): " + (50 / 2.5 + 13.0 / 8));
            Console.WriteLine("(10.8 + 4) / 4 * 2): " + (10.8 + 4) / 4 * 2);
            Console.WriteLine("(7.5 - 28 % 5 * 2): " + (7.5 - 28 % 5 * 2));
            Console.WriteLine("(20 % 4 + 1.5 * 3 / 5): " + (20 % 4 + 1.5 * 3 / 5));
            Console.WriteLine("(A + (B+ 14.6) / 6): " + (A + (B + 14.6) / B));


            //Expresiones aritmetricas; expresiones A1= 4 y B= 8
            int A1 = 4;
            int B1 = 8;

            Console.WriteLine("\n");
            Console.WriteLine("(A1= ++A1 * 2): " + (A1 = ++A1 * 2));
            Console.WriteLine(++A1);
            Console.WriteLine("(A1 = --A1 * B1++): " + (A1 = --A1 * B1++)); 
            Console.WriteLine(--A1);
            Console.WriteLine(B1++);



            Console.WriteLine("\n");
            Console.WriteLine("1.-int + int: 2 + 3 = " + (2 + 3));
            Console.WriteLine("2.- double + int: 2.5 * 2 =" + (2.5 * 2));
            Console.WriteLine("3.- double + double: 2.5 - 1.0 =" + (2.5 - 1.0));
            Console.WriteLine("4.- double + int: 9.0 / 2 =" + (9.0 / 2));
            Console.WriteLine("5.- int + int: 9 / 2 =" + (9 / 2));


            Console.WriteLine("\n");
            // Variables para almacenar el tipo de dato
            string tipoUno;
            string tipoDos;
            string tipoTres;
            string tipoCuatro;
            string tipoCinco;
            // Variables para reañozar operaciones
            int operacionUno = 2 + 3; // int + int
            double operacionDos = 2.5 * 2; // double + int 
            double operacionTres = 2.5 - 1.0; // double + double
            double operacionCuatro = 9.0 / 2;  // double + int
            int operacionCinco = 9 / 2; // int + int

            tipoUno = " - " + Type.GetTypeCode(operacionUno.GetType());
            tipoDos = " - " + Type.GetTypeCode(operacionDos.GetType());
            tipoTres = " - " + Type.GetTypeCode(operacionTres.GetType());
            tipoCuatro = " - " + Type.GetTypeCode(operacionCuatro.GetType());
            tipoCinco = " - " + Type.GetTypeCode(operacionCinco.GetType());

            Console.WriteLine("1.- int + int: 2 + 3 = " + operacionUno + tipoUno);
            Console.WriteLine("2.- double + int: 2.5 * 2 = " + operacionDos + tipoDos);
            Console.WriteLine("3.- double + double: 2.5 - 1.0 = " + operacionTres + tipoTres);
            Console.WriteLine("4.- double + int: 9.0 / 2 = " + operacionCuatro + tipoCuatro);
            Console.WriteLine("5.- int + int: 9 / 2 = " + operacionCinco + tipoCinco);

            Console.WriteLine("\n");
            double x = 1.5;
            double y = 2.0;
            double z = 3.2;
            double oper1 = (x + y) * z;
            double oper2 = x + (y * z);

            Console.WriteLine("Operación 1: " + oper1 );
            Console.WriteLine("Operación 2: " + oper2);

            Console.WriteLine("\n");
            int i = 3; 
            Console.WriteLine(i);   //output: 3
            Console.WriteLine(i++);  //output: 3
            Console.WriteLine(i);   //output: 4

            Console.WriteLine("\n");
            double a = 1.5;
            Console.WriteLine(a);   //output: 1.5
            Console.WriteLine(++a);   //output: 2.5
            Console.WriteLine(a);   // output: 2.5

            Console.WriteLine("\n");
            int f = 3;
            Console.WriteLine(f);   //output:3
            Console.WriteLine(f--);   //output:3
            Console.WriteLine(f);   //output: 2

            Console.WriteLine("\n");
            double b = 1.5;
            Console.WriteLine(b);   //output: 1.5
            Console.WriteLine(--b);   //output: 0.5
            Console.WriteLine(b);   //output: 0.5
        } 
    }
}
