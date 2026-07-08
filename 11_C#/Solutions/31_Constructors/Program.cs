namespace _31_Constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Human human1 = new Human("vijay",21);
            
            Human human2 = new Human("luna",22);
            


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

        public Human(String name,int age)
        {
            this.name = name;
            this.age = age;
        }

        public void Eat()
        {
            Console.WriteLine(name + " is eating.his age is " + age);
        }
        public void Sleep()
        {
            Console.WriteLine(name + " is sleeping.her age is " + age);
        }
    }
}
