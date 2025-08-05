using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Torneo torneo = new Torneo();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("Menú del Torneo:");
                Console.WriteLine("1. Registrar equipo");
                Console.WriteLine("2. Registrar partido");
                Console.WriteLine("3. Mostrar tabla de posiciones");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese nombre del equipo: ");
                        string nombreEquipo = Console.ReadLine();
                        torneo.RegistrarEquipo(nombreEquipo);
                        break;

                    case "2":
                        Console.Write("Nombre del equipo 1: ");
                        string eq1 = Console.ReadLine();
                        Console.Write("Goles del equipo 1: ");
                        int goles1 = int.Parse(Console.ReadLine());

                        Console.Write("Nombre del equipo 2: ");
                        string eq2 = Console.ReadLine();
                        Console.Write("Goles del equipo 2: ");
                        int goles2 = int.Parse(Console.ReadLine());

                        torneo.RegistrarPartido(eq1, eq2, goles1, goles2);
                        break;

                    case "3":
                        torneo.MostrarTabla();
                        break;

                    case "4":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }

            Console.WriteLine("¡Gracias por usar el sistema de torneos!");
        }
    }
}
