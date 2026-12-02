// a) Ededin 3-e bolunub-bolunmediyi
Console.Write("Bir eded daxil edin: ");
int x = int.Parse(Console.ReadLine());

if (x % 3 == 0)
{
    Console.WriteLine("bolunur.");
}
else
{
    Console.WriteLine("bolunmur.");
}
// b) Ededin 10-dan boyuk ve 15-den kicik olub-olmadigi
Console.Write("Bir eded daxil edin: ");
int y = int.Parse(Console.ReadLine());

if (y > 10 && y < 15)
{
    Console.WriteLine("Eded 10 ile  ve 15 arasindadir.");
}
else
{
    Console.WriteLine("Eded 10 ile  ve 15 arasinda deyil .");
}
// c) n ededinin 3-e ve 7-e bolunub-bolunmediyi
Console.Write("Bir eded daxil edin: ");
int n = int.Parse(Console.ReadLine());
if (n % 3 == 0 && n % 7 == 0)
{
    Console.WriteLine("Eded 3-e ve de 7-e bolunur.");
}
else
{
    Console.WriteLine("Eded  3-e ve  7-e bolunmur.");
}