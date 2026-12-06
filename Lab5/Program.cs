namespace Lab5;

class Program
{
    static void Main(string[] args)
    {
        int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };

        WypiszNaglowek("Raport zadania 1:");
        WypiszDane(zlotoWTurach);
    }
    static void WypiszNaglowek(string tekst) 
    {
        Console.WriteLine(tekst);
    }
    static void WypiszDane(int[] dane)
    {
        foreach (int element in dane)
        {
            Console.Write(element + " ");
        }
        Console.WriteLine();
    }
}
