using System.Windows;

namespace OOPLab2.Models
{
    public class Romb : Mnogougolnik
    {
        public double CenterX { get; set; }
        public double CenterY { get; set; }
        public double DiagonalGorizontal { get; set; }
        public double DiagonalVertikal { get; set; }

        public Romb(double cx, double cy, double diagH, double diagV)
        {
            CenterX = cx; CenterY = cy;
            DiagonalGorizontal = diagH;
            DiagonalVertikal = diagV;

            Vershiny.Add(new Point(cx, cy - diagV / 2));
            Vershiny.Add(new Point(cx + diagH / 2, cy));
            Vershiny.Add(new Point(cx, cy + diagV / 2));
            Vershiny.Add(new Point(cx - diagH / 2, cy));
        }

        public override string Opisanie()
            => $"Romb(c=({CenterX:F0},{CenterY:F0}), {DiagonalGorizontal:F0}×{DiagonalVertikal:F0})";
    }
}