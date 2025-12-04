using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sintaxis_IV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Conversiones Explicita e Implicita: ¿Qué es?...


            double temperatura = 34.5;
            int temperaturaMadrid;

            //Conversión explicita 
            //casting

            temperaturaMadrid =(int)temperatura;
            Console.WriteLine(temperaturaMadrid);

            //Conversión implicita

            int temperatura1 = 34;
            double temperaturaMadrid1 = temperatura1; 

            
            //Ejemplo temperaturas de Conversiones explicita e implicita

            
            //Diferentes maneras de una conversión implicita
            //Conversión implicita

            int habitantesCiudad = 10000000;
            long habitantesCiudad2018 = habitantesCiudad; 
            Console.WriteLine(habitantesCiudad2018);

            //2do Ejemplo conversión Implicita

            float pesoMaterial = 5.78F;

            double pesoMaterialPrecio = pesoMaterial; 
            Console.WriteLine(pesoMaterialPrecio);

        }
    }
}
