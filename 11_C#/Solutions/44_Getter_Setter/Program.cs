using System.ComponentModel.DataAnnotations;

namespace _44_Getter_Setter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //getters & setters = add security to fields by encapsulation they're accessors found within properties
            //Properties = combine aspects of both methods and fields
            //get accessor = returns the value of the private field
            //set accessor = assigns a value to the private field
            //value keyword=defines the value being assigned by the set(parameter
            Car car = new Car(400);
            car.Speed = 100;
            Console.WriteLine(car.Speed);


        }
    }
    class Car
    {
        public int speed;
        public Car(int speed)
        {
            Speed = speed;
        }
        public int Speed
        {
            get { return speed; }//read
            set {               //write
                if (value > 500)
                {
                    speed = 500;
                }
                else
                {
                    speed = value;
                }
                

            }
        }
    }
}
