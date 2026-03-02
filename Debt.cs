public class Debt
{
    public double Balance {get; set;}
    public double InterestRate {get; set;}
    

    public Debt(double balance , double interestRate )
    {
        Balance = balance;
        InterestRate = interestRate;
       
    }
    public void PrintBalance()
    {
        System.Console.WriteLine(Balance);
    }
    public void WaitOneYear()
    {
        Balance = Balance *(1 + InterestRate);
    }
}