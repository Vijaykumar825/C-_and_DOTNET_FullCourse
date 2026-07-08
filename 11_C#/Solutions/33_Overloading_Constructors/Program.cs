namespace _33_Overloading_Constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //overloading constructors = technique to create multiple constrtors,with a different set of parameters.
            //i.e name+parameters=signature of constructor

            Pizza pizza = new Pizza("Stuffed crust","red sauce","mozzarella");
            Console.WriteLine(pizza);

        }
    }

    class Pizza
    {
        String bread;
        String sauce;
        String cheese;
        String topping;
        public Pizza(String bread)
        {
            this.bread = bread;
            

        }
        public Pizza(String bread, String sauce)
        {
            this.bread = bread;
            this.sauce = sauce;
            

        }
        public Pizza(String bread, String sauce, String cheese)
        {
            this.bread = bread;
            this.sauce = sauce;
            this.cheese = cheese;
           
        }
        public Pizza(String bread, String sauce, String cheese, String topping)
        {
            this.bread = bread;
            this.sauce = sauce;
            this.cheese = cheese;
            this.topping = topping;
        }
        public override string ToString()
        {
            return $"Bread: {bread}, Sauce: {sauce}, Cheese: {cheese}, Topping: {topping}";
        }
    }
}
