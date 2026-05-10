namespace OOPLab2.Models
{
    public class Otrezok(double x1, double y1, double x2, double y2) : Liniya(x1, y1, x2, y2)
    {
        public double RadiusMarkera { get; set; } = 4;

        public override string Opisanie() => $"Otrezok({X1:F0},{Y1:F0})→({X2:F0},{Y2:F0}), L={DlinaLinii():F1}";
    }
}