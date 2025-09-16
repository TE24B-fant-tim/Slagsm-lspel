// Random gen = new(6);
Console.WriteLine("Utse ditt namn");

string q1 = Console.ReadLine();
// Player
int e = 75;
// Brute
int u = 75;




while (u > 0 && e > 0)
{
    Console.WriteLine($"-----=====Welcome to a battle of {q1} vs Goblin Brute=====-----");
    Console.WriteLine($"{q1} Health:{u} Goblin Brute Health:{e}");
    int p = Random.Shared.Next(21);
    int a = Random.Shared.Next(21);
    e = e - p;
    u = u - a;
    Console.WriteLine($"{q1} hits for {p} damage.");
    Console.WriteLine($"Brute hits for {a} damage!");
    Console.ReadLine();
    Console.Clear();
}
if (e < -1)
{
    e = 0;
}
if (u < -1)
{
    u = 0;
}
if (0 == u)
{
    Console.WriteLine("Goblin Brute vann");
    Console.WriteLine("Deffeat");
    Console.ReadLine();
}
if (0 == e)
{
    Console.WriteLine($"Grattis {q1}. Du vann");
    Console.WriteLine("Victory!");
    Console.ReadLine();
}


Console.ReadLine();
