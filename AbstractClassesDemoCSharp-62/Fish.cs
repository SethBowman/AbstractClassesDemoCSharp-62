namespace AbstractClassesDemoCSharp_62;

public class Fish : Animal
{
    public string ScaleColor { get; set; }
    
    public override void Move()
    {
        Console.WriteLine("Fish is swimming!");
    }

    public override void Eat()
    {
        Console.WriteLine("Fish is eating!");
    }
}