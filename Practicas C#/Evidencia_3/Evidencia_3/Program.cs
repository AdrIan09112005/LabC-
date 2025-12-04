using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Evidencia_3
{
    internal class Program
    {
        static void Main()
        {
            // Datos de prueba
            string numeroTarjeta = "123456789";
            string pin = "1234";
            decimal saldo = 12000;
            bool tarjetaVencida = false;

            // Menú principal
            Console.WriteLine("Bienvenido al sistema de banca electrónica");
            Console.WriteLine("1. Retiro de dinero");
            Console.WriteLine("2. Transferencia de fondos");
            Console.WriteLine("3. Depósito de fondos");
            Console.WriteLine("4. Consulta de saldos");
            Console.WriteLine("Seleccione una opción:");

            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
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
                    break;

                case 2:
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
                    break;

                case 3:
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
                    break;

                case 4:
                    // Consulta de saldos
                    if (numeroTarjeta == "123456789" && pin == "1234")
                    {
                        if (tarjetaVencida)
                        {
                            Console.WriteLine("Su plástico ha vencido, pase a ventanilla para obtener uno nuevo.");
                        }
                        else
                        {
                            Console.WriteLine("Su saldo actual es: " + saldo);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No se pudo realizar la consulta. Verifique los datos ingresados.");
                    }
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }
        }
    }
}
