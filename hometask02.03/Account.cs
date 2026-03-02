public class Account
{
    public double Balance {get; set;}
    public string Name {get; set;}

    public Account (string name ,double balance)
    {
         Name = name;
        Balance = balance;
       
    }

    public void Deposit (double amount)
    {
        Balance += amount;
    }

    public void Withdraw(double amount)
    {
        Balance -= amount;
    }

    public void PrintBalance()
    {
        System.Console.WriteLine(Balance);
    }

    public override string ToString()
    {
        return $"{Name} {Balance}";
    }

   
}