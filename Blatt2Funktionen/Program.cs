namespace Blatt2Funktionen
{
    internal class Program
    {
        static double PfundInKilo(double pfund)
        {
            return pfund * 0.45352;
        }
        static decimal SterlingInEuro(decimal pfund)
        {
            return pfund * 1.19m;
        }
        static double FahrenheitInCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
        static double CelsiusInFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
        static void Wechselkurs(decimal wert, decimal kurs, string währung)
        {
            Console.WriteLine($"Ergebnis: {wert * kurs:F2} {währung}");
        }
        static double BMI(double gewicht, double größeInMeter)
        {
            return gewicht / (größeInMeter * größeInMeter);
        }
        static void Gewichtskategorie(double gewicht, double größeInMeter)
        {
            double bmi = BMI(gewicht, größeInMeter);
            if (bmi < 18.5)
            {
                Console.WriteLine("Untergewich");
            }
            else if (bmi < 25)
            {
                Console.WriteLine("Langweilig");
            }
            else
            {
                Console.WriteLine("Fett !!!!!");
            }
        }

        static string ZufallsString(string[] liste)
        {
            //int n = liste.Length;
            //Random randy = new Random();
            //int zufall = randy.Next(0, n);
            //string ausgabe = liste[zufall];
            //return ausgabe;
            return liste[Random.Shared.Next(liste.Length)];
        }

        static void Namensgenerator()
        {
            string[] vornamen = { "Hans", "Lisa", "Redur", "Alexander", "Iryna", "Christine" };
            string[] nachnamen = { "Schimmelpfennig", "Heuchelheimer", "Casperknauser", "König", "Weber", "Schmied", "Schmitt", "Schmidt", "Schmitz", "Müller", "Meier", "Maier", "Mayer", "Meyer", "Schulte" };
            Console.WriteLine($"{ZufallsString(vornamen)} {ZufallsString(nachnamen)}");
        }
        static void NamensgeneratorRex()
        {
            string[] vornamen = { "Hans", "Lisa", "Redur", "Alexander", "Iryna", "Christine" };
            string[] nachnamen = { "Schimmelpfennig", "Heuchelheimer", "Casperknauser", "König", "Weber", "Schmied", "Schmitt", "Schmidt", "Schmitz", "Müller", "Meier", "Maier", "Mayer", "Meyer", "Schulte" };
            string[] titel = { "Graf", "Voigt", "König", "Baron", "Landgraf", "Herzog", "Kaiser", "Prinzessin" };
            if (Random.Shared.Next(10) == 0)
                Console.WriteLine($"-> {ZufallsString(titel)} {ZufallsString(vornamen)} {ZufallsString(nachnamen)}");
            else
                Console.WriteLine($"{ZufallsString(vornamen)} {ZufallsString(nachnamen)}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine($"{PfundInKilo(2):F2}");
            Console.WriteLine($"{SterlingInEuro(2):F2} €");
            Console.WriteLine($"{FahrenheitInCelsius(0):F2}°C");
            Console.WriteLine($"{CelsiusInFahrenheit(100):F2}°F");
            Wechselkurs(67.55m, 1.337m, "BitLCoin");
            Gewichtskategorie(61, 1.82);
            for (int i = 0; i < 25; i++)
                NamensgeneratorRex();
        }
    }
}
