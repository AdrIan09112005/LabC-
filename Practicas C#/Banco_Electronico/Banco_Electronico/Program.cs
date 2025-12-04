using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Banco_Electronico
{
    internal class Program
    {
        static void Menu() 
        {
            char op;
            do
            {
                Console.WriteLine("Selecciona una opción: ");
                Console.WriteLine("1. Retiro de Dinero");
                Console.WriteLine("2. Transferencia de Fondos");
                Console.WriteLine("3. Deposito de Fondos");
                Console.WriteLine("4. Consulta de Datos");
                Console.WriteLine("s. SALIR");
                op = char.Parse(Console.ReadLine());    

                switch (op)
                {
                    // Primer caso
                    // Usamos este primer caso para solicitar la opción 1. Retiro de Dinero
                    case '1':
                        RetiroDinero();
                        Console.WriteLine("Pulsa cualquier tecla para regresar al Menu...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case '2':
                        TranferenciaDinero();
                        Console.WriteLine("Pulsa cualquier tecla para regresar al Menu...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case '3':
                        DepositoFondos();
                        Console.WriteLine("Pulsa cualquier tecla para regresar al Menu");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case '4':
                        ConsultaDatos();
                        Console.WriteLine("Pulse cualquier tecla para regresar al Menu");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case 's':
                        return;
                    default:
                        Console.WriteLine("No se reconoce la opción");
                        break;
                }

            } while (op != 's');
        }

        // Función especial para el Retiro de Dinero
        static void RetiroDinero() 
        {
            Console.WriteLine("*********************************");
            Console.WriteLine("Bienvenido.¿Desea retirar dinero?");
            Console.WriteLine("*********************************");
            char option;
            do
            {
                Console.WriteLine("S/N");
                option = char.Parse(Console.ReadLine());
            }
            while (option == 'Y' || option == 'y' && option == 'N' || option == 'n');


            // Solicitud de Datos del Usuario 
            string numeroTarjeta = "123456789";
            string pin = "123";
            bool tarjetaVencida = false;
            decimal saldo = 1000;


            // Retiro de dinero
            Console.WriteLine("Ingrese el monto a retirar:");
            decimal montoRetiro = decimal.Parse(Console.ReadLine());

            if (montoRetiro <= saldo && numeroTarjeta == "123456789" && pin == "1234" && !tarjetaVencida)
            {
                saldo -= montoRetiro;
                Console.WriteLine("Retiro exitoso. Nuevo saldo: " + saldo);
            }
            else
            {
                Console.WriteLine("No se pudo realizar el retiro. Verifique los datos ingresados.");
            }
        }

        // Función unica para la Tranferencia de Dinero
        static void TranferenciaDinero() 
        {
            // Solicitud de Datos del Usuario 
            decimal saldo = 1000;

            // Transferencia de fondos
            Console.WriteLine("Ingrese el número de cuenta destino:");
            string numeroCuentaDestino = Console.ReadLine();

            Console.WriteLine("Ingrese el monto a transferir:");
            decimal montoTransferencia = decimal.Parse(Console.ReadLine());

            if (montoTransferencia <= saldo && numeroCuentaDestino != "")
            {
                saldo -= montoTransferencia;
                Console.WriteLine("Transferencia exitosa. Nuevo saldo: " + saldo);
            }
            else
            {
                Console.WriteLine("No se pudo realizar la transferencia. Verifique los datos ingresados.");
            }
        }

        // Función unica para el Depositar los fondos del usuario
        static void DepositoFondos() 
        {
            // Solicitud de Datos del Usuario 
            decimal saldo = 1000;

            // Depósito de fondos
            Console.WriteLine("Ingrese el número de tarjeta a depositar:");
            string numeroTarjetaDeposito = Console.ReadLine();

            Console.WriteLine("Ingrese el monto a depositar:");
            decimal montoDeposito = decimal.Parse(Console.ReadLine());

            if (numeroTarjetaDeposito != "" && montoDeposito > 0)
            {
                saldo += montoDeposito;
                Console.WriteLine("Depósito exitoso. Nuevo saldo: " + saldo);
            }
            else
            {
                Console.WriteLine("No se pudo realizar el depósito. Verifique los datos ingresados.");
            }
        }

        // Función unica para la Consulta de Datos del usuario
        static void ConsultaDatos() 
        {
            // Datos del Usuario
            string numeroTarjeta = "123456789";
            string pin = "123";
            bool tarjetaVencida = false;
            decimal saldo = 1000;

            // Consulta de saldos
            if (numeroTarjeta == "123456789" && pin == "1234")
            {
                if (tarjetaVencida)
                {
                    Console.WriteLine("Su plástico ha vencido, pase a ventanilla para obtener uno nuevo.");
                }
                else
                {
                    Console.WriteLine("Bienvenido");
                    Console.WriteLine("Su saldo actual es de: " + saldo);
                }
            }
            else
            {
                Console.WriteLine("No se pudo realizar la consulta. Verifique los datos ingresados.");
            }
        }


        // CONSOLA PRINCIPAL
        static void Main(string[] args)
        {
            Console.WriteLine("****************************");
            Console.WriteLine("Bienvenido al Cajero Virtual");
            Console.WriteLine("****************************");

            Menu();
        }
    }
}
