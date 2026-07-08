namespace _30_Obejects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //object = an instance of a class.
            //         - contains real data. (variables)
            //         - can perform actions. (methods)
            //         - created from a class.
            //         - can be used more than once.
            //         - also called an instance.
            //         - example: dog, cat, car, house, etc.
            Human human1 = new Human();
            human1.name = "Vijay";
            human1.age = 21;
            Human human2 = new Human();
            human2.name = "scahin";
            human2.age = 22;


            human1.Eat();
            human2.Eat();
            human1.Sleep();
            human2.Sleep();
        }
    }

    public class Human
    {
        //variables (characteristics)
        public string name;
        public int age;
        //methods (actions)
        public void Eat()
        {
            Console.WriteLine(name+ " is eating.his age is "+age);
        }
        public void Sleep()
        {
            Console.WriteLine(name+" is sleeping . his age is "+age);
        }
    }
}
