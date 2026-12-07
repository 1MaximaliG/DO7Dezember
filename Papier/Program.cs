namespace PapierAufgabe
{
    class Papier
    {
        private float _länge;
        private float _breit;
        public float Maße()
        {
            return _länge*_breit/10000;
        }
        public void SetLänge(float l) 
        {
            _länge = l;
        }
        public void SetBreite(float breite)
        {
            _breit = breite;
        }
        public void Ausgabe()
        {
            Console.WriteLine($"Das Papier mit der Länge {_länge} cm und Breite {_breit} cm hat eine Fläche von {Maße()} Quadratmeter.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Papier blatt = new Papier();
            blatt.SetBreite(32.60f);
            blatt.SetLänge(99.5f);
            blatt.Ausgabe();
        }
    }
}
