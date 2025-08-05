using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Equipo
    {
        public string Nombre { get; set; }
        public int Puntos { get; set; }

        public Equipo(string nombre)
        {
            Nombre = nombre;
            Puntos = 0;
        }

        public void SumarPuntos(int puntos)
        {
            Puntos += puntos;
        }
    }
}

