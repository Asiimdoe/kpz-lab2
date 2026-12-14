using System.Text;
using Lab2.Task1_FactoryMethod;
using Lab2.Task2_AbstractFactory;

Console.OutputEncoding = Encoding.UTF8;

RunTask1();
RunTask2();

static void RunTask1()
{
    Console.WriteLine("--- Завдання 1 (Фабричний метод) ---");

    SubscriptionCreator web = new WebSite("PROMO10");
    SubscriptionCreator mobile = new MobileApp("iOS");
    SubscriptionCreator manager = new ManagerCall("Ірина");

    var sub1 = web.CreateSubscription("domestic");
    sub1.PrintInfo();

    var sub2 = mobile.CreateSubscription("educational");
    sub2.PrintInfo();

    var sub3 = manager.CreateSubscription("premium");
    sub3.PrintInfo();

    Console.WriteLine();
}
static void RunTask2()
{
    Console.WriteLine("--- Завдання 2 (Абстрактна фабрика) ---");

    IDeviceFactory[] factories =
    {
        new IProneFactory(),
        new KiaomiFactory(),
        new BalaxyFactory()
    };

    foreach (var factory in factories)
    {
        Console.WriteLine($"Фабрика бренду {factory.BrandName}:");
        Console.WriteLine($"  Laptop: {factory.CreateLaptop().GetSpecs()}");
        Console.WriteLine($"  Netbook: {factory.CreateNetbook().GetSpecs()}");
        Console.WriteLine($"  EBook: {factory.CreateEBook().GetSpecs()}");
        Console.WriteLine($"  Smartphone: {factory.CreateSmartphone().GetSpecs()}");
    }

    Console.WriteLine();
}