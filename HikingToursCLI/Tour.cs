using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


internal class Tour
{
    string nev;
    string hegyseg;
    DateTime datum;
    double tav_km;
    int szint_m;
    int letszam;
    string vezeto;


    public string Nev { get => nev; set => nev = value; }
    public string Hegyseg { get => hegyseg; set => hegyseg = value; }
    public DateTime Datum { get => datum; set => datum = value; }
    public double Tav_km { get => tav_km; set => tav_km = value; }
    public int Szint_m { get => szint_m; set => szint_m = value; }
    public int Letszam { get => letszam; set => letszam = value; }
    public string Vezeto { get => vezeto; set => vezeto = value; }

    public Tour(string sor)
    {
        string[] darabok = sor.Split(',');
        nev = darabok[0];
        hegyseg = darabok[1];
        datum = Convert.ToDateTime(darabok[2]);
        tav_km = Convert.ToDouble(darabok[3], CultureInfo.InvariantCulture);
        szint_m = Convert.ToInt32(darabok[4]);
        letszam = Convert.ToInt32(darabok[5]);
        vezeto = darabok[6];
    }
    public override string ToString()
    {
        return $"{nev},{hegyseg},{datum:yyyy.MM.dd.},{tav_km},{szint_m},{letszam},{vezeto}";
    }

}


