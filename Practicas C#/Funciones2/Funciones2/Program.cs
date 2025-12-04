using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Funciones2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre = "Guillermo";

            Console.WriteLine(nombre.GetType());

            Console.WriteLine("Esta es la creación de objetos random\nSe determinara la siguiente aisgnacion numerica del valor aleatorio del 1-3");
            //Creación de objetos random:
            Random aleartorio = new Random();

            // Asignación numerica del valor aleatorio:
            int numero = aleartorio.Next(1, 3); // Se puede llegar a establecer el valor min

            Console.WriteLine(numero);


            Console.WriteLine("\n");
            Console.WriteLine("Asginación numerica del valor aleatorio del 1 al 10_");
            //Crear objeto random:
            Random aleatorio1 = new Random();

            // asignar valor aleartorio a numero:
            int numero1 = aleatorio1.Next(1, 10);  // Se puedo establecer valor min

            Console.WriteLine(numero1);

            Console.WriteLine("\n");
            Console.WriteLine("El nombre de Guillermo cuenta con: ");
            string nombre1 = "Guillermo";

            // devuelve un valor entero que se puede imprimir directamente:
            int longitudNombre = nombre1.Length;

            Console.WriteLine(longitudNombre);


            Console.WriteLine("\n");
            Console.WriteLine("Uso del String deseos ( cambios en una frase ): \nMe voy a convertir en desarrollador de c# = Me voy a convertir / Me he convertido");
            string deseo = "Me voy a convertir en un desarrollardor de c#";

            string alcance = deseo.Replace("voy a convertir", "he convertido");

            Console.WriteLine(alcance);

            Console.WriteLine("\n");
            Console.WriteLine("Usos del ToUpper y ToLower: ");
            string nombre2 = "Juan";

            Console.WriteLine(nombre2.ToUpper());

            string nombre3 = "Maria Fernanda";
            Console.WriteLine(nombre3.ToLower());

            Console.WriteLine("\n");
            Console.WriteLine("Correcciosn de frases mal escrita: \n     Esta frese esto mal formade   ");
            string frase = "   Esta frase esta mal formada    ";

            // imprimir quitando espacios a los lados:
            Console.WriteLine(frase.Trim());

            Console.WriteLine("\n");
            Console.WriteLine("Uso del string frase:\nEjemplo Pepe = En esta frase se esconde Pepe");
            string frase1 = "En esta frase se esconde Pepe";

            if (frase1.Contains("Pepe")) 
            {
                Console.WriteLine("Hemos encontrado a Pepe!");
            }

            Console.WriteLine("\n");
            Console.WriteLine("Diferentes usos del comando DateTime: ");
            //creamos un objeto datetime con una fecha:
            Console.WriteLine("1. Comando DateTime fecha");
            DateTime fecha = new DateTime(1979, 08, 31);
            //Imprimir:
            Console.WriteLine("Nací el " + fecha);

            // Mostrar el dia de hoy: 
            Console.WriteLine("2. Comando DateTime Mostrar el dia de hoy");
            Console.WriteLine(DateTime.Today);

            // hoy con la hora: 
            Console.WriteLine("3. Comando DateTime Hora del dia de hoy");
            Console.WriteLine(DateTime.Now);

            // Conocer mañana: 
            Console.WriteLine("4. Comando DateTime Conocer la hora y dia del mañana");
            Console.WriteLine(DateTime.Today.AddDays(1));

            // Ver solo la fecha:
            Console.WriteLine("5. Comando DateTime Ver solamente la fecha");
            Console.WriteLine(DateTime.Now.ToString("F"));

            // Ver solo la hora: 
            Console.WriteLine("6. Comando DateTime Ver solo la hora");
            Console.WriteLine(DateTime.Now.ToString("F"));

            // Fecha formateada: 
            Console.WriteLine("7. Comando DateTime Fecha formateada");
            Console.WriteLine(DateTime.Now.ToString("dd/MM/yyy"));
        }
    }
}
