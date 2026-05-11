using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_musicstore
{
    public class album
    {
        private string titulo;
        private string artista;
        private int anyo;
        private bool disponible;
        

        public album(string titulo, string artista, int anyo, bool disponible )
        {
            this.titulo = titulo;
            this.artista = artista;
            this.anyo = anyo;
            this.disponible = disponible;
        }
        
        public string gettitle() {return titulo;}
        public string getartista() {return artista;}
        public int getanyo() {return anyo;}
        public bool isdisponible() {return disponible;}

        public override string ToString()
        {
            return titulo + "-" + artista +"("+anyo+")";
        }


    }
}
