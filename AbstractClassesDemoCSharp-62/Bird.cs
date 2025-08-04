namespace AbstractClassesDemoCSharp_62;

public class Bird : Animal
{
    public int WingSpan { get; set; }
    public string FeatherColor { get; set; }
    
    //override keyword gives a value to a member
    public override void Move()
    {
        Console.WriteLine("Bird is flying!");
    }
}