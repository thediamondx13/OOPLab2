using System.Windows;
using System.Windows.Media;

namespace OOPLab2.Models
{
    public abstract class Mnogougolnik : FiguraZamknutaya
    {
        protected PointCollection Vershiny { get; set; } = [];

        public IReadOnlyList<Point> GetVershiny() => [.. Vershiny];
    }
}