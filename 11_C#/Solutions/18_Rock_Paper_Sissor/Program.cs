namespace _18_Rock_Paper_Sissor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            bool PlayAgain = true;
            String player;
            String Comuter;
            String ans;

            while (PlayAgain)
            {
                player = "";
                Comuter = "";
                ans = "";

                while (player != "ROCK" && player != "PAPER" && player != "SISSORS")
                {
                    Console.WriteLine("Enter your choice 1.Rock 2.Paper 3.Sissors");
                    player = Console.ReadLine();
                    player =player.ToUpper();

                    
                }
            
                switch (random.Next(1, 4))
                {
                    case 1:
                        Comuter = "ROCK";
                        break;
                    case 2:
                        Comuter = "PAPER";
                        break;
                    case 3:
                        Comuter = "SISSORS";
                        break;

                }
                Console.WriteLine("player: " + player);
                Console.WriteLine("Computer: " + Comuter);

                switch (player)
                {
                    case "ROCK":
                        if(Comuter == "ROCK")
                        {
                            Console.WriteLine("It's a tie!");
                        }
                        else if(Comuter == "PAPER")
                        {
                            Console.WriteLine("Computer wins!");
                        }
                        else
                        {
                            Console.WriteLine("Player wins!");
                        }
                        break;
                    case "PAPER":
                        if(Comuter == "ROCK")
                        {
                            Console.WriteLine("Player Wins!");
                        }
                        else if (Comuter == "PAPER")    
                        {
                            Console.WriteLine("It's a tie!");
                        }
                        else
                        {
                            Console.WriteLine("Computer wins!");
                        }
                        break;
                    case "SISSORS":
                        if(Comuter == "ROCK")
                        {
                            Console.WriteLine("Computer wins!");

                        }
                        else if (Comuter == "PAPER")
                        {
                            Console.WriteLine("Player wins!");
                        }
                        else
                        {
                            Console.WriteLine("It's a tie!");
                        }
                        break;

                }
                Console.WriteLine("Would you like to play again?? Enter YES to play NO to exite");
                ans = Console.ReadLine();
                ans = ans.ToUpper();
                if (ans == "YES")
                {
                    PlayAgain = true;

                }
                else
                {
                    PlayAgain = false;
                }







            }
            Console.WriteLine("Thanks for playing!");
        }
    }
}
