namespace Lab2.Task2_AbstractFactory;

public interface ILaptop
{
    string Brand { get; }
    string Model { get; }
    string GetSpecs();
}

public interface INetbook
{
    string Brand { get; }
    string Model { get; }
    string GetSpecs();
}

public interface IEBook
{
    string Brand { get; }
    string Model { get; }
    string GetSpecs();
}

public interface ISmartphone
{
    string Brand { get; }
    string Model { get; }
    string GetSpecs();
}

// IProne
public class IProneLaptop : ILaptop
{
    public string Brand => "IProne";
    public string Model => "Book Pro 14";
    public string GetSpecs() => $"{Brand} {Model} (14\" Retina, 16GB RAM, 512GB SSD)";
}

public class IProneNetbook : INetbook
{
    public string Brand => "IProne";
    public string Model => "Air Mini";
    public string GetSpecs() => $"{Brand} {Model} (11.6\", 8GB RAM, 256GB SSD)";
}

public class IProneEBook : IEBook
{
    public string Brand => "IProne";
    public string Model => "Reader";
    public string GetSpecs() => $"{Brand} {Model} (7\" E-Ink, 32GB)";
}

public class IProneSmartphone : ISmartphone
{
    public string Brand => "IProne";
    public string Model => "16 Pro";
    public string GetSpecs() => $"{Brand} {Model} (6.3\" OLED, 256GB)";
}

// Kiaomi
public class KiaomiLaptop : ILaptop
{
    public string Brand => "Kiaomi";
    public string Model => "MiBook 15";
    public string GetSpecs() => $"{Brand} {Model} (15.6\" IPS, 16GB RAM, 512GB SSD)";
}

public class KiaomiNetbook : INetbook
{
    public string Brand => "Kiaomi";
    public string Model => "Lite 12";
    public string GetSpecs() => $"{Brand} {Model} (12\" IPS, 8GB RAM, 128GB SSD)";
}

public class KiaomiEBook : IEBook
{
    public string Brand => "Kiaomi";
    public string Model => "InkPad";
    public string GetSpecs() => $"{Brand} {Model} (6.8\" E-Ink, 16GB)";
}

public class KiaomiSmartphone : ISmartphone
{
    public string Brand => "Kiaomi";
    public string Model => "Redmi Note 14";
    public string GetSpecs() => $"{Brand} {Model} (6.67\" AMOLED, 128GB)";
}

// Balaxy
public class BalaxyLaptop : ILaptop
{
    public string Brand => "Balaxy";
    public string Model => "Book Ultra";
    public string GetSpecs() => $"{Brand} {Model} (16\" AMOLED, 32GB RAM, 1TB SSD)";
}

public class BalaxyNetbook : INetbook
{
    public string Brand => "Balaxy";
    public string Model => "Go 11";
    public string GetSpecs() => $"{Brand} {Model} (11.6\" HD, 8GB RAM, 256GB SSD)";
}

public class BalaxyEBook : IEBook
{
    public string Brand => "Balaxy";
    public string Model => "Paper Tab";
    public string GetSpecs() => $"{Brand} {Model} (7.8\" E-Ink, 32GB)";
}

public class BalaxySmartphone : ISmartphone
{
    public string Brand => "Balaxy";
    public string Model => "S25";
    public string GetSpecs() => $"{Brand} {Model} (6.2\" Dynamic AMOLED, 256GB)";
}
