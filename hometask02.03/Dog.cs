public class Dog
{
    private string Name  ="";
    private string Breed  ="";
    private int Age ;

    public Dog (string name , string breed , int age)
    {
        Name = name;
        Breed = breed;
        Age =age;
    }

    public override string ToString()
    {
        return $"{Name} {Breed} {Age}";
    }

}