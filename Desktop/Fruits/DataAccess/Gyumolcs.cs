using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace DataAccess
{
    public class Gyumolcs
    {
        public int gyumolcsid { get; set; }
        public string Nev { get; set; }
        public string Megjegyzes { get; set; }
        [JsonPropertyName("nev_eng")]
        public string NevEng { get; set; }
        [JsonPropertyName("alt_szoveg")]
        public string AltSzoveg { get; set; }
        public string Src { get; set; }
        public List<Erkezes> Erkezesek { get; set; }
        public int OsszMennyiseg
        {
            get
            {
                return Erkezesek.Sum(e => e.Mennyiseg);
            }
        }

        public int OsszErtek
        {
            get
            {
                return (int)Erkezesek.Sum(e => e.OsszAr);
            }
        }

        public double MaxEgysegar
        {
            get
            {
                return Erkezesek.Max(e => e.Egysegar);
            }
        }

        public Gyumolcs()
        {
            this.Erkezesek = new List<Erkezes>();
        }

        public Gyumolcs(int _gyumolcsId, string _name, string _megjegyzes, string _nevEng, string _altSzoveg, string _src)
        {
            this.gyumolcsid = _gyumolcsId;
            this.Nev = _name;
            this.Megjegyzes = _megjegyzes;
            this.AltSzoveg = _altSzoveg;
            this.Src = _src;
            this.NevEng = _nevEng;
            this.Erkezesek = new List<Erkezes>();
        }

        public override string ToString()
        {
            return Nev;
        }

    }
}
