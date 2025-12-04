using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Evidencia_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido");
            Console.WriteLine("Cajero Automatico");
            Console.WriteLine("Deseas continuar \n 1. Si \n 2. No");
            int opt = int.Parse(Console.ReadLine());
            int cv1 = 123, cv2 = 234, cv3 = 345, cv4 = 456; // Declaración de variables para usas los Cv
            long tar1 = 4242424242424242, tar2 = 4000056655665550, tar3 = 555555555555440, tar4 = 2223003122003220; // Declaración variables tarjetas
            int fondos1 = 1000000, fondos2 = 500000, fondos3 = 300000, fondos4 = 400000; //Determinación de Fondos
            int opte;
            string time;
            if (opt == 1) 
            {
                Console.WriteLine("Ingresa el Cv Correspondiente");
                int cdv = int.Parse(Console.ReadLine());
                if ( cdv == cv1) 
                {
                    Console.WriteLine("Seleccione opción \n 1. Retiro \n 2. Transferencia \n 3. Deposito \n 4. Consulta de Datos");
                    int op = int.Parse(Console.ReadLine());
                    switch (op) 
                    {
                        case 1:
                            Console.WriteLine("Ingresa la Cantidad que Deseas Retirar");
                            int ctd = int.Parse(Console.ReadLine());
                            Console.WriteLine("Ingresa el Cv Correspondiente");
                            int cvv = int.Parse(Console.ReadLine());

                            if (cvv == 1) //El uso del if es para cosas en las cuales se piden o toman como opciones
                            {
                                fondos1 = ctd - fondos1; 
                                if ( fondos1 < 0 ) 
                                {
                                    Console.WriteLine("Tu Transacción ha sido Realizada");
                                    Console.WriteLine("Tu Retiro es De: " + ctd);
                                    Console.WriteLine("El Saldo Restante es De: " + fondos1);
                                }
                                else 
                                {
                                    Console.WriteLine("No tienes los Fondos Suficientes");
                                }

                                break;
                            }
                            else
                            {
                                Console.WriteLine("Incorrecto");
                            }

                            break;

                        case 2:
                            Console.WriteLine("Transferencia");
                            Console.WriteLine("¿Deseas Continuar? \n 1. Si \n 2. No");
                            int optr = int.Parse(Console.ReadLine());
                            if (opt == 1) 
                            {
                                Console.WriteLine("Ingresa la Tarjeta la cual Deseas realizar la Tranferencia");
                                long tarj = Int64.Parse(Console.ReadLine());
                                if (tarj == tar2) 
                                {
                                    Console.WriteLine("Ingresa la Cantidad Deseada a Realizar:");
                                    int re = int.Parse(Console.ReadLine());
                                    if (re < fondos1) 
                                    {
                                        fondos2 += re;
                                        fondos1 += re;
                                        Console.WriteLine("Cantidad Deseada a Tranferir es: " + re);
                                        Console.WriteLine("La Tranferencia a la Tarjeta es: " + tarj);
                                        Console.WriteLine("Tranferencia Exitosa");
                                        time = DateTime.Now.ToString("f");
                                        Console.WriteLine("Hora del tiempo es: {0}", time);
                                    }
                                    else 
                                    {
                                        Console.WriteLine("No cuentas con los Fondos Suficientes");
                                    }
                                }
                                else
                                {
                                    if (tarj == tar3) 
                                    {
                                        Console.WriteLine("Ingresa la Cantidad que Deseas Realizar:");
                                        int re = int.Parse(Console.ReadLine());
                                        if (re < fondos2) 
                                        {
                                            fondos3 += re;
                                            fondos1 -= re;
                                            Console.WriteLine("Cantidad Deseada a Tranferir es: " + re);
                                            Console.WriteLine("La Tranferencia a la Tarjeta es: " + tarj);
                                            Console.WriteLine("Tranferencia Exitosa");
                                            time = DateTime.Now.ToString("f");
                                            Console.WriteLine("Hora del Tiempo es: {0}", time);
                                        }
                                        else 
                                        {
                                            Console.WriteLine("No cuentas con los Fondos Suficientes");
                                        }
                                    }
                                    else 
                                    {
                                        if (tarj == tar4) //Tarjeta 3
                                        {
                                            Console.WriteLine("Ingresa Cantidad Deseada: ");
                                            int re = int.Parse(Console.ReadLine());
                                            if (re < fondos1) 
                                            {
                                                fondos4 += re;
                                                fondos1 -= re;
                                                Console.WriteLine("Cantidad Deseada de Tranferir es: " + re);
                                                Console.WriteLine("Tranferencia de la Tarjeta es: " + tarj);
                                                Console.WriteLine("Tranferencia Exitosa");
                                                time = DateTime.Now.ToString("f");
                                                Console.WriteLine("Hora del Tiempo es: {0}", time);

                                            }
                                            else 
                                            {
                                                Console.WriteLine("No cuentas con los Fondos Suficientes");
                                            }

                                        }
                                        else 
                                        {
                                            Console.WriteLine("No Existe esa Tarjeta");
                                        }
                                    }
                                }
                            }

                            break;

                        case 3:
                            do 
                            {
                                Console.WriteLine("Deposito de Dinero");
                                Console.WriteLine("Ingresa Cantidad Deseada a Depositar (Solamente Billetes): ");
                                int dep = int.Parse(Console.ReadLine());
                                Console.WriteLine("La Cantidad Ingresada es: " + dep);
                                Console.WriteLine("¿Deseas Continuar? \n 1. Si \n 2. ¿Deseas Modificar Cantidad?");
                                opte = int.Parse(Console.ReadLine());

                                if (opte == 1) 
                                {
                                    Console.WriteLine("Deposito Exitoso");
                                    time = DateTime.Now.ToString();
                                    Console.WriteLine("La Hora del Deposito es: {0}", time);
                                }
                            } while (opte == 2);

                            break;

                        case 4: //Consulta de Datos
                            Console.WriteLine("Consulta de Datos");
                            Console.WriteLine("¿Deseas continuar? \n 1. Si \n 2. No");
                            opte = int.Parse(Console.ReadLine());
                            if (opte == 1) 
                            {
                                Console.WriteLine("Ingresa Cv Correspondiente: ");
                                int cvcv = int.Parse(Console.ReadLine());           
                                if (cv1 == cvcv) 
                                {
                                    string nomb1 = "Juan Montes";
                                    Console.WriteLine("Nombre: " +nomb1);
                                    Console.WriteLine("Numero de Tarjeta: " + tar1);
                                    Console.WriteLine("Cv de la Tarjeta: " + cv1);
                                    time = DateTime.Now.ToString("f");
                                    Console.WriteLine("La Hora de Consulta es: {0}", time);
                                    Console.WriteLine("Fondos de la Tarjeta: " + fondos1);
                                }
                            }
                            else 
                            {
                                Console.WriteLine("De acuerdo. ¡Hasta Pronto!");
                            }

                            break;

                        default:
                            break;
                    }


                }
                else 
                {
                    if (cdv == cv2) //Opción 2
                    {
                        Console.WriteLine("Selecciona opción \n 1. Retiro \n 2. Tranferencia \n 3. Deposito \n 4. Consulta de Datos");
                        int op = Int32.Parse(Console.ReadLine());
                        switch (op) 
                        {
                            case 1:
                                Console.WriteLine("Ingresa Cantidad Deseada a Retirar:");
                                int ctd = int.Parse(Console.ReadLine());
                                Console.WriteLine("Ingresa CV Correspondiente:");
                                int cvv = int.Parse (Console.ReadLine());

                                if (cvv == cv2) 
                                {
                                    fondos1 = ctd - fondos1;
                                    if (fondos2 < 0) 
                                    {
                                        Console.WriteLine("Tu transacción ha sido Realizada");
                                        Console.WriteLine("Tu retiro es de: " + ctd);
                                        Console.WriteLine("El saldo restante es de: " + fondos2);

                                    }
                                    else 
                                    {
                                        Console.WriteLine("No tienes fondos Suficientes");
                                    }


                                }
                                else 
                                {
                                    Console.WriteLine("Incorrecto");
                                }

                                break;

                            case 2:
                                Console.WriteLine("Tranferencia");
                                Console.WriteLine("¿Deseas Continuar? \n 1. si \n 2. no");
                                int optr = int.Parse(Console.ReadLine());
                                if (optr == 1) 
                                {
                                    Console.WriteLine("Ingrese Tarjeta deseada para Tranferir");
                                    long tarj = Int64.Parse(Console.ReadLine());
                                    if (tarj == tar1) 
                                    {
                                        Console.WriteLine("Ingresa la canitdad que deseas realizar:");
                                        int re = int.Parse(Console.ReadLine()); 
                                        if (re < fondos2) 
                                        {
                                            fondos1 += re;
                                            fondos2 -= re;
                                            Console.WriteLine("La cantidad que desea tranferir es: " + re);
                                            Console.WriteLine("La tranferencia a la tarjeta es: " + tarj);
                                            Console.WriteLine("Tranferencia exitosa");
                                            time = DateTime.Now.ToString("f");
                                            Console.WriteLine("La hora es: {0}", time);

                                        }
                                        else 
                                        {
                                            Console.WriteLine("No cuentas con los fondos Suficientes");
                                        }
                                    }
                                    else 
                                    { 
                                        if (tarj == tar3) 
                                        {
                                            Console.WriteLine("Ingresa la cantidad que deseas realizar");
                                            int re = int.Parse(Console.ReadLine());
                                            if (re < fondos2) 
                                            {
                                                fondos3 += re;
                                                fondos2 -= re;
                                                Console.WriteLine("La cantidad que deseas transferir es: " + re);
                                                Console.WriteLine("La tranferencia a la tarjeta es: " + tarj);
                                                Console.WriteLine("Tranferencia exitosa");
                                                time = DateTime.Now.ToString("f");
                                                Console.WriteLine("La hora es: {0}", time);

                                            }
                                            else 
                                            {
                                                Console.WriteLine("No cuentas con los fondos suficientes");
                                            }

                                        }
                                        else 
                                        {
                                            if (tarj == tar4) 
                                            {
                                                Console.WriteLine("Ingresa la cantidad que deseas retirar");
                                                int re = int.Parse(Console.ReadLine());
                                                if (re < fondos2) 
                                                {
                                                    fondos4 += re;
                                                    fondos2 -= re;
                                                    Console.WriteLine("La cantidad que deseas tranferir es: " + re);
                                                    Console.WriteLine("La tranferencia a la tarjeta es: " + tarj);
                                                    Console.WriteLine("Tranferencia Exitosa");
                                                    time = DateTime.Now.ToString("f");
                                                    Console.WriteLine("La hora es: {0}", time);

                                                }
                                                else 
                                                {
                                                    Console.WriteLine("No cuentas con los fondos suficientes");
                                                }

                                            }
                                            else
                                            {
                                                Console.WriteLine("No existe tarjeta");
                                            }
                                        }
                                    }
                                }
                                break;

                            case 3:
                                do
                                {
                                    Console.WriteLine("Deposito de Dinero");
                                    Console.WriteLine("Ingresa la cantidad que deseas depositar (solo billetes):");
                                    int dep = int.Parse(Console.ReadLine());
                                    Console.WriteLine("La cantidad ingresada es: " + dep);
                                    Console.WriteLine("¿Desea continuar? \n 1.si \n 2.Deseas modificar la cantidad");
                                    opte = int.Parse(Console.ReadLine());

                                    if (opte == 1)
                                    {
                                        Console.WriteLine("Deposito exitoso");
                                        time = DateTime.Now.ToString("f");
                                        Console.WriteLine("La Hora del deposito es: {0}", time);
                                    }
                                } while (opte == 2);

                                break;;
                        }
                    }
                }
            }
        }
    }
}
