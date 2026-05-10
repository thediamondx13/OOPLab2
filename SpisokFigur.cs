using OOPLab2.Models;

namespace OOPLab2
{
    public class SpisokFigur
    {
        private readonly List<Figura> _figury = [];

        public IReadOnlyList<Figura> Figury => _figury;

        public int Kolichestvo => _figury.Count;

        public void Dobavit(Figura f)
        {
            if (f != null) _figury.Add(f);
        }

        public bool UdalitPosledniyu()
        {
            if (_figury.Count == 0) return false;
            _figury.RemoveAt(_figury.Count - 1);
            return true;
        }

        public void Ochistit() => _figury.Clear();
    }
}
