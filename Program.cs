Person firstPerson = new Person("Ada");
Person secondPerson = new Person("Grace");

firstPerson.Greet();
secondPerson.Greet();

firstPerson.Name = "Alan";
firstPerson.Greet();
secondPerson.Greet();

class Person
{
    public string Name { get; set; }

    public Person(string name)
    {
        Name = name;
    }

    public void Greet()
    {
        Console.WriteLine($"Hallo, ik ben {Name}.");
    }
}
