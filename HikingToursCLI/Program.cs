using System.Text.RegularExpressions;

const string FilePath = "..\\..\\..\\data\\tours.csv";
// 0.
List<Tour> tours = [];
using StreamReader reader = new(FilePath);
_ = reader.ReadLine();
while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()!));

//1.
Console.WriteLine($"1. feladat: Turák száma: {tours.Count} db");


//2.
Console.WriteLine($"2. feladat: Résztvevők száma: {tours.Sum(t => t.Letszam)} Fő");

//3.
Console.WriteLine($"3. feladat: Leghosszabb túra:\t\n " +
    $"{tours.First(t => t.Tav_km == tours.Max(a => a.Tav_km)).Nev} (Börzsöny)," +
    $"{tours.First(t => t.Tav_km == tours.Max(a => a.Tav_km)).Datum:yyyy.MM.dd}," +
    $"{tours.Max(t => t.Tav_km):F2} km,{tours.First(t => t.Tav_km == tours.Max(a => a.Tav_km)).Szint_m}" +
    $" m szint,{tours.First(t => t.Tav_km == tours.Max(a => a.Tav_km)).Letszam}" +
    $" fő, Túravezető: {tours.First(t => t.Tav_km == tours.Max(a => a.Tav_km)).Vezeto}");

//4.
double atlagTav = tours.Average(t => t.Tav_km);
Console.WriteLine($"4. feladat: Átlagos túra hossz: {Math.Round(atlagTav, 2)} km");

//5.
var volteHarmincnalTobb = tours.Where(t => t.Letszam > 30).ToList();
if (volteHarmincnalTobb.Count == 0)
{
    Console.WriteLine("5. feladat: Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
else
{
    Console.WriteLine("5. feladat: Igen volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
//6
//var LegfeljebbTizKm = tours
//    .GroupBy(t => t.Tav_km)
//    .OrderByDescending(g => g.Where(a => a.Szint_m < 10));
//foreach (var item in LegfeljebbTizKm)
//{
//    Console.WriteLine($"{item.Key}");
//}


//6
//int db = 0;
//for (int i = 0; i < tours.Count; i++)
//{
//    if (tours[i].Szint_m > 10)
//    {
//        db++;
//    }
//}
//Console.WriteLine($"6. feladat: Legfeljebb 10 méteres túrák {db} db");

