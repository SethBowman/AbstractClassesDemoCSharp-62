namespace AbstractClassesDemoCSharp_62;

class Program
{
    static void Main(string[] args)
    {
        //Cannot make an instance of an Abstract Class
        //var animal = new Animal();

        var eagle = new Bird();
        eagle.Move();
        eagle.Eat();

        var bass = new Fish();
        bass.Move();
        bass.Eat();
    }
}
