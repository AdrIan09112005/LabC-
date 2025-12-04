using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FuncionesPropias
{
    internal class Program
    {
        /*static void cuentaChiste() 
        {
            Console.WriteLine("Habia un perro llamado resistol, ");
            Console.WriteLine("se cayo y se pego");
        }

        static void Main(string[] args) 
        {
            char opcion;
            do 
            {
                cuentaChiste();
                Console.WriteLine("Deseas leer nuevamente el chiste? (Y/N): ");
                opcion = char.Parse(Console.ReadLine());
            } while (opcion == 'Y' || opcion == 'y');

            Console.WriteLine("Gracias");
        }*/

        /*static double CalculaSalario(int horas, double tabulador, bool puntualidad)
        {
            double salario = (horas + tabulador);
            if (puntualidad == true)
                salario += 400;
            return salario;
        }

        static void Main(string[] args)
        {
            int horas; double tabulador; char sino; bool puntualidad; double salario;

            Console.WriteLine("Introduce las horas trabajadas: ");
            horas = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Introduce el tabulador de horas: ");
            tabulador = Int32.Parse(Console.ReadLine());
            Console.WriteLine("El trabajador fue puntual en la jornada? (Y/N): ");
            sino = char.Parse(Console.ReadLine());

            if (sino == 'Y' || sino == 'y')
            {
                puntualidad = true;
            }
            else
            {
                puntualidad = false;
            }
            salario = CalculaSalario(horas, tabulador, puntualidad); // Aqui se llama a la función
            Console.WriteLine("El salario es: " + salario);
         }*/


        // Función que imrpime el menu principal en consola
           static void Menu() 
           {
               // Todo lo que hará nuestra función
               char op;
               do
               {
                   Console.WriteLine("Seleciona una opción: ");
                   Console.WriteLine("\t1 - Imprime un saludo");
                   Console.WriteLine("\t2 - Imprime una despedida");
                   Console.WriteLine("\ts - Salir");
                   op = char.Parse(Console.ReadLine());

                   switch (op)
                   {
                       case '1':
                           Console.WriteLine("Hola, espero que todo esté bien. ");
                           break;
                       case '2':
                           Console.WriteLine("¡Nos estaremos viendo pronto!");
                           break;
                       case 's':
                           return;
                       default:
                           Console.WriteLine("No se reconce la opción. ");
                           break;
                   }

                   Console.WriteLine("Pulsa cualquier tecla para regresar al menú... ");
                   Console.ReadLine();
                   Console.Clear();
               } while (op != 's');
           }

           // Éste es nuestro procedieminto principal, donde siempre hemos trabajado
           static void Main(string[] args)
           {
               // Aquí estará todo nuestro código
               Menu();
           }
    }
}
