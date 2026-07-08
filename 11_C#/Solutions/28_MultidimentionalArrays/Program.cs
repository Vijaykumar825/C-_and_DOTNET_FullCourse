namespace _28_MultidimentionalArrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //2d array
            String[] ford = { "Mustang","F-150","Explorer"};
            String[] chevy = { "Camaro","Silverado","Tahoe"};

            String[] toyota = { "Corolla","Camry","Rav4"};


            String[,] parkinglot = { { "Mustang", "F-150", "Explorer" },
                { "Camaro","Silverado","Tahoe"},{"Corolla","Camry","Rav4" } };
            parkinglot[0, 2] = "Fusion";
            for(int i = 0; i < parkinglot.GetLength(0); i++)
            {
                for(int j = 0; j < parkinglot.GetLength(1); j++)
                {
                    Console.Write(parkinglot[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
