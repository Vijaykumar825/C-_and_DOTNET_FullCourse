namespace _39_ToStringMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ToString() method is used to convert an object to its string representation.
            Car car = new Car("Toyota", "Camry", 2020, "Red");
            Console.WriteLine(car.ToString());  


        }
    }

    class Car
    {
        String make;
        String model;
        int year;
        String color;
        public Car(String make, String model,int year,String color)
        {
            this.make = make;
            this.model = model;
            this.year = year;
            this.color = color;

        }
        public override String ToString() 
        {
            return "This is a "+make+" "+model+" from year "+year+" and its color is "+color+".";
        }
    }
}
