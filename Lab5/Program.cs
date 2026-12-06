namespace Lab5;

class Program
{
    static void Main(string[] args)
    {
        int[] zlotoWTurach = { 34, 12, 78, 5, 91, 23, 45, 67, 10, 56 };

        WypiszNaglowek("Raport zadania 1:");
        WypiszDane(zlotoWTurach);
        Console.WriteLine($"Suma: {ObliczSume(zlotoWTurach)}");
        Console.WriteLine($"Średnia: {ObliczSrednia(zlotoWTurach)}");
        Console.WriteLine($"Średnia: {ZnajdzMaksimum(zlotoWTurach)}");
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

    static int ObliczSume(int[] dane)
    {
        int suma = 0;
        foreach (int zloto in dane)
        {
            suma += zloto;
        }
        return suma;
    }

    static double ObliczSrednia(int[] dane)
    {
        double srednia = (double)ObliczSume(dane) / dane.Length;
        return srednia;
    }

    static int ZnajdzMaksimum(int[] dane)
    {
        int max = 0;
        for (int i = 0; i < dane.Length; i++)
        {
            if (dane[i] > max)
            {
                max = dane[i];
            }
        }
        return max;
    }

}
