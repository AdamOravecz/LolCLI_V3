namespace LolCLI_V3;

class Program
{
    private static List<Hos> hosok = new List<Hos>();
    static void Main(string[] args)
    {
        Beolvas("champions2017_V3.txt");
        Feladat2();
        Feladat3();
        Feladat5();
    }

    public static void Beolvas(string file)
    {
        StreamReader sr = new StreamReader(file);

        sr.ReadLine();

        while (!sr.EndOfStream)
        {
            hosok.Add(new Hos(sr.ReadLine()));
        }
    }

    public static void Feladat2()
    {
        Console.WriteLine($"2. Feladat: Az állományban {hosok.Count()} hős található");
    }

    public static void Feladat3()
    {
        bool isFound = false;
        do
        {
            Console.Write("3. Feladat: Kérem adja meg a hős nevét: ");
            
            string nev = Console.ReadLine();

            for (int i = 0; i < hosok.Count(); i++)
            {
                if (nev == hosok[i].Name)
                {
                    isFound = true;
                    Console.WriteLine($"{hosok[i].Name} adatai: Mozgási sebesség:{hosok[i].Movespeed};  Páncél:{hosok[i].Armor}; Kategória:{hosok[i].Category}");
                }
            }
        } while (!isFound);
    }

    public static void Feladat5()
    {
        Hos maxHos = hosok[0];

        for (int i = 1; i < hosok.Count; i++)
        {
            if (hosok[i].Armor > maxHos.Armor)
            {
                maxHos = hosok[i];
            }
        }

        Console.WriteLine($"5. Feladat: 10. szinten a legnagyobb páncél értékkel rendelkező hős: {maxHos.Name}; Páncél:{maxHos.ArmorLevel(10)}");
    }
}