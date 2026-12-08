using System.Collections;

namespace PersonList;

internal class PersonList : IList<Person>
{
    private readonly List<Person> _people = new();

    public Person this[int index]
    {
        get => _people[index];
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            ValidateId(value, _people[index]);
            _people[index] = value;
        }
    }

    public int Count => _people.Count;

    public bool IsReadOnly => false;

    public void Add(Person item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ValidateId(item);
        _people.Add(item);
    }

    public void Insert(int index, Person item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ValidateId(item);
        _people.Insert(index, item);
    }

    public void RemoveAt(int index) => _people.RemoveAt(index);

    public bool Remove(Person item) => _people.Remove(item);

    public void Clear() => _people.Clear();

    public bool Contains(Person item) => _people.Contains(item);

    public int IndexOf(Person item) => _people.IndexOf(item);

    public int IndexOf(Person item, int startIndex) => _people.IndexOf(item, startIndex);

    public void CopyTo(Person[] array, int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);
        _people.CopyTo(array, arrayIndex);
    }

    public IEnumerator<Person> GetEnumerator()
    {
        return _people.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    // Throws ArgumentException if person (or any of its descendants) has an Id
    // that already exists anywhere in the list, including children of existing people.
    private void ValidateId(Person person, Person? except = null)
    {
        HashSet<int> ids = new();
        foreach (var item in _people)
        {
            if (item != except) CollectIds(item, ids);
        }

        CollectIds(person, ids);
    }

    // Recursively adds person.Id and its children's Ids to ids; throws on duplicate.
    private static void CollectIds(Person person, HashSet<int> ids)
    {
        if (!ids.Add(person.Id)) { throw new ArgumentException($"Person with ID {person.Id} already exists"); }
        foreach (var child in person.Children)
        {
            CollectIds(child, ids);
        }
    }

    // Saves the whole tree (children too) so LoadFromFile can rebuild it.
    public void SaveToFile(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        using var writer = new BinaryWriter(File.Create(filePath));
        writer.Write(_people.Count);
        foreach (var person in _people)
        {
            WritePerson(writer, person);
        }
    }

    private static void WritePerson(BinaryWriter writer, Person person)
    {
        writer.Write(person.Id);
        writer.Write(person.FirstName);
        writer.Write(person.LastName);
        writer.Write(person.BirthDate.ToBinary());

        writer.Write(person.Children.Count);
        foreach (var child in person.Children)
        {
            WritePerson(writer, child);
        }
    }

    public void LoadFromFile(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        using var reader = new BinaryReader(File.OpenRead(filePath));
        Clear();
        int count = reader.ReadInt32();
        for (int i = 0; i < count; i++) Add(ReadPerson(reader));
    }

    private static Person ReadPerson(BinaryReader reader)
    {
        var id = reader.ReadInt32();
        var firstName = reader.ReadString();
        var lastName = reader.ReadString();
        var birthDate = DateTime.FromBinary(reader.ReadInt64());

        var person = new Person(id, firstName, lastName, birthDate);

        int childrenCount = reader.ReadInt32();
        for (int i = 0; i < childrenCount; i++) person.Children.Add(ReadPerson(reader));

        return person;
    }
}
