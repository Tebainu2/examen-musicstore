using examen_musicstore;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography.X509Certificates;

internal class Program
{
    public static void Main(string[] args)
    {
        List<album> listaAlbum = new List<album>();

        listaAlbum.Add(new album("The Dark Side of the Moon", "Pink Floyd", 1973, true));
        listaAlbum.Add(new album("Abbey Road", "The Beatles", 1969, true));
        listaAlbum.Add(new album("Thriller", "Michael Jackson", 1982, false));

        foreach (album album in listaAlbum)
        {
            Console.WriteLine(album.ToString());

        }

        foreach (album album1 in listaAlbum)
        {
            if (album1.getartista().Contains ("Metalica"))

            {
             Console.WriteLine(album1.ToString());
            }
        }



        DateTime dt = DateTime.Now;
        Console.WriteLine(dt.ToShortDateString);

}
    public static void guardarAlbum(List<album> albums, string ruta)
    {
      StreamWriter sw = File.CreateText(ruta);
        foreach (album album in albums)
        {
            sw.WriteLine(album.gettitle+";"+album.getartista+";"+album.getanyo+";"+album.isdisponible);
        }

    }


}
