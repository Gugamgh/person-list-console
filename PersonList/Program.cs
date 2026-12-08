namespace PersonList;

internal class Program
{
    static void Main(string[] args)
    {
        // Miller family: grandfather -> father -> three children
        Person p1 = new Person(1, "Robert", "Miller", new DateTime(1945, 3, 12));
        Person p2 = new Person(2, "James", "Miller", new DateTime(1972, 7, 4));
        Person p3 = new Person(3, "Emily", "Miller", new DateTime(2001, 1, 23));
        Person p4 = new Person(4, "Daniel", "Miller", new DateTime(2003, 9, 8));
        Person p5 = new Person(5, "Sophie", "Miller", new DateTime(2006, 5, 17));

        // Carter family: four generations
        Person p6 = new Person(6, "William", "Carter", new DateTime(1938, 11, 2));
        Person p7 = new Person(7, "Thomas", "Carter", new DateTime(1964, 6, 30));
        Person p8 = new Person(8, "Margaret", "Carter", new DateTime(1967, 2, 14));
        Person p9 = new Person(9, "Thomas Jr.", "Carter", new DateTime(1990, 8, 21));
        Person p10 = new Person(10, "Lily", "Carter", new DateTime(2018, 4, 9));

        p1.Children.Add(p2);
        p2.Children.Add(p3);
        p2.Children.Add(p4);
        p2.Children.Add(p5);

        p6.Children.Add(p7);
        p6.Children.Add(p8);
        p7.Children.Add(p9);
        p9.Children.Add(p10);

        PersonList personList = new PersonList();
        personList.Add(p1);
        personList.Add(p6);

        // PrintPerson(personList);
        personList.SaveToFile("people.bin");

        Console.WriteLine("Loaded from file:\n");
        PersonList loaded = new PersonList();
        loaded.LoadFromFile("people.bin");
        PrintPerson(loaded);
    }

    // Prints each person, then their children indented one level deeper.
    private static void PrintPerson(IEnumerable<Person> people, int level = 0)
    {
        foreach (var p in people)
        {
            Console.WriteLine($"{GetSpaces(level)}{p}");
            PrintPerson(p.Children, level + 1);
        }
    }

    private static string GetSpaces(int level)
    {
        return new string(' ', level * 2);
    }
}
