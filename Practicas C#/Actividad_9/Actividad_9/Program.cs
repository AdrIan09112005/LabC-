using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*// Problema 1 - Actividad 9 
            int tiempoh = 0;
            int tiempom = 0;
            int tarifh = 60;
            int tarifm = 2;
            int cf = 0;
            int cm = 0; 
            int ch = 0;
            Console.WriteLine("Bienvenido al pago del parking");
            Console.WriteLine("Ingresa las horas: ");
            tiempoh = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa los minutos: ");
            tiempom = Int32.Parse(Console.ReadLine());

            ch = tiempoh * tarifh;

            if (tiempom < 15)
            {
                cm = tarifm;
            }
            if (tarifm > 15 & tiempom < 30)
            {
                cm = tarifm * 2;
            }
            if (tiempom > 30 & tiempom < 60)
            {
                cm = tarifm * 3;
            }
            cf = cm + ch;
            Console.WriteLine("Su total a pagar es: " + cf);




            Console.WriteLine("\n");
            // Problema 2 - Actividad 9
            int mesNum = '0';
            string mes;

            Console.WriteLine("Bienvenido al Calendario Electronico\nIngresa el mes del 1 al 12");
            mesNum = Int32.Parse(Console.ReadLine());

            if (mesNum == 1) 
            {
                mes = "Enero";
            }
            else
            {
                if (mesNum == 2) 
                {
                    mes = "Febrero";
                }
                else 
                {
                    if (mesNum == 3) 
                    {
                        mes = "Marzo";
                    }
                    else 
                    {
                        if (mesNum == 4)
                        {
                            mes = "Abril";
                        }
                        else 
                        {
                            if (mesNum == 5) 
                            {
                                mes = "Mayo";
                            }
                            else 
                            {
                                if (mesNum == 6) 
                                {
                                    mes = "Junio";
                                }
                                else 
                                {
                                    if (mesNum == 7) 
                                    {
                                        mes = "Julio";
                                    }
                                    else 
                                    {
                                        if (mesNum == 8) 
                                        {
                                            mes = "Agosto";
                                        }
                                        else 
                                        {
                                            if (mesNum == 9) 
                                            {
                                                mes = "Septiembre";
                                            }
                                            else 
                                            {
                                                if (mesNum == 10) 
                                                {
                                                    mes = "Octubre";
                                                }
                                                else 
                                                {
                                                    if (mesNum == 11)
                                                    {
                                                        mes = "Noviembre";
                                                    }
                                                    else
                                                    {
                                                        if (mesNum == 12)
                                                        {
                                                            mes = "Diciembre";
                                                        }
                                                        else 
                                                        {
                                                            mes = "No es valido";
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        } 
                    }
                }
            }

            Console.WriteLine("El mes Ingresado es: " + mes);*/



            /*Console.WriteLine("\n");
            // Problema 3 - Actividad 9
            char letra = '0';
            string VC = "0";

            Console.WriteLine("Ingresa la letra a evaluar: ");
            letra = char.Parse(Console.ReadLine());

            switch (letra) 
            {
                case 'a':
                    VC = "Es Vocal";
                    break;
                case 'e':
                    VC = "Es Vocal";
                    break;
                case 'i':
                    VC = "Es Vocal";
                    break;
                case 'o':
                    VC = "Es Vocal";
                    break;
                case 'u':
                    VC = "Es Vocal";
                    break;
                case 'A':
                    VC = "Es Vocal";
                    break;
                case 'E':
                    VC = "Es Vocal";
                    break;
                case 'I':
                    VC = "Es Vocal";
                    break;
                case 'O':
                    VC = "Es Vcoal";
                    break;
                case 'U':
                    VC = "Es Vocal";
                    break;
                default:
                    VC = "Es Consonante";
                    break;
            }

            Console.WriteLine("La letra Ingresada es: " + VC);*/




           Console.WriteLine("\n");
           // Problema 4 - Actividad 9
           double sueldo = 0.0;
           char cat = '0';
           char con = '0';
           double pagoBon = 0.0;
           double pagototal = 0.0;
           double descE = 0.06;
           double descNE = 0.04;
           double bon = 0;
           double desc = 0;

           Console.WriteLine("Buen día\n Bienvenidos al cálculo del pago de la nómina");
           Console.WriteLine("Ingresa el Sueldo que precibe el trabajador");
           sueldo = Int32.Parse(Console.ReadLine());

           Console.WriteLine("Ingresa la cateogoría de la nómina (A/B/C/D o a/b/c/d");
           cat = char.Parse(Console.ReadLine());

           Console.WriteLine("Ingresa la condición del Trabajador (E/N o e/n");
           con = char.Parse(Console.ReadLine());

           switch (cat)
           {
               case 'a':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.2;
                   }
                   else
                   {
                       bon = 1.17;
                   }
                   break;

               case 'A':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.2;
                   }
                   else
                   {
                       bon = 1.17;
                   }
                   break;

               case 'b':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.18;
                   }
                   else
                   {
                       bon = 1.15;
                   }
                   break;

               case 'B':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.18;
                   }
                   else
                   {
                       bon = 1.15;
                   }
                   break;

               case 'c':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.15;
                   }
                   else
                   {
                       bon = 1.14;
                   }
                   break;

               case 'C':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.15;
                   }
                   else
                   {
                       bon = 1.14;
                   }
                   break;

               case 'd':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.12;
                   }
                   else
                   {
                       bon = 1.1;
                   }
                   break;

               case 'D':

                   if (con == 'E' | con == 'e')
                   {
                       bon = 1.12;
                   }
                   else
                   {
                       bon = 1.1;
                   }
                   break;
           }

           pagoBon = sueldo * bon;

           if (con == 'E' | con == 'e')
           {
               desc = pagoBon * descE;
               pagototal = pagoBon - desc;
           }
           else
           {
               desc = pagoBon * descNE;
               pagototal = pagoBon - desc;
           }

           Console.WriteLine("El pago con bonificación es de: " + pagoBon);
           Console.WriteLine("El pago final es de: " + pagototal);
        }
    }
}
