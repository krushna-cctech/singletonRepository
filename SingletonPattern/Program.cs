using System;

public sealed class DatabaseManager
{
    // Single instance
    private static DatabaseManager instance = null;

    // Lock object for thread safety
    private static readonly object lockObject = new object();

    // Private constructor
    private DatabaseManager()
    {
        Console.WriteLine("Database Manager Created");
    }

    // Public method to get the instance
    public static DatabaseManager GetInstance()
    {
        lock (lockObject)
        {
            if (instance == null)
            {
                instance = new DatabaseManager();
            }
        }

        return instance;
    }

    public void Connect()
    {
        Console.WriteLine("Database Connected");
    }

    public void ExecuteQuery(string query)
    {
        Console.WriteLine($"Executing Query: {query}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        DatabaseManager db1 = DatabaseManager.GetInstance();
        db1.Connect();
        db1.ExecuteQuery("SELECT * FROM Users");

        DatabaseManager db2 = DatabaseManager.GetInstance();
        db2.ExecuteQuery("SELECT * FROM Products");

        if (db1 == db2)
        {
            Console.WriteLine("Both objects point to the same instance.");
        }
        else
        {
            Console.WriteLine("Different instances created.");
        }
    }
}