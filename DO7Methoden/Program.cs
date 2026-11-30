using System.Security.Cryptography.X509Certificates;

namespace DO7Methoden
{
    internal class Program
    {
        static void Aufgabe1(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                Console.Write($"{array[i],4}-");
                //Console.Write(array[i].ToString().PadLeft(4));
            }
            Console.Write($"{array[array.Length - 1],4}");
        }
        static void Aufgabe2(int zahl)
        {
            string erstellen = "";
            while (zahl / 2 > 0)
            {
                erstellen = erstellen + (zahl % 2).ToString();
                zahl = zahl / 2;
            }
            if (zahl == 1)
            {
                erstellen = erstellen + "1";
            }
            //Bonus
            int n = 4 - erstellen.Length % 4;
            if (n != 4)
            {
                for (int i = 0; i < n; i++)
                {
                    erstellen = erstellen + "0";
                }
            }
            //ende Bonus
            for (int i = erstellen.Length - 1; i >= 0; i--)
            {
                Console.Write(erstellen[i]);
                if (i % 4 == 0)
                {
                    Console.Write(" ");
                }
            }
        }
        static string Aufgabe3(int zahl)
        {
            string erstellen = "";
            while (zahl > 0)
            {
                erstellen = (zahl % 2).ToString() + erstellen;
                zahl = zahl / 2;
            }
            //Bonus
            int n = 4 - erstellen.Length % 4;
            if (n != 4)
            {
                for (int i = 0; i < n; i++)
                {
                    erstellen = "0" + erstellen;
                }
            }
            //ende Bonus

            return erstellen;
        }
        static int[] Aufgabe4(int zahl)
        {
            int[] rückgabe = new int[zahl];
            for (int i = 0; i < rückgabe.Length; i++)
            {
                rückgabe[i] = Random.Shared.Next(1, 50);
            }
            return rückgabe;
        }

        static int[] Aufgabe5(int zahl, int max, int min)
        {
            int[] rückgabe = new int[zahl];
            for (int i = 0; i < rückgabe.Length; i++)
            {
                rückgabe[i] = Random.Shared.Next(min, max + 1);
            }
            return rückgabe;
        }
        static void Main(string[] args)
        {
            int[] abc = { 1, 2, 3, 4, 5, 527 };
            Aufgabe1(abc);
            Console.WriteLine();

            Aufgabe2(65533);

            string text = Aufgabe3(65533);
            Console.WriteLine();
            Console.WriteLine(text);

            int[] lotto = Aufgabe4(6);
            foreach(int z in lotto)
            {
                Console.Write(z+" ");
            }

            Console.WriteLine();
            int[] lotto2 = Aufgabe5(6, 49 , 1);
            foreach (int z in lotto2)
            {
                Console.Write(z + " ");
            }
        }
    }
}

