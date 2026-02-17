using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kalapacsvetess
{
    internal class Sportolo
    {
        int helyezes;
        double eredmeny;
        string sportoloneve;
        string orszagkod;
        string helyszin;
        DateTime datum;

        public int Helyezes { get => helyezes; set => helyezes = value; }
        public double Eredmeny { get => eredmeny; set => eredmeny = value; }
        public string Sportoloneve { get => sportoloneve; set => sportoloneve = value; }
        public string Orszagkod { get => orszagkod; set => orszagkod = value; }
        public string Helyszin { get => helyszin; set => helyszin = value; }
        public DateTime Datum { get => datum; set => datum = value; }

        public Sportolo(string sor)
        {
            string[] adatok = sor.Split(';');
            helyezes = int.Parse(adatok[0]);
            eredmeny = double.Parse(adatok[1]);
            sportoloneve = adatok[2];
            orszagkod = adatok[3];
            helyszin = adatok[4];
            datum = DateTime.Parse(adatok[5]);
        }
    }
}
