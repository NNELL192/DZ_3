using System;
using System.Collections.Generic;

public sealed class CacheService
{
    private static CacheService _instance;
    private static readonly object _lock = new object();

    private readonly Dictionary<string, object> _cache = new Dictionary<string, object>();

    private CacheService()
    {
        Console.WriteLine("(Экземпляр CacheService создан)");
    }

    public static CacheService Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new CacheService();
                    }
                }
            }
            return _instance;
        }
    }

    public void Add(string key, object value)
    {
        _cache[key] = value;
        Console.WriteLine($"Данные '{key}' добавлены.");
    }

    public object Get(string key)
    {
        return _cache.TryGetValue(key, out var value) ? value : null;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Демонстрация работы глобального кэша (Singleton) ---");
        Console.WriteLine();

        CacheService cache1 = CacheService.Instance;
        CacheService cache2 = CacheService.Instance;

        Console.WriteLine();
        Console.WriteLine("Добавляем данные в кэш через первую ссылку...");
        cache1.Add("ConnectionString", "Server=.;Database=CacheDB;");
        cache1.Add("ApiKey", "XYZ12345ABC");
        Console.WriteLine();

        Console.WriteLine("Получаем данные из кэша через ВТОРУЮ ссылку...");
        Console.WriteLine($"Значение по ключу 'ConnectionString': {cache2.Get("ConnectionString")}");
        Console.WriteLine($"Значение по ключу 'ApiKey': {cache2.Get("ApiKey")}");
        Console.WriteLine();

        Console.WriteLine("Проверяем, что обе переменные ссылаются на один объект...");
        Console.WriteLine($"Результат: {object.ReferenceEquals(cache1, cache2)}");
    }
}