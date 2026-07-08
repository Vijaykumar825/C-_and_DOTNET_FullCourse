namespace _40_Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //polymorphism is the ability of an object to take on many forms. It allows us to use a single interface to represent different types of objects.
            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat();
            Vehicle[] vehicles = { car,bicycle,boat};
            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.Go();

            }

        }
    }

    class Vehicle
    {
        public virtual void Go()
        {
            Console.WriteLine("The vehicle is going");
        }

    }
    class Car : Vehicle
    {
        public override void Go()
        {
            Console.WriteLine("The car is going");
        }
    }
    class Bicycle : Vehicle
    {
        public override void Go()
        {
            Console.WriteLine("The Bicycle is going");
        }
    }
    class Boat : Vehicle
    {
        public override void Go()
        {
            Console.WriteLine("The Boat is going");
        }
    }

    
}
