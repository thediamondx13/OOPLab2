namespace OOPLab2.Models
{
    public class Liniya(double x1, double y1, double x2, double y2) : Figura
    {
        public double X1 { get; set; } = x1;
        public double Y1 { get; set; } = y1;
        public double X2 { get; set; } = x2;
        public double Y2 { get; set; } = y2;

        public double DlinaLinii()
        {
            double dx = X2 - X1, dy = Y2 - Y1;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override string Opisanie() => $"Liniya({X1:F0},{Y1:F0})→({X2:F0},{Y2:F0})";
    }
}