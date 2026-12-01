using System.Security.Cryptography.X509Certificates;

namespace Blatt10EnumStruct
{
    internal class Program
    {
        enum Wochentag { Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag, Sonntag }
        enum Farben { Rot, Grün, Blau, Cyan, Magenta, Gelb, Schwarz }
        static void GibFarbe() 
        { 
            Console.WriteLine((Farben)Random.Shared.Next(7)); 
        }

        enum Schwierigkeitsgrad
        {
            Leicht, Mittel, Schwer, Experte
        }
        enum Bürokratie
        {
            Erstellt, InBearbeitung, Überprüft, Veröffentlicht, Archiviert
        }
        enum Himmelsrichtung
        {
            Nord, Ost, Süd, West
        }
        static void Main(string[] args)
        {
            Wochentag heute = Wochentag.Dienstag;
            Console.WriteLine(heute);
            GibFarbe();
            Schwierigkeitsgrad lvl = Schwierigkeitsgrad.Experte;
            Console.WriteLine(lvl);

            Bürokratie dokument = Bürokratie.Erstellt;
            dokument = Bürokratie.InBearbeitung;
            Console.WriteLine(dokument);

            Himmelsrichtung richtung = Himmelsrichtung.Nord;
            Console.WriteLine($"Ich laufe richtung {richtung}");
        }
    }
}
