namespace Lab2.Task1_FactoryMethod;

public abstract class SubscriptionCreator
{
    public abstract Subscription CreateSubscription(string type);

    protected Subscription CreateBase(string type)
    {
        return type.ToLower() switch
        {
            "domestic" => new DomesticSubscription(),
            "educational" => new EducationalSubscription(),
            "premium" => new PremiumSubscription(),
            _ => throw new ArgumentException($"Невідомий тип підписки: {type}")
        };
    }
}

public class WebSite : SubscriptionCreator
{
    private readonly string _promoCode;

    public WebSite(string promoCode = "")
    {
        _promoCode = promoCode;
    }

    public override Subscription CreateSubscription(string type)
    {
        Console.WriteLine("[WebSite] Оформлення підписки через сайт");
        var sub = CreateBase(type);

        if (!string.IsNullOrWhiteSpace(_promoCode))
        {
            sub.MonthlyFee = Math.Round(sub.MonthlyFee * 0.9m, 2);
            sub.Features.Add($"Промокод {_promoCode} (-10%)");
        }

        sub.Features.Add("Доступ через браузерний плеєр");
        return sub;
    }
}

public class MobileApp : SubscriptionCreator
{
    private readonly string _platform;

    public MobileApp(string platform = "Android")
    {
        _platform = platform;
    }

    public override Subscription CreateSubscription(string type)
    {
        Console.WriteLine($"[MobileApp/{_platform}] Оформлення у додатку");
        var sub = CreateBase(type);

        if (sub.MinPeriodMonths > 1)
        {
            sub.MinPeriodMonths = 1;
            sub.Features.Add("Зменшений мін. період (1 міс.)");
        }

        sub.Features.Add("Push-сповіщення про новинки");
        return sub;
    }
}

public class ManagerCall : SubscriptionCreator
{
    private readonly string _managerName;

    public ManagerCall(string managerName = "Олександр")
    {
        _managerName = managerName;
    }

    public override Subscription CreateSubscription(string type)
    {
        Console.WriteLine($"[ManagerCall] Менеджер {_managerName} оформив заявку по телефону");
        var sub = CreateBase(type);

        if (sub.MinPeriodMonths < 3)
        {
            sub.MinPeriodMonths = 3;
        }

        sub.Features.Add($"Персональний менеджер ({_managerName})");
        sub.Features.Add("Пріоритетна підтримка");
        return sub;
    }
}
