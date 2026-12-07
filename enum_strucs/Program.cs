using System.Formats.Asn1;

namespace enum_strucs
{
    internal class Program
    {
        enum Monat
        {
            Jannuar = 1,
            Februar,
            März,
            April,
            Mai,
            Juni,
            Juli,
            August,
            September,
            Oktober,
            November,
            Dezember
        }
        enum Wochentag { Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag, Sonntag }
        struct Datum
        {
            public int Tag;
            public Monat Monat;
            public int Jahr;
        }
        enum Anrede { Herr, Frau, Meister, MeinGebieter, DunklerLord }
        struct Person
        {
            public Anrede Anrede;
            public string Vorname;
            public string Nachname;
            public Datum Geburtsdatum;
            public DateOnly Einstellungsdatum;
        }

        static void Main(string[] args)
        {
            Datum date = new Datum();
            date.Tag = 15;
            date.Monat = Monat.Februar;
            date.Jahr = 1788;

            Console.WriteLine(date.Monat);

            Person eins = new Person();
            eins.Anrede = Anrede.MeinGebieter;
            eins.Nachname = "Sauron";
            eins.Vorname = "Lord";
            eins.Einstellungsdatum = new DateOnly(522, 4, 21);
            eins.Geburtsdatum.Tag = 5;

            eins.Geburtsdatum.Monat = Monat.Februar;
            eins.Geburtsdatum.Jahr = 480;
            
            Console.WriteLine($"{eins.Anrede} {eins.Vorname} {eins.Nachname}");
            Console.WriteLine($"Geboren am: {eins.Geburtsdatum.Tag} {eins.Geburtsdatum.Monat} {eins.Geburtsdatum.Jahr}");
            Console.WriteLine($"in Knechtschaft seit: {eins.Einstellungsdatum}");
            Console.WriteLine(eins);

            
            
        }
    }
}
