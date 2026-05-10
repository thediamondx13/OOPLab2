namespace OOPLab2.Models
{
    public class Tochka(double x, double y) : Figura
    {
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
        public double Razmer { get; set; } = 5;

        public override string Opisanie() => $"Tochka({X:F0}, {Y:F0})";
    }
}