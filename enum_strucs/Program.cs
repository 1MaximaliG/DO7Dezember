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

        static void Main(string[] args)
        {
            Datum date = new Datum();
            date.Tag = 15;
            date.Monat = Monat.Jannuar;
            date.Jahr = 1788;

            Console.WriteLine(date.Monat);
        }
    }
}
