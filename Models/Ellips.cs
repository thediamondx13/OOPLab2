namespace OOPLab2.Models
{
    public class Ellips(double x, double y, double shirina, double vysota) : FiguraZamknutaya
    {
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
        public double Shirina { get; set; } = shirina;
        public double Vysota { get; set; } = vysota;

        public override string Opisanie() => $"Ellips(c=({X:F0},{Y:F0}), {Shirina:F0}×{Vysota:F0})";
    }
}