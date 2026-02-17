using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kalapacsvetess
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Sportolo> sportolok = new List<Sportolo>();
            FileStream fs = new FileStream("kalapacsvetes.txt", FileMode.Open);
            StreamReader sr = new StreamReader(fs, Encoding.UTF8);
            string elso = sr.ReadLine();
            while (!sr.EndOfStream)
            {
                Sportolo s = new Sportolo(sr.ReadLine());
                sportolok.Add(s);
            }
            sr.Close();
            fs.Close();

            Console.WriteLine($"4. feladat: {sportolok.Count} db dobás eredménye található az állományban!");

            double osszeg = 0;
            int db = 0;
            for(int i=0; i<sportolok.Count; i++)
            {
                if (sportolok[i].Orszagkod == "HUN")
                {
                    osszeg += sportolok[i].Eredmeny;
                    db++;
                }
            }
            double atlag = osszeg / db;
            Console.WriteLine($"5. feladat: A magyar sportolók átlagosan {atlag} métert dobnak.");

            Console.WriteLine("6. feladat: Adjon meg egy évszámot:");
            int evszam = Convert.ToInt32(Console.ReadLine());

            int szamlalo = 0;
            for (int i = 0; i < sportolok.Count; i++)
            {
                if (sportolok[i].Datum.Year == evszam)
                {
                    Console.WriteLine(sportolok[i].Sportoloneve);
                    szamlalo++;
                }
            }

            if(szamlalo > 0)
            {
                Console.WriteLine($"\n\t{szamlalo} darab dobás került ebben az évben.\n\t");
            }
            else
            {
                Console.WriteLine("Nem volt dobás ebben az évben");
            }



        }
    }
}
