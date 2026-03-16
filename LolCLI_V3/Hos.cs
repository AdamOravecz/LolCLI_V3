namespace LolCLI_V3;
using System.Globalization;

public class Hos
{
    public string Name { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public double HP { get; set; }
    public double Movespeed { get; set; }
    public double Armor { get; set; }

    public Hos(string adatok)
    {
        string[] sor = adatok.Split(';');
        CultureInfo hu = new CultureInfo("hu-HU");
        
        Name = sor[0];
        Title = sor[1];
        Category = sor[2];
        HP = double.Parse(sor[3], hu);
        Movespeed = double.Parse(sor[4], hu);
        Armor = double.Parse(sor[5], hu);
    }

    public double ArmorLevel(int level)
    {
        if (1 <= level && level <= 18)
        {
            if (Category == "Fighter")
            {
                return Armor + (20 * level);
            }

            if (Category == "Mage")
            {
                return Armor + (15 * level);
            }

            if (Category == "Assassin")
            {
                return Armor + (18 * level);
            }

            if (Category == "Tank")
            {
                return Armor + (40 * level);
            }

            if (Category == "Marksman")
            {
                return Armor + (10 * level);
            }

            if (Category == "Support")
            {
                return Armor + (30 * level);
            }
            else
            {
                return -1;
            }
            
        }
        else
        {
            return -1;   
        }
    }
}