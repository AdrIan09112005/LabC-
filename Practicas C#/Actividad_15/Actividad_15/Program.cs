using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_15
{
    internal class Program
    {
        // Función para Solicitar Datos de Matriz m * j
        static int[,] ingresoDatos(int m, int jug) 
        {
            int[,] matriz = new int[m, jug];

            // Solicitar orden del cuadro
            for (int i = 0; i < m; i++) 
            {
                for (int j = 0; j < jug; j++) 
                {
                    Console.WriteLine("Ingresa el número de goles en el mes" + i + "del jugador" + j);
                    matriz[i, j] = Int32.Parse(Console.ReadLine()); 
                }
            }
            return matriz;
        }
        
        //Función para convertir fill a string
        static string matrizaString(int[,] matriz, int fila, int m) 
        {
            int columna = m;
            string filaString = " ";

            for (int i = 0; i < columna; i++) 
            {
                filaString += matriz[fila, i].ToString();
                if (i < columna - 1) 
                {
                    filaString += " ";
                }
            }
            return filaString;
        }

        static void Main(string[] args)
        {
            // Declaración de Variables

            int j; // Número de jugadores
            int m; // Número de meses 
            string linea; // Linea a escribir

            // Ingreso de Datos 

            Console.WriteLine("Bienvenido al Programa de Estadistica");
            Console.WriteLine("Ingresa el número de jugadores: ");
            j = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa el número de meses: ");
            m = Int32.Parse(Console.ReadLine());

            // Declaración de Matriz 
            int[,] matriz = new int[m, j];

            // Ingreso de Datos
            matriz = ingresoDatos(m, j);

            // Escribir matriz en Bloc de Notas 
            try 
            {
                StreamWriter sw = new StreamWriter("C:\\Users\\alans\\OneDrive\\Escritorio\\basedeDatos.txt");

                // Convertir filar a string
                for (int i = 0; i < j; j++) 
                {
                    linea = matrizaString(matriz, i, m);
                    sw.WriteLine(linea);
                }
                sw.Close();
            }

            catch(Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally 
            {
                Console.WriteLine("Archivo escrito");
            }
        }
    }
}
