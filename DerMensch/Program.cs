namespace DerMensch
{
    class Position
    {
        public int X;
        public int Y;
    }
    class Mensch
    {
        private string _name;
        private string _geschlecht;
        private float _größe;
        private float _gewicht;
        private int _alter;

        private int _energievorrat;
        private Position _position;
        public Mensch(string name, string geschlecht, float größe, float gewicht, int alter)
        {
            _name = name;
            _geschlecht = geschlecht;
            _größe = größe;
            _gewicht = gewicht;
            _alter = alter;
            _energievorrat = 100;
            _position = new Position() { X = 0, Y = 0 };
        }
        public void Vorstellen()
        {
            Console.WriteLine($"Hi, ich bin {_name}, {_geschlecht}, {_größe}m groß, wiege {_gewicht}kg und bin {_alter} Jahre alt.");
            WoBinIch();
        }
        public void WoBinIch()
        {
            Console.WriteLine($"Ich befinde mich grade bei x: {_position.X}, y: {_position.Y} und habe {_energievorrat} Energie.");
        }
        public void BewegenZu(int X, int Y)
        {
            if (_energievorrat >= (Math.Abs(_position.X - X) + Math.Abs(_position.Y - Y)))
            {
                _energievorrat -= (Math.Abs(_position.X - X) + Math.Abs(_position.Y - Y));
                _position.X = X;
                _position.Y = Y;
            }
            else
            {
                _gewicht--;
            }
            WoBinIch();
        }

        public void Essen(int FoodEnergie)
        {
            _energievorrat += FoodEnergie;
            if (_energievorrat > 100)
            {
                _energievorrat -=  (_energievorrat - 100) * 2;
                _gewicht++;
            }
            Console.WriteLine("Energie: "+_energievorrat);
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            Mensch ich = new Mensch("ich", "Ente", 1.75f, 85, 75);
            ich.Vorstellen();
            ich.BewegenZu(5, 5);
            ich.Essen(25);
            ich.Vorstellen();
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.BewegenZu(100, 155);
            ich.Vorstellen();
        }
    }
}
