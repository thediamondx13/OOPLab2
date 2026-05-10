using System.Windows.Media;

namespace OOPLab2.Models
{
    public abstract class Figura
    {
        public Brush Tsvet { get; set; } = Brushes.Black;

        public double TolshchinaLinii { get; set; } = 2.0;

        public virtual string Opisanie() => GetType().Name;

        public override string ToString() => Opisanie();
    }
}