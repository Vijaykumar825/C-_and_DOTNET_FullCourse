namespace _37_ObjectasArguments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1= new Car("Toyota", "Red");
            //changeColor(car1, "Blue");
            Car car2= Copy(car1);
            Console.WriteLine(car1.color + " " + car1.model);


        }
        public static void changeColor(Car car, String color)
        {
            car.color = color;

        }
        public static  Car Copy(Car car)
        {
            return new Car(car.model, car.color);

        }
        
    }
    class Car
    {
        public String model;
        public String color;
        public Car(String model, String color)
        {
            this.model = model;
            this.color = color;
        }
    }


}
