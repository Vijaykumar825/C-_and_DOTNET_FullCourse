namespace _38_MethodOverrides
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //method oeverrides are used to provide a new implementation of a method in a derived class that is already defined in the base class.
            Dog dog = new Dog();
            cat cat = new cat();
            dog.Speak();
            cat.Speak();
        }
    }
    class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal goes *brr*");
        }

    }
    class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Dog goes *woof*");
        }


    }
    class cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Cat goes *meow*");
        }

    }
}
