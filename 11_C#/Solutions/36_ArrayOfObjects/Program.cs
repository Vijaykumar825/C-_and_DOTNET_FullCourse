namespace _36_ArrayOfObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car[] garage = { new Car("Mustang") , new Car("Camaro") , new Car("Challenger") }; 
            foreach (Car car in garage)
            {
                Console.WriteLine(car.model);
            }

        }
    }
    class Car
    {
        public String model;
        public Car(String model)
        {
            this.model = model;
        }
    }
}
