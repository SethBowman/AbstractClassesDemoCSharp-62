namespace AbstractClassesDemoCSharp_62;

public abstract class Animal
{
    public int Age { get; set; }
    public string Diet { get; set; }
    
    //abstract method (stubbed out method)
    public abstract void Move();
    
    //virtual method (non stubbed out method)
    public virtual void Eat()
    {
        Console.WriteLine("Animal is eating!");
    }
}