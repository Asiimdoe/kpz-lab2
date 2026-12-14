namespace Lab2.Task5_Builder;

public class Character
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public int Height { get; set; }
    public string Build { get; set; } = "";
    public string HairColor { get; set; } = "";
    public string EyeColor { get; set; } = "";
    public string Clothing { get; set; } = "";
    public string SpecialAbility { get; set; } = "";
    public List<string> Inventory { get; set; } = new();
    public List<string> GoodDeeds { get; set; } = new();
    public List<string> EvilDeeds { get; set; } = new();

    public void PrintInfo()
    {
        Console.WriteLine($"[{Role}] {Name}");
        Console.WriteLine($"  Зріст: {Height} см, статура: {Build}");
        Console.WriteLine($"  Волосся: {HairColor}, очі: {EyeColor}");
        Console.WriteLine($"  Одяг: {Clothing}");
        if (!string.IsNullOrWhiteSpace(SpecialAbility))
            Console.WriteLine($"  Особлива сила: {SpecialAbility}");
        Console.WriteLine($"  Інвентар: {string.Join(", ", Inventory)}");

        if (GoodDeeds.Count > 0)
            Console.WriteLine($"  Добрі справи: {string.Join("; ", GoodDeeds)}");
        if (EvilDeeds.Count > 0)
            Console.WriteLine($"  Злі справи: {string.Join("; ", EvilDeeds)}");
    }
}
