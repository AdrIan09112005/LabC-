using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archivo__Practica_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string line;
            try 
            {
                // Pase la ruta del archivo y el nombre del archivo al constructor StreamReader
                // Recuerda que la diagonal invertida determina el inicio de una secuencia de escape,
                // al poner doble diagonal invertida se inserta solo una, ej: C:\\ - C: \
                StreamReader sr = new StreamReader("C:\\Users\\alans\\OneDrive\\Escritorio\\Archivo.txt");

                // Leer la primera linea de texto 
                line = sr.ReadLine();

                // Continue leyendo hasta llegar al final del archivo 
                while(line != null) 
                {
                    // Escriba la mentira en la ventana de la consola
                    Console.WriteLine(line);
                    // Leer la siguiente linea 
                    line = sr.ReadLine();
                }
                // Cerrar el archivo 
                sr.Close();
                Console.ReadLine();
            }
            catch(Exception e)
            {
                Console.WriteLine("Excepción: " + e.Message);
            }
            finally 
            { 
                Console.WriteLine("Archivo leído con éxito!");
            }
        }
    }
}
