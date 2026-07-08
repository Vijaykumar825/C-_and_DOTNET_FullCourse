namespace Day_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Student student = new Student();
            student.Rn = 10; //it will invokes set 
            Console.WriteLine(student.Rn);// this invokes get
            int num=0;
            int nume = 10, den = 5;string name = string.Empty;
            int age=0;
            try
            {

                Console.WriteLine("enter name");
                name = Console.ReadLine();
                if (name.Length < 10)
                    throw new UserDefinedException("Min 10 characters are needed");
                Console.WriteLine("enter age");
                age = byte.Parse(Console.ReadLine());
                if (age < 20 || age > 40)
                    throw new UserDefinedException("Age shud be in range 20 - 40");
                Console.WriteLine(nume/den);
                Console.WriteLine("enter number");
                num = byte.Parse(Console.ReadLine());
            }
           catch(UserDefinedException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(FormatException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Format is not correct");
            }
            catch(DivideByZeroException ex)
            {
                Console.WriteLine("Num cannot be divided by 0");
            }
            catch(OverflowException ex)
            {
                Console.WriteLine("Number not in range");
            }
           catch(IndexOutOfRangeException ex)
            {
                Console.WriteLine("Index is out of range");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                // CLEANUP ACTIVITY CODE 
                // CLOSE DATABASE CONNECTIONS/FILES 
                Console.WriteLine("IN FINALLY BLOCK");
                Console.WriteLine("Num is " + num);
                Console.WriteLine("NAme is " + name);
                Console.WriteLine("age is " + age);

            }

        }
    }
}
