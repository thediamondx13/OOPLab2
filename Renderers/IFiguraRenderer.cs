using OOPLab2.Models;

using System.Windows;

namespace OOPLab2.Renderers
{
    public interface IFiguraRenderer
    {
        UIElement Render(Figura figura, bool isPreview = false);
    }
}
