namespace _41_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //interface= defines a "contract" that all the classes inheriting from should follow
           //         An interface declares "what a class should have"
           //         An inheriting class defines "how it should do it"
           //         Benefit=security + multiple inheritance + "plug-and-play"
           Rabbit rabbit = new Rabbit();
           Hawk hawk = new Hawk();

           rabbit.Flee();
           hawk.Hunt();
        }
    }
    interface IPrey
    {
        void Flee();

    }
    interface IPredator
    {
        void Hunt();

    }
    class Rabbit:IPrey
    {
        public void Flee()
        {
            Console.WriteLine("The rabbit is fleeing");
        }   

    }
    class Hawk:IPredator
    {
        public void Hunt()
        {
            Console.WriteLine("The hawk is hunting");
        }   


    }
}

