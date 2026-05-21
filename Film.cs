using System;
using System.Collections.Generic;
using System.Text;

namespace FilmArsivSistemi
{
    public class Film
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public string Tur { get; set; }

        public string Yonetmen { get; set; }

        public int YayinYili { get; set; }

        public double Puan { get; set; }

        public string? AfisResmiYolu { get; set; }
    }
}
