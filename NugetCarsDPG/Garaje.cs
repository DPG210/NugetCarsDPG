using NugetCarsDPG;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace NugetCarsDPG
{
    public class Garaje
    {
        private List<Coche> coches;

        public Garaje()
        {
            this.coches = new List<Coche>();
            Coche c = new Coche
            {
                IdCoche = 0,
                Marca = "DMG",
                Modelo = "Delorian",
                Imagen = "https://static.motor.es/fotos-noticias/2015/10/min652x435/curiosidades-delorean-regreso-al-futuro-201523728_4.jpg%22"
            }
            ;
            this.coches.Add(c);
            c = new Coche
            {
                IdCoche = 1,
                Marca = "PONTIAC"
                ,
                Modelo = "FireBird"
                ,
                Imagen = "https://i.ytimg.com/vi/UJFwmjfTSJw/hqdefault.jpg"
            };
            this.coches.Add(c);
            c = new Coche
            {
                IdCoche = 2
                ,
                Marca = "Volkswagen"
                ,
                Modelo = "Escarabajo"
                ,
                Imagen = "https://i.ytimg.com/vi/AP-HLHi0HUw/maxresdefault.jpg"
            };
            this.coches.Add(c);
            c = new Coche
            {
                IdCoche = 3
                ,
                Marca = "Citroen"
                ,
                Modelo = "2 CV"
                ,
                Imagen = "http://iconroad.es/onewebmedia/Iconos%20Citro%C3%ABn%202CV%20En%20el%20cine%204.png"
            };
            this.coches.Add(c);
            c = new Coche
            {
                IdCoche = 4
                 ,
                Marca = "Citroen"
                ,
                Modelo = "C3 2022"
                 ,
                Imagen = "http://iconroad.es/onewebmedia/Iconos%20Citro%C3%ABn%202CV%20En%20el%20cine%204.png"
            };
            this.coches.Add(c);
        }

        public List<Coche> GetCoches()
        {
            return this.coches;
        }

        public Coche FindCoche(int idCoche)
        {
            return this.coches.FirstOrDefault(z => z.IdCoche == idCoche);
        }
    }
}