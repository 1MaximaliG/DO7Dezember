using System.Net.Http.Headers;

namespace OOPBeispiele
{

    class Auto
    {
        private string _marke;//Individuell in jedem Objekt
        private bool _isGestartet;
        private static int _anzahl;//Statische Member sind in der Klasse, nicht im Objekt
        public string farbe;
        private string motor;
        public Auto()
        {
            _anzahl++;
        }
        public Auto(string marke)
        {
            _marke = marke;
            _anzahl++;
        }
        public Auto(string marke, string farbe)
        {
            _marke = marke;
            this.farbe = farbe;
            _anzahl++;
        }
        public static void SchonErstellt() { Console.WriteLine("in klasse " + _anzahl); }
        public void Erstellt() { Console.WriteLine("in Objekt " + _anzahl); }
        public void SetMarke(string marke)
        {
            _marke = ">>>" + marke + "<<<";
        }
        public string GetMarke()
        {
            return _marke;
        }
        public bool IstAn()
        {
            return _isGestartet;
        }
        public void setMotor(string motor)
        {
            this.motor = motor;
        }
        public string GetMotor()
        {
            return motor;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Auto auto = new Auto("benz", "grün");
            Auto zwei = new Auto("Maybach");
            //zwei.SchonErstellt();
            auto = new Auto();
            auto = new Auto();
            auto = new Auto();
            auto = new Auto();
            auto = new Auto();
            auto = new Auto("Willy");
            Console.WriteLine(auto.GetMarke());
            auto.SetMarke("Benz");
            Console.WriteLine(auto.IstAn());
            auto.farbe = "Blau";
            Console.WriteLine(auto.farbe);
            auto.farbe = "Volkswagen";
            Console.WriteLine(auto.farbe);
            auto.setMotor("VR6");
            Console.WriteLine(auto.GetMotor());
            auto.Erstellt(); //Aufruf der Statischen Variable aus dem Objekt
            zwei.Erstellt();
            Auto.SchonErstellt(); //Aufruf der Statischen Variablen aus der Klasse über die Statische Methode
        }
    }
}
