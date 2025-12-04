using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_13
{
    internal class Program
    {
        static double CalcularPrecio(int distancia)
        {
            int tarifaFija = 1000; int KmLimite1 = 300; int KmLimite2 = 1000;
            double costoPorKm1 = 5; double costoPorKm2 = 3;

            double precio = 0;

            if (distancia <= KmLimite1)
            {
                precio = tarifaFija;
            }
            else if (distancia <= KmLimite2)
            {
                precio = tarifaFija + (costoPorKm1 * (distancia - KmLimite1));
            }
            else
            {
                precio = tarifaFija + (costoPorKm1 * (KmLimite2 - KmLimite1)) + (costoPorKm2 * (distancia - KmLimite2));
            }

            return precio;
        }

        static void Main()
        {
            Console.WriteLine("¡Bievenido de nuevo usuario!\n¡Este es el nuevo programa inovador para que puedas facturar la renta de nuestros coches!");
            Console.Write("Por favor, ingresa la distancia recorrida: ");
            if (int.TryParse(Console.ReadLine(), out  int distancia))
            {
                if (distancia >= 0)
                {
                    double precio = CalcularPrecio(distancia);
                    Console.WriteLine($"El precio a cobrar es: ${precio}");
                }
                else
                {
                    Console.WriteLine("La distancia no puede ser negativa.");
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingresa una distancia válida en kilómetros.");
            }
        }
    }
}
