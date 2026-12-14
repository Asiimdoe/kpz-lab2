namespace Lab2.Task3_Singleton;

public sealed class Authenticator
{
    private static readonly Lazy<Authenticator> _instance =
        new Lazy<Authenticator>(() => new Authenticator());

    private static int _createdCount = 0;

    public Guid InstanceId { get; }
    public static int CreatedCount => _createdCount;

    private Authenticator()
    {
        Interlocked.Increment(ref _createdCount);
        InstanceId = Guid.NewGuid();
    }

    public static Authenticator GetInstance()
    {
        return _instance.Value;
    }

    public bool Authenticate(string username, string password)
    {
        return !string.IsNullOrWhiteSpace(username) && password == "secret123";
    }
}
