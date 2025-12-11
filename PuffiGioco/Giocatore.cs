using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuffiGioco
{
    public abstract class Giocatore
    {
        public struct Punto
        {
            public Punto(double x, double y)
            {
                X = x;
                Y = y;
            }
            public double X { get; }
            public double Y { get; }

            public override string ToString() => $"({X}, {Y})";
        }

        public Punto Posizione { get; set; }
        public string Nome { get; set; }
        public Image Immagine { get; set; }

        public Giocatore(double x, double y, string nome)
        {
            Posizione = new Punto(x, y);
            Nome = nome;  
        }
    }

    public class Puffo : Giocatore
    {
        public Puffo(double x, double y, string nome = "Puffo")
            : base(x, y, nome)
        {
            Immagine = Image.FromFile("puffo.png");
        }
    }

    public class Gargamella : Giocatore
    {
        public Gargamella(double x, double y)
            : base(x, y, "Gargamella")
        {
            Immagine = Image.FromFile("gargamella.png");
        }
    }
}
