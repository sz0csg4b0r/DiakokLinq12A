using DiakokLinq12A.Model;
using FileIO2627;
using System.Net.WebSockets;
using System.Runtime.Serialization;

namespace DiakokLinq12A
{
    internal class Program
    {

        //public static List<string[]> adatok = new List<string[]>();
        public static List<Diakok> diakok = new List<Diakok>();

        static void Main(string[] args)
        {
            //Adatbetoltes();
            //ObjFactory(adatok);
            AdatFeltoltes_Linq();
            Feladat01_A(diakok);
            //Elvalaszto();
            Feladat01_B(diakok);
            Feladat02_A(diakok);
            Feladat02_B(diakok);
            Feladat03_A(diakok);
            Feladat03_B(diakok);
            Feladat04_A(diakok);
            Feladat04_B(diakok);
            Feladat05_A(diakok);


        }

        private static void Feladat05_A(List<Diakok> diakok)
        {
            bool vanE5 = false;
            foreach (Diakok diak in diakok) {
                if (diak.Atlag == 5)
                {
                    vanE5 = true;
                    break;
                }
            }
            Console.WriteLine(vanE5 ? "Van ötös diák" : "Nincs ötös diák");

            bool vanEU14 = false;
            foreach (Diakok diak in diakok)
            {
                if (diak.Eletkor < 14)
                {
                    vanEU14 |= true;
                    break;
                }
            }
            Console.WriteLine(vanE5 ? "Van ötös diák" : "Nincs ötös diák");



        }

        private static void Feladat04_B(List<Diakok> diakok)
        {
            var darab = diakok.Count(d => d.Atlag >= 4.0);
            Console.WriteLine($"{darab} diák átlag legalább 4.0");
        }

        private static void Feladat04_A(List<Diakok> diakok)
        {
            int gyerekDb = 0;
            foreach (var item in diakok)
            {
                if (item.Atlag >= 4)
                {
                    gyerekDb++;
                }
            }
            Console.WriteLine($"{gyerekDb} diák átlag legalább 4.0");
            Elvalaszto();
        }

        private static void Feladat03_B(List<Diakok> diakok)
        {
            var tizbee = diakok
                .Where(d => d.Osztaly == "10.B")
                .OrderByDescending(d => d.Atlag).ToList();
            foreach (var t in tizbee)
            {
                Console.WriteLine(t);
            }
            Elvalaszto();
        }

        private static void Feladat03_A(List<Diakok> diakok)
        {
            List<Diakok> tizbeee = new List<Diakok>();
            foreach (Diakok d in diakok)
            {
                if (d.Osztaly == "10.B")
                {
                    tizbeee.Add(d);
                }
            }

            for (int i = 0; i < tizbeee.Count; i++)
            {
                for (int j = 0; j < tizbeee.Count - 1 - i; j++)
                {
                    if (tizbeee[j].Atlag > tizbeee[j + 1].Atlag)
                    {
                        Diakok tmp = tizbeee[j];
                        tizbeee[j] = tizbeee[j + 1];
                        tizbeee[j + 1] = tmp;
                    }
                }
            }

            foreach (Diakok d in tizbeee)
            {
                Console.WriteLine($"{d.Nev} - {d.Atlag}");
            }
            Elvalaszto();
        }

        private static void Feladat02_B(List<Diakok> diakok)
        {
            var utonevek = diakok
                .Select(d => d.Nev.Split(' ')[1]);
            Console.WriteLine(string.Join(", ", utonevek));
            Elvalaszto();

        }

        private static void Feladat02_A(List<Diakok> diakok)
        {
            foreach (Diakok d in diakok)
            {
                string[] nevek = d.Nev.Split(' ');
                Console.Write($"{nevek[1]}, ");
            }
            Console.WriteLine();
            Elvalaszto();
        }

        private static void Feladat01_B(List<Diakok> diakok)
        {
            List<Diakok> harmasalatt = diakok
                .Where(d => d.Atlag < 3.0)
                .ToList();

            foreach (Diakok d in harmasalatt)
            {
                Console.WriteLine($"{d.Nev} {d.Atlag}");
            }
            Elvalaszto();
        }

        private static void Elvalaszto()
        {
            Console.WriteLine("==========================");
        }

        private static void Feladat01_A(List<Diakok> diakok)
        {
            Console.WriteLine($"1. feladat - régi metódus");
            foreach (Diakok diak in diakok)
            {
                if (diak.Atlag < 3.0)
                {
                    Console.WriteLine($"{diak.Nev} {diak.Atlag}");
                }
            }
            Elvalaszto();
        }

        private static void AdatFeltoltes_Linq()
        {
            diakok = ReadFromFile.FileRead(@"D:\szocsgabor\aszaf12A\DiakokLinq12A\DiakokLinq12A\Data\diakok.csv", 4, ';', 1)
                .Select(d => new Diakok(d[0], Convert.ToInt32(d[1]), d[2], Convert.ToDouble(d[3])))
                .ToList();
        }

        private static void ObjFactory(List<string[]> adatok)
        {
            foreach (string[] s in adatok)
            {

                //Diakok segObj = new Diakok();   // segédobj - üres konstr. //v1

                //// segObj tulajdonságai itt kapnak értéket. // v1
                //segObj.Nev = s[0];
                //segObj.Eletkor = Convert.ToInt32(s[1]);
                //segObj.Osztaly = s[2];
                //segObj.Atlag = Convert.ToDouble(s[3]);

                //Diakok segObj2 = new Diakok(s[0], Convert.ToInt32(s[1]), s[2], Convert.ToDouble(s[3]));   //v2

                //// hozzáadjuk a listához az 1 db objekt-t
                //diakok.Add(segObj);  //v1
                //diakok.Add(segObj2); // v2

                diakok.Add(new Diakok(s[0], Convert.ToInt32(s[1]), s[2], Convert.ToDouble(s[3])));

            }

        }

        private static void Adatbetoltes()
        {
            //adatok = ReadFromFile.FileRead(@"D:\szocsgabor\aszaf12A\DiakokLinq12A\DiakokLinq12A\Data\diakok.csv", 4, ';', 1);
        }
    }
}
