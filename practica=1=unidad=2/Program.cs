using System;
using System.Collections.Generic;

namespace PracticaUnidad2
{
    class Program
    {
        static void Main()
        {
            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();
            int cantidad;

            while (true)
            {
                Console.Write("Cantidad de personas: ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 1) break;
                Console.WriteLine("Valor no válido.");
            }

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write("Nombre: ");
                nombres.Add(Console.ReadLine());

                int edad;
                while (true)
                {
                    Console.Write("Edad: ");
                    if (int.TryParse(Console.ReadLine(), out edad))
                    {
                        edades.Add(edad);
                        break;
                    }
                    Console.WriteLine("Valor inválido.");
                }
            }

            if (cantidad == 1)
            {
                string tipo = (edades[0] >= 18) ? "mayor de edad" : "menor de edad";
                Console.WriteLine($"{nombres[0]} es {tipo}");
            }
            else
            {
                Console.WriteLine("\nLista general:");
                for (int i = 0; i < cantidad; i++)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]}");
                }

                List<string> mayores = new List<string>();
                List<string> menores = new List<string>();

                for (int i = 0; i < cantidad; i++)
                {
                    if (edades[i] >= 18) mayores.Add($"{nombres[i]} - {edades[i]}");
                    else menores.Add($"{nombres[i]} - {edades[i]}");
                }

                if (mayores.Count > 0)
                {
                    Console.WriteLine("\nMayores de edad:");
                    foreach (var m in mayores) Console.WriteLine(m);
                }

                if (menores.Count > 0)
                {
                    Console.WriteLine("\nMenores de edad:");
                    foreach (var m in menores) Console.WriteLine(m);
                }
            }
        }
    }
}