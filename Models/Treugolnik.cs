using System.Windows;

namespace OOPLab2.Models
{
    public class Treugolnik : Mnogougolnik
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double X3 { get; set; }
        public double Y3 { get; set; }

        public Treugolnik(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            X1 = x1;
            Y1 = y1;
            
            X2 = x2;
            Y2 = y2;
            
            X3 = x3;
            Y3 = y3;

            Vershiny.Add(new Point(X1, Y1));
            Vershiny.Add(new Point(X2, Y2));
            Vershiny.Add(new Point(X3, Y3));
        }

        public override string Opisanie() => $"Treug({X1:F0},{Y1:F0}) ({X2:F0},{Y2:F0}) ({X3:F0},{Y3:F0})";
    }
}