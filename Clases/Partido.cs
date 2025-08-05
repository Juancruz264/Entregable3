using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Partido
    {
        public Equipo Equipo1 { get; set; }
        public Equipo Equipo2 { get; set; }
        public int GolesEquipo1 { get; set; }
        public int GolesEquipo2 { get; set; }

        public Partido(Equipo equipo1, Equipo equipo2, int goles1, int goles2)
        {
            Equipo1 = equipo1;
            Equipo2 = equipo2;
            GolesEquipo1 = goles1;
            GolesEquipo2 = goles2;
        }

        public void ProcesarResultado()
        {
            if (GolesEquipo1 > GolesEquipo2)
                Equipo1.SumarPuntos(3);
            else if (GolesEquipo2 > GolesEquipo1)
                Equipo2.SumarPuntos(3);
            else
            {
                Equipo1.SumarPuntos(1);
                Equipo2.SumarPuntos(1);
            }
        }
    }
}
