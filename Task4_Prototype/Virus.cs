namespace Lab2.Task4_Prototype;

public interface IVirusPrototype
{
    Virus Clone();
}

public class Virus : IVirusPrototype
{
    public double Weight { get; set; }
    public int Age { get; set; }
    public string Name { get; set; }
    public string Species { get; set; }
    public List<Virus> Children { get; set; } = new();

    public Virus(double weight, int age, string name, string species)
    {
        Weight = weight;
        Age = age;
        Name = name;
        Species = species;
    }

    public Virus Clone()
    {
        var copy = new Virus(Weight, Age, Name, Species);
        foreach (var child in Children)
        {
            copy.Children.Add(child.Clone());
        }
        return copy;
    }

    public void PrintTree(int level = 0)
    {
        string prefix = new string(' ', level * 2) + (level > 0 ? "- " : "");
        Console.WriteLine($"{prefix}{Name} ({Species}), вага: {Weight}, вік: {Age}, дітей: {Children.Count}");
        foreach (var child in Children)
        {
            child.PrintTree(level + 1);
        }
    }
}
