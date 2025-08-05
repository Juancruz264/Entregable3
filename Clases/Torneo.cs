using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Torneo
    {
        public List<Equipo> Equipos { get; set; } = new List<Equipo>();
        public List<Partido> Partidos { get; set; } = new List<Partido>();

        public void RegistrarEquipo(string nombre)
        {
            Equipos.Add(new Equipo(nombre));
        }

        public void RegistrarPartido(string nombre1, string nombre2, int goles1, int goles2)
        {
            var equipo1 = Equipos.FirstOrDefault(e => e.Nombre == nombre1);
            var equipo2 = Equipos.FirstOrDefault(e => e.Nombre == nombre2);

            if (equipo1 == null || equipo2 == null)
            {
                Console.WriteLine("Uno o ambos equipos no existen.");
                return;
            }

            var partido = new Partido(equipo1, equipo2, goles1, goles2);
            partido.ProcesarResultado();
            Partidos.Add(partido);
        }

        public void MostrarTabla()
        {
            var tabla = Equipos.OrderByDescending(e => e.Puntos);
            Console.WriteLine("Tabla de posiciones:");
            foreach (var equipo in tabla)
            {
                Console.WriteLine($"{equipo.Nombre} - {equipo.Puntos} puntos");
            }
        }
    }
}


