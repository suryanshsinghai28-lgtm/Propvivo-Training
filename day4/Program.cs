using System.Runtime.CompilerServices;
class Activity
{
    static void Main()
    {
        Character p1 = new Warrior();
        Character p2 = new Mage();
        Mage p3 = new Mage();
        p1.attack();
        p2.attack();
        p3.Fly();
    }
}
interface Ifflyable { void Fly(); }
class Character
{

    public virtual void attack()
    {
        Console.WriteLine("the character attacks");

    }

}
class Warrior : Character
{
    public override void attack() { Console.WriteLine("warrior attacks"); }
}
class Mage : Character, Ifflyable
{
    public void Fly() { Console.WriteLine("mage flies"); }
    public override void attack() { Console.WriteLine("mage attacks"); }
//}
//int [] marks = new int[4];
//int [] marks = new int[60,70,80,90];
//string[] days = { "mon", "tue" };
//foreach(string s in days)
//{
//    Console.WriteLine(s);
//}
//int[] prices = { 450, 120, 890, 300 };
////prices.Sort();
//Array.Reverse(prices);
//foreach(int price  in prices)
//{
//    Console.WriteLine(price);
//}
//var cities = new List<string> { "Jaipur", "delhi", "mumbai" };
//Console.WriteLine(cities.Count);
//cities.Add("Surat");
//cities.Remove("delhi");
//foreach (string c in cities)
//{
//    Console.WriteLine(c);
//}
//var studentScores = new Dictionary<string, int>
//{
//    { "Aarav",84},
//    { "priya", 94 },
//    {"Aarav",84
//    }
//};
//foreach(var entry  in studentScores)
//{
//    Console.WriteLine($"{entry.Key}:{entry.Value}");
//}