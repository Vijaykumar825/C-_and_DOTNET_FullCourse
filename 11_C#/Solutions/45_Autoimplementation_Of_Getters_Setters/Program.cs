namespace _45_Autoimplementation_Of_Getters_Setters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Auto-Implemenatation properties = Shortcut when no additional logic is required in the property,
            //                                  you do not have to define a field for a propertry,
            //                                  you only have to write get;and/or set; inside the property

            Car car=new Car("BMW");
            Console.WriteLine(car.Model);

        }
    }

    class Car
    {
        public String Model { get; set; }
        public Car(String model)
        {
            this.Model = model;

        }
    }
}
