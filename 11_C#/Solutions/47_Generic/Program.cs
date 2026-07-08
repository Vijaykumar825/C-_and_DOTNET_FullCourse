namespace _47_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Generics ="not specific to a particular data type"
            //          add <T> to: classes, methods, interfaces, delegates
            //          allows for code reusability for different data types


            int[] intArray = {1,2,3,4};
            double[] doubleArray = {1.1, 2.2, 3.3, 4.4 };
            String[] stringArray = { "1","2","3","4"};
            displayElements(intArray);
            displayElements(doubleArray);
            displayElements(stringArray);   
        }
        public  static void displayElements<Thing>(Thing[] array)
        {
            foreach (Thing element in array)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
    }
}
