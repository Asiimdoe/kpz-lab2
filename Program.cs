using System.Text;
using Lab2.Task1_FactoryMethod;

Console.OutputEncoding = Encoding.UTF8;

RunTask1();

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