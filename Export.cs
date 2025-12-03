public class Export
{
    
    public class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    static void Main()
    {
        var people = new List<Person>()
        {
            new Person { Name = "Alice", Age = 30 },
            new Person { Name = "Bob", Age = 25 },
            new Person { Name = "Charlie", Age = 35 }
        };

        string filePath = "people.csv";
        WriteCsv(people, filePath);

        Console.WriteLine("CSV file created!");
    }

    static void WriteCsv<T>(List<T> list, string filePath)
    {
        var properties = typeof(T).GetProperties();

        using (var writer = new StreamWriter(filePath))
        {
            // Write header
            writer.WriteLine(string.Join(",", properties.Select(p => p.Name)));

            // Write rows
            foreach (var item in list)
            {
                var values = properties.Select(p => p.GetValue(item, null)?.ToString());
                writer.WriteLine(string.Join(",", values));
            }
        }
    }
}
