namespace _32_StaticModifiers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //static = modifiers to deleare a static member, which belongs to the type itself rather than to a specific object.

            Car car1=new Car("Mustang");
            Car car2=new Car("Camaro");
            Car car3=new Car("Challenger");
            Console.WriteLine(Car.numberOfCars);

            Car.StartRace();
        }
    }

    class Car
    {
        string model;
        public static int numberOfCars;
        public Car(String model)
        {
            this.model = model;
            numberOfCars++;

        }
        public static void StartRace()
        {
            Console.WriteLine("The race has begun!");

        }

    }
}
