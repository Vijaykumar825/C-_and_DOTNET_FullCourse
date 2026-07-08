namespace _34_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //inheritance =1 or more child classes reciveing fields,methods,etc. from parents

            Car car = new Car();
            Bicycle bicycle = new Bicycle();
            Boat boat = new Boat();
            Console.WriteLine(car.speed);
            Console.WriteLine(bicycle.speed);
            Console.Write(boat.speed);
            Console.WriteLine(car.wheels);
            Console.WriteLine(bicycle.wheels);
            Console.Write(boat.wheels);
            car.go();
            bicycle.go();
            boat.go();
           
        }


    }
    class Vehicle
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


    }
    class Bicycle: Vehicle
    {
        public int wheels = 2;
    }
    class Boat:Vehicle
    {
        public int wheels = 4;
    }

}
