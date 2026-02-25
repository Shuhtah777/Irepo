
public interface IRepo
{
    List<string> GetData();
}

public class InMemoryRepo : IRepo
{
    private readonly List<string> _items;

    public InMemoryRepo(IEnumerable<string>? seed = null)
    {
        _items = seed?.ToList() ?? new List<string> { "item1", "item2", "item3" };
    }

    public List<string> GetData()
    {
        Console.WriteLine("[InMemoryRepo] Повертаю дані з пам'яті");
        return _items;
    }
}


public class FileRepo : IRepo
{
    private readonly string _filePath;

    public FileRepo(string filePath)
    {
        _filePath = filePath;
    }

    public List<string> GetData()
    {
        Console.WriteLine($"[FileRepo] Читаю з файлу: {_filePath}");

        if (!File.Exists(_filePath))
            return new List<string>();

        return File.ReadAllLines(_filePath)
                   .Where(line => !string.IsNullOrWhiteSpace(line))
                   .ToList();
    }
}

public class MockRepo : IRepo
{
    private readonly List<string> _fakeData;
    public int CallCount { get; private set; }

    public MockRepo(params string[] fakeData)
    {
        _fakeData = fakeData.Length > 0
            ? fakeData.ToList()
            : new List<string> { "mock1", "mock2" };
    }

    public List<string> GetData()
    {
        CallCount++;
        Console.WriteLine($"[MockRepo] Виклик #{CallCount} — повертаю тестові дані");
        return _fakeData;
    }
}


public class Service
{
    private readonly IRepo _repo; 

    public Service(IRepo repo)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
    }

    public string Execute()
    {
        var data = _repo.GetData();
        return $"Processed {data.Count} items";
    }
}


class Program
{

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine(" Варіант 1: InMemoryRepo ");
        var svc1 = new Service(new InMemoryRepo());
        Console.WriteLine(svc1.Execute()); // Processed 3 items

        Console.WriteLine("\n Варіант 2: FileRepo ");
        File.WriteAllLines("data.txt", new[] { "fileItem1", "fileItem2" });
        var svc2 = new Service(new FileRepo("data.txt"));
        Console.WriteLine(svc2.Execute()); // Processed 2 items

        Console.WriteLine("\n Варіант 3: MockRepo (для тестів) ");
        var mock = new MockRepo("a", "b", "c", "d");
        var svc3 = new Service(mock);
        Console.WriteLine(svc3.Execute()); // Processed 4 items
        Console.WriteLine($"MockRepo викликано разів: {mock.CallCount}");

        Console.WriteLine("\n Варіант 4: InMemoryRepo з власними даними ");
        var svc4 = new Service(new InMemoryRepo(new[] { "x", "y" }));
        Console.WriteLine(svc4.Execute()); // Processed 2 items
    }
}