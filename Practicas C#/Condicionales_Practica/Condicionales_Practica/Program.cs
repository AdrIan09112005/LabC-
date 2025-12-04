using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Condicionales_Practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char clasificación;
            int edad;

            Console.WriteLine("Escribe la clasificación de la pelicula (a, b, c): ");
            clasificación = char.Parse(Console.ReadLine());

            Console.WriteLine("Escribe tu edad: ");
            edad = Int32.Parse(Console.ReadLine());

            if (clasificación == 'c')
            {
                if (edad >= 18)
                {
                    Console.WriteLine("Puedes entrar a la pelicula, bienvenido");
                } 
                else
                {
                    Console.WriteLine("No eres apto para ver la pelicula");
                }
            }

            Console.WriteLine("\n");
            //Caso con comando Switch
            char mes;
            Console.WriteLine("Escribe la inicial del mes (E|F|M|A): ");
            mes = char.Parse(Console.ReadLine());

            switch (mes) 
            {
                case 'E':
                    Console.WriteLine("Enero");
                    break;
                case 'F':
                    Console.WriteLine("Febrero");
                    break;
                case 'M':
                    Console.WriteLine("Marzo");
                    break;
                case 'A':
                    Console.WriteLine("Abril");
                    break;
                default:
                    Console.WriteLine("Otro");
                    break;
            }

            Console.WriteLine("\n");
            //Caso con comando While
            int n = 0;
            while (n < 5)
            {
                Console.WriteLine(n);
                n++;
            }
            //Output:
            //01234

            Console.WriteLine("\n");
            int number;
            int contador = 1;
            Console.WriteLine("Ingresa el Número Final");
            number = Int32.Parse(Console.ReadLine());
            while (contador <= number)
            {
                Console.WriteLine("Contador: " + contador);
                contador++;
            }

            /*Explicación
            while (contador <= number) // <= Estatuto condicional
            { // Inicio del cuerpo del ciclo while
                Console.WriteLine("Contador: " + contador);
                contador++;  //Instrucción de interacción
            } // Fin del ciclo while */

            //While - Has mientra: se cumpla condicional (Verdadero)
        }
    }
}
