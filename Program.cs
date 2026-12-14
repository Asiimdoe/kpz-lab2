using System.Text;
using Lab2.Task1_FactoryMethod;
using Lab2.Task2_AbstractFactory;
using Lab2.Task3_Singleton;
using Lab2.Task4_Prototype;
using Lab2.Task5_Builder;

Console.OutputEncoding = Encoding.UTF8;

RunTask1();
RunTask2();
RunTask3();
RunTask4();
RunTask5();

static void RunTask1()
{
    Console.WriteLine("--- Завдання 1 (Фабричний метод) ---");

    SubscriptionCreator web = new WebSite("PROMO10");
    SubscriptionCreator mobile = new MobileApp("iOS");
    SubscriptionCreator manager = new ManagerCall("Максим");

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

static void RunTask3()
{
    Console.WriteLine("--- Завдання 3 (Singleton) ---");

    int threadsCount = 8;
    var instances = new Authenticator[threadsCount];

    Parallel.For(0, threadsCount, i =>
    {
        instances[i] = Authenticator.GetInstance();
    });

    bool allSame = instances.All(x => ReferenceEquals(x, instances[0]));

    Console.WriteLine($"Запущено потоків: {threadsCount}");
    Console.WriteLine($"Кількість створених екземплярів: {Authenticator.CreatedCount}");
    Console.WriteLine($"InstanceId: {instances[0].InstanceId}");
    Console.WriteLine($"Всі посилання однакові: {allSame}");
    Console.WriteLine($"Тест входу (admin): {instances[0].Authenticate("admin", "secret123")}");
    Console.WriteLine();
}

static void RunTask4()
{
    Console.WriteLine("--- Завдання 4 (Prototype) ---");

    var grandParent = new Virus(1.5, 10, "Alpha-0", "Coronavirus");

    var parent1 = new Virus(1.1, 5, "Beta-1", "Coronavirus");
    var parent2 = new Virus(1.2, 4, "Beta-2", "Coronavirus");

    var child1 = new Virus(0.6, 1, "Gamma-1", "Coronavirus");
    var child2 = new Virus(0.5, 1, "Gamma-2", "Coronavirus");
    var child3 = new Virus(0.7, 2, "Gamma-3", "Coronavirus");

    parent1.Children.Add(child1);
    parent1.Children.Add(child2);
    parent2.Children.Add(child3);

    grandParent.Children.Add(parent1);
    grandParent.Children.Add(parent2);

    Console.WriteLine("Оригінальне сімейство вірусів:");
    grandParent.PrintTree();

    var clonedFamily = grandParent.Clone();

    // міняємо дані у клоні, щоб перевірити глибоке копіювання
    clonedFamily.Name = "Alpha-0 (Clone)";
    clonedFamily.Children[0].Name = "Beta-1-Mutated";
    clonedFamily.Children[0].Children[0].Weight = 9.9;
    clonedFamily.Children[1].Children.Add(new Virus(0.4, 0, "Delta-New", "Mutant"));

    Console.WriteLine("\nКлоноване сімейство після змін:");
    clonedFamily.PrintTree();

    Console.WriteLine("\nОригінал після змін у клоні:");
    grandParent.PrintTree();

    Console.WriteLine($"\nRoot ReferenceEquals: {ReferenceEquals(grandParent, clonedFamily)}");
    Console.WriteLine($"Child[0] ReferenceEquals: {ReferenceEquals(grandParent.Children[0], clonedFamily.Children[0])}");
    Console.WriteLine($"Grandchild ReferenceEquals: {ReferenceEquals(grandParent.Children[0].Children[0], clonedFamily.Children[0].Children[0])}");
    Console.WriteLine();
}

static void RunTask5()
{
    Console.WriteLine("--- Завдання 5 (Builder) ---");

    var director = new CharacterDirector();
    var heroBuilder = new HeroBuilder();
    var enemyBuilder = new EnemyBuilder();

    var hero = director.CreateDreamHero(heroBuilder);
    var enemy = director.CreateArchEnemy(enemyBuilder);

    hero.PrintInfo();
    Console.WriteLine();
    enemy.PrintInfo();
    Console.WriteLine();
}
