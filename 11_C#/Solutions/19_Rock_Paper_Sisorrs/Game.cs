namespace _19_Rock_Paper_Sisorrs
{
    public class Game
    {
        Random random = new Random();
        bool PlayAgain = true;
        String player;
        String computer;
        while(PlayAgain){
            Console.WriteLine("Enter your choice (rock, paper, scissors): ");
            player = Console.ReadLine().ToUpper();
            Console.WriteLine("Player: " + player);

            }

        

    }
}
