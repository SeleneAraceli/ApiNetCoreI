using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public static class Listas
    {
        private static List<Votacion> listaVotacion;

        static Listas()
        {
            ListaVotacion = new List<Votacion>();
        }

        public static List<Votacion> ListaVotacion { get => listaVotacion; set => listaVotacion = value; }
    }
}
