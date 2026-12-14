namespace Lab2.Task1_FactoryMethod;

public abstract class Subscription
{
    public string Name { get; protected set; } = "";
    public decimal MonthlyFee { get; set; }
    public int MinPeriodMonths { get; set; }
    public List<string> Channels { get; protected set; } = new();
    public List<string> Features { get; protected set; } = new();

    public void PrintInfo()
    {
        Console.WriteLine($"Підписка: {Name}");
        Console.WriteLine($"  Місячна плата: {MonthlyFee:F2} грн");
        Console.WriteLine($"  Мінімальний період: {MinPeriodMonths} міс.");
        Console.WriteLine($"  Канали: {string.Join(", ", Channels)}");
        Console.WriteLine($"  Можливості: {string.Join(", ", Features)}");
    }
}

public class DomesticSubscription : Subscription
{
    public DomesticSubscription()
    {
        Name = "Domestic";
        MonthlyFee = 149m;
        MinPeriodMonths = 1;
        Channels = new List<string> { "1+1", "Новий канал", "ICTV", "СТБ", "ТЕТ" };
        Features = new List<string> { "HD якість", "Пауза ефіру" };
    }
}

public class EducationalSubscription : Subscription
{
    public EducationalSubscription()
    {
        Name = "Educational";
        MonthlyFee = 199m;
        MinPeriodMonths = 3;
        Channels = new List<string> { "Discovery", "National Geographic", "History", "Da Vinci" };
        Features = new List<string> { "HD якість", "Архів передач за 7 днів", "Без реклами" };
    }
}

public class PremiumSubscription : Subscription
{
    public PremiumSubscription()
    {
        Name = "Premium";
        MonthlyFee = 349m;
        MinPeriodMonths = 1;
        Channels = new List<string> { "Всі українські канали", "Discovery", "HBO", "Setanta Sports", "Netflix Hub" };
        Features = new List<string> { "4K HDR", "До 5 пристроїв", "Без реклами", "Офлайн завантаження" };
    }
}
