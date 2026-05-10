namespace OOPLab2.Models
{
    public class Krug(double x, double y, double radius) : Ellips(x, y, radius * 2, radius * 2)
    {
        public double Radius { get; private set; } = radius;

        public override string Opisanie() => $"Krug(c=({X:F0},{Y:F0}), R={Radius:F1})";
    }
}