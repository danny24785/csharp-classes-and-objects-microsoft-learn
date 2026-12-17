using Classes;

Person firstPerson = new Person("Ada");
Person secondPerson = new Person("Grace");

firstPerson.Greet();
secondPerson.Greet();

firstPerson.Name = "Alan";
firstPerson.Greet();
secondPerson.Greet();

var account = new BankAccount("Danny", 5000);
Console.WriteLine($"Account {account.Number} was created for {account.Owner} with {account.Balance} initial balance");
account.MakeWithdrawal(500, DateTime.Now, "Rent Payment");
// Console.WriteLine(account.Balance);
account.MakeDeposit(100, DateTime.Now, "Friend paid me back");
Console.WriteLine(account.GetAccountHistory());
Console.WriteLine($"Current balance: {account.Balance}");

// Test for a negative balance.
try
{
    account.MakeWithdrawal(500, DateTime.Now, "Attempt to overdraw");
}
catch (InvalidOperationException e)
{
    Console.WriteLine("Exception caught trying to overdraw");
    Console.WriteLine(e.ToString());
}

// Test that the initial balances must be positive.
// BankAccount invalidAccount;
// try
// {
//     invalidAccount = new BankAccount("invalid", -55);
// }
// catch (ArgumentOutOfRangeException e)
// {
//     Console.WriteLine("Exception caught creating account with negative balance");
//     Console.WriteLine(e.ToString());
//     return;
// }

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
