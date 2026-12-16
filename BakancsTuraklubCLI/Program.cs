List<Tour> Tour = [];

const string FilePath = "..\\..\\..\\data\\tours.csv";


using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    Tour.Add(new(sr.ReadLine()!));
}

//1
Console.WriteLine($"\n\t1. feladat: Túrá száma: \n\t{Tour.Count}");

//2
var headcount = Tour.Sum(t => t.HeadCount);
Console.WriteLine($"\n\t2. feladat:Összes résztvevő: \n\t{headcount} ");

//3
var longesthike = Tour.MaxBy(t => t.Length_km);
Console.WriteLine($"\n\t3. feladat: A leghosszabb túra: \n\t{longesthike}");

//4

var avaragehikelength = Tour.Average(t => t.Length_km);
Console.WriteLine($"\n\t4. feladat: Az átlagos táv: \n\t{avaragehikelength}");

//5
bool morethan30 = Tour.Any(t => t.HeadCount <= 30);
if (morethan30)
{
    Console.WriteLine($"\n\t5. feladat: Volt olyan túra. Létszáma: \n\t{morethan30}");
}
else
{
    Console.WriteLine($"\n\t5. feladat: Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}

//6
var atmost10kmhike = Tour.Where(t => t.Length_km <= 10).OrderBy(t => t.Length_km);
Console.WriteLine($"\n\t6. feladat: A legfeljebb 10 km-es túrák: \n\t{atmost10kmhike}");

//7
var tourspermountain = Tour.GroupBy(t => t.Mountain).OrderByDescending(t => t.Count(t => t.Name)); //Ezt itt nem értem Tanár Úr, hogy miért szeretné a nevet boolean-re konvertálni
Console.WriteLine($"\n\t7. feladat: Hegységenként a túrák száma: \n\t{tourspermountain}");

//8


Console.WriteLine($"\n\t8. feladat:");


Console.WriteLine($"\n\t8. feladat:");

