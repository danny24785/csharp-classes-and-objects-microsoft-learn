using Classes;

var account = new BankAccount("Danny", 10000000);
Console.WriteLine($"Account {account.Number} was created for {account.Owner} with {account.Balance} initial balance");
account.MakeWithdrawal(500, DateTime.Now, "Rent Payment");
Console.WriteLine(account.Balance);
account.MakeDeposit(100, DateTime.Now, "Friend paid me back");
Console.WriteLine(account.Balance);
