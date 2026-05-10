using System.Windows;

namespace OOPLab2.Models
{
    public class Pryamougolnik : Mnogougolnik
    {
        private double _x, _y, _shirina, _vysota;

        public double X
        {
            get => _x;
            set { _x = value; ObnovitVershiny(); }
        }
        public double Y
        {
            get => _y;
            set { _y = value; ObnovitVershiny(); }
        }
        public double Shirina
        {
            get => _shirina;
            set { _shirina = value; ObnovitVershiny(); }
        }
        public double Vysota
        {
            get => _vysota;
            set { _vysota = value; ObnovitVershiny(); }
        }

        public Pryamougolnik(double x, double y, double shirina, double vysota)
        {
            _x = x;
            _y = y;
            _shirina = shirina;
            _vysota = vysota;
            ObnovitVershiny();
        }

        private void ObnovitVershiny()
        {
            Vershiny.Clear();
            Vershiny.Add(new Point(_x, _y));
            Vershiny.Add(new Point(_x + _shirina, _y));
            Vershiny.Add(new Point(_x + _shirina, _y + _vysota));
            Vershiny.Add(new Point(_x, _y + _vysota));
        }

        public override string Opisanie() => $"Rect({_x:F0},{_y:F0}, {_shirina:F0}×{_vysota:F0})";
    }
}