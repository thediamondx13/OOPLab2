using System.Windows.Media;

namespace OOPLab2.Models
{
    public abstract class FiguraZamknutaya : Figura
    {
        public Brush TsvetZalivki { get; set; } = Brushes.Transparent;
    }
}