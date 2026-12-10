using System.Diagnostics;
using System.Runtime.InteropServices.Swift;

namespace Verkehrssünder
{
    //enum Sünden
    //{
    //    LeichterVersoß = 1,
    //    SchweresDelikt
    //}
    class Punktekonto
    {
        private int[] _konto;
        private bool _schonMalVerloren;
        public Punktekonto()
        {
            _konto = new int[10];
        }
        private void Einfügen(int punkt)
        {
            for (int i = 0; i < _konto.Length; i++)
            {
                if (_konto[i] == 0)
                {
                    _konto[i] = punkt;
                    if (i == 9)
                    {
                        Console.WriteLine("Konto íst voll");
                        Punktestand();
                        Console.WriteLine("Dein Lappen ist für {0} weg.", LappenWeg()) ;
                        LappenWeg();
                        _konto = new int[10];
                    }
                    break;
                }
            }
        }
        public void LeichterVerstoß()
        {
            Einfügen(1);
            Console.WriteLine("Leicheter Verstoß- du bekommst einen Punkt");
        }
        public void SchweresDelikt()
        {
            Einfügen(2);
            Console.WriteLine("Schweres Delikt - du bekommst zwei Punkte");
        }
        void Punktestand()
        {
            foreach (int n in _konto)
                if (n != 0)
                    Console.WriteLine("Eintrag: " + n);
            Console.WriteLine("Gesamt " + Kontostand());
        }
        private int Kontostand()
        {
            int sum = 0;
            foreach (int n in _konto)
            {
                sum += n;
            }
            return sum;
        }
        private string LappenWeg()
        {
            _schonMalVerloren = true;
            switch (Kontostand())
            {
                case > 18: return "1 Jahr";
                case > 15: return "6 Monate";
                case > 12: return "3 Monate";
                default: return "1 Monat";
            }
        }
        public bool SchonMalVerloren() { return _schonMalVerloren; }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Punktekonto eins = new Punktekonto();
            Punktekonto zwei = new Punktekonto();
            Punktekonto drei = new Punktekonto();
            Punktekonto vier = new Punktekonto();
            while (!eins.SchonMalVerloren() ||
                !zwei.SchonMalVerloren() ||
                !drei.SchonMalVerloren() ||
                !vier.SchonMalVerloren())
            {
                switch (Random.Shared.Next(8))
                {
                    case 0: eins.LeichterVerstoß(); continue;
                    case 1: zwei.LeichterVerstoß(); continue;
                    case 2: drei.LeichterVerstoß(); continue;
                    case 3: vier.LeichterVerstoß(); continue;
                    case 4: vier.SchweresDelikt(); continue;
                    case 5: drei.SchweresDelikt(); continue;
                    case 6: zwei.SchweresDelikt(); continue;
                    default: eins.SchweresDelikt(); continue;
                }
            }


        }
    }
}
