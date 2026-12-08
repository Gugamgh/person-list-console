namespace PersonList;

internal class Person
{
    public Person(int id, string firstName, string lastName, DateTime birthDate = new())
    {
        Id = id;
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        BirthDate = birthDate;
    }
    public int Id { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public DateTime BirthDate { get; }
    
   /* 
    * TODO: Prevent bypassing PersonList Id validation via Children.Add
    * Problem: after a person is added to a PersonList, p.Children.Add(...)
    * can insert a duplicate Id because no validation runs.
    */
    public ICollection<Person> Children { get; } = new List<Person>();

    public override string ToString()
    {
        return $"{Id}: {FirstName} {LastName}, born on {BirthDate.ToShortDateString()}";
    }
}
