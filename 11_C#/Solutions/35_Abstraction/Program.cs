
namespace _35_Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Abtraction is the process of hiding the implementation details and showing only the functionality to the user. It allows us to focus on what an object does instead of how it does it. In C#, we can achieve abstraction using abstract classes and interfaces.

            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat();
            Console.WriteLine("wheels : " + car.wheels);
            Console.WriteLine("Maxspeed : "+car.maxSpeed);
            car.go();


        }


    }
    abstract class Vehicle
    {
        public int speed = 0;
        public void go()
        {
            Console.WriteLine("This vehicle is moving!");

        }

    }
    class Car : Vehicle
    {
        public int wheels = 4;
        public int maxSpeed = 400;


    }
    class Bicycle : Vehicle
    {
        public int wheels = 2;
        public double maxSpeed = 50;
    }
    class Boat : Vehicle
    {
        public int wheels = 4;
        public int maxSpeed = 100;
    }

}
