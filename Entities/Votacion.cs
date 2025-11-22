using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Votacion
    {
        private string candidato;
        private int voto;

        public Votacion() { }

        public Votacion(string candidato, int voto)
        {
            this.candidato = candidato;
            this.voto = voto;
        }

        public string Candidato { get => candidato; set => candidato = value; }
        public int Voto { get => voto; set => voto = value; }
    }
}
