namespace _25_ExceptionHandiling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //exception=errors that occur during the execution of a program
            //try=a block of code that is used to handle exceptions
            //catch=a block of code that is used to handle exceptions

            //finally=a block of code that is used to execute code regardless of whether an exception is thrown or not
            try { 
            double x,y,result;
            Console.WriteLine("Enetr number 1 : ");
            x= Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter number 2 : ");
            y= Convert.ToDouble(Console.ReadLine());

            result = x / y;
            Console.WriteLine("Result : " + result);
            }
            catch(FormatException e)
            {
                Console.WriteLine("Enetr Only The number PLEASE");
                
            }


            finally
            {
                Console.WriteLine("Thank you!");
            }
        }
    }
}
