using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Tarea_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero = 0;
            Console.WriteLine("Ingrese un número entero del 1 al 10: ");
            numero = char.Parse(Console.ReadLine());

            switch (numero) 
            {
                case '1':
                    Console.WriteLine("Número 1 igual a: I");
                    break;

                case '2':
                    Console.WriteLine("Número 2 igual a: II");
                    break;

                case '3':
                    Console.WriteLine("Número 3 igual a: III");
                    break;

                case '4':
                    Console.WriteLine("Número 4 igual a: IV");
                    break;

                case '5':
                    Console.WriteLine("Número 5 igual a: V");
                    break;

                case '6':
                    Console.WriteLine("Número 6 igual a: VI");
                    break;

                case '7':
                    Console.WriteLine("Número 7 igual a: VII");
                    break;

                case '8':
                    Console.WriteLine("Número 8 igual a: VIII");
                    break;

                case '9':
                    Console.WriteLine("Número 9 igual a: IX");
                    break;

                case 'X':
                    Console.WriteLine("Número X igual a: 10");
                    break;
            }


            Console.WriteLine("\n");
            int angulo = 0;
            Console.WriteLine("Ingresa angulo para deterinar su cuadrante: ");
            angulo = Int32.Parse(Console.ReadLine());

            if (angulo > 0 && angulo < 90) 
            {
                Console.WriteLine("CUADRANTE I");
            }
            else 
            {
                if (angulo > 90 && angulo < 180)
                {
                    Console.WriteLine("CUADRANTE II");
                }
                else 
                {
                    if (angulo > 180 && angulo < 270) 
                    {
                        Console.WriteLine("CUADRANTE III");
                    }
                    else 
                    {
                        if (angulo > 270 && angulo < 360) 
                        {
                            Console.WriteLine("CUADRANTE IV");
                        }
                        else 
                        {
                            if (angulo == 0) 
                            {
                                Console.WriteLine("NO RESIDE EN NINGUN CUADRANTE, CAE EN EJE");
                            }
                            else 
                            {
                                if (angulo == 90) 
                                {
                                    Console.WriteLine("NO RESIDE EN NINGUN CUADRANTE, CAE EN EJE");
                                }
                                else 
                                {
                                    if (angulo == 270) 
                                    {
                                        Console.WriteLine("NO RESIDE EN NINGUN CUADRANTE, CAE EN EJE");
                                    }
                                    else 
                                    {
                                        if (angulo == 360) 
                                        {
                                            Console.WriteLine("NO RESIDE EN NINGUN CUADRANTE, CAE EN EJE");
                                        }
                                        else 
                                        { 
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine("\n");
            Console.WriteLine("Ingresa el primer número: ");
            double numero1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa el segundo número: ");
            double numero2 = double.Parse(Console.ReadLine());

            if (numero1 < 0) 
            {
                numero1 = numero2;
            }

            if (numero2 < 0) 
            {
                numero2 = numero1;
            }

            double suma = numero1 + numero2;

            Console.WriteLine("La suma de los números positivos es: " + suma);
        }
    }
}
