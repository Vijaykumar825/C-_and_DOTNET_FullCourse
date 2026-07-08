namespace _43_ListOfObjects
{
    
        internal class Program
        {
            static void Main(string[] args)
            {

                List<Player> players = new List<Player>();
                Player player1 = new Player("chad");
                Player player2 = new Player("brad");
                Player player3 = new Player("michael");
                players.Add(player1);
                players.Add(player2);
                players.Add(player3);


                foreach (Player player in players)
                {
                    Console.WriteLine(player);
                }
            }
        }

        class Player
        {
            public String username;
            public Player(String username)
            {
                this.username = username;
            }
        public override string ToString()
        {
            return username;
        }
        }

    }

