public class Counter
{
    private int Value ;
    public Counter (int value)
    {
        Value = value;
    }

    public void Decrement()
    {
        if(Value >0)
        
        Value -- ;
    }

    public void Reset()
    {
        Value = 0;
    }

    public void PrintValue()
    {
        System.Console.WriteLine(Value);
    }
    
}