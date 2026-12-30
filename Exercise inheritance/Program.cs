using System;
class Program
{
    static void Main()
    {
        Dog d = new Dog();
        Console.WriteLine(d.name);
        d.Eat();
        d.Bark();

        Dog d2 = new Dog();
        Console.WriteLine(d2.name);
        d2.Eat();
        d2.Bark();
    }
}
