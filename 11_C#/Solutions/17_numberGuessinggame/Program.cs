namespace _17_numberGuessinggame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            bool playagain = true;
            int min = 1;
            int max = 100;
            int guess;
            int number;
            int guessess;
            String resp;
            while (playagain)
            {
                guess = 0;
                guessess = 0;
                resp = "";
                number = random.Next(min, max + 1);
                while (guess!=number)
                {
                    Console.WriteLine("guess a number between " + min + " - " +max+" : ");
                    guess=Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Guess: "+guess);
                    if (guess > number)
                    {
                        Console.WriteLine(guess + " is to high!");

                    }
                    else if (guess < number) {
                        Console.WriteLine(guess+" is to low!");
                    }
                    guessess++;

                }
                Console.WriteLine("Number: " + number);
                Console.WriteLine("YOU WIN!");
                Console.WriteLine("Guessess = " + guessess);
                Console.WriteLine("Would you like to play Again? (Y/N)");
                resp =  Console.ReadLine();
                resp = resp.ToUpper();
                if(resp == "Y")
                {
                    playagain = true;
                }
                else
                {
                    playagain= false;
                }

            }
            Console.WriteLine("Thanks for playing !");
        }
    }
}
