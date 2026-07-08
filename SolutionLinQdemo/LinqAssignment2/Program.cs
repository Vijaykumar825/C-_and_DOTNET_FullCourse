using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>()
        {
            new Product{ Code=1, Name="Rice", Category="Grain", Mrp=50 },
            new Product{ Code=2, Name="Wheat", Category="Grain", Mrp=40 },
            new Product{ Code=3, Name="Soap", Category="FMCG", Mrp=25 },
            new Product{ Code=4, Name="Shampoo", Category="FMCG", Mrp=120 },
            new Product{ Code=5, Name="Oil", Category="FMCG", Mrp=150 }
        };

        // 1 FMCG
        var fmcg = products.Where(p => p.Category == "FMCG");
        Console.WriteLine("FMCG Products:");
        foreach (var p in fmcg)
            Console.WriteLine(p.Name);

        // 2 Grain
        var grain = products.Where(p => p.Category == "Grain");
        Console.WriteLine("\nGrain Products:");
        foreach (var p in grain)
            Console.WriteLine(p.Name);

        // 3 Sort by Code
        var sortCode = products.OrderBy(p => p.Code);
        Console.WriteLine("\nSorted by Code:");
        foreach (var p in sortCode)
            Console.WriteLine(p.Name);

        // 4 Sort by Category
        var sortCat = products.OrderBy(p => p.Category);
        Console.WriteLine("\nSorted by Category:");
        foreach (var p in sortCat)
            Console.WriteLine(p.Name);

        // 5 Sort by MRP ASC
        var sortMrpAsc = products.OrderBy(p => p.Mrp);
        Console.WriteLine("\nMRP Asc:");
        foreach (var p in sortMrpAsc)
            Console.WriteLine(p.Name + " " + p.Mrp);

        // 6 Sort by MRP DESC
        var sortMrpDesc = products.OrderByDescending(p => p.Mrp);
        Console.WriteLine("\nMRP Desc:");
        foreach (var p in sortMrpDesc)
            Console.WriteLine(p.Name + " " + p.Mrp);

        // 7 Group by Category
        var groupCat = products.GroupBy(p => p.Category);
        Console.WriteLine("\nGroup by Category:");
        foreach (var g in groupCat)
        {
            Console.WriteLine(g.Key);
            foreach (var p in g)
                Console.WriteLine("  " + p.Name);
        }

        // 8 Group by MRP
        var groupMrp = products.GroupBy(p => p.Mrp);
        Console.WriteLine("\nGroup by MRP:");
        foreach (var g in groupMrp)
        {
            Console.WriteLine(g.Key);
            foreach (var p in g)
                Console.WriteLine("  " + p.Name);
        }

        // 9 Highest FMCG price
        var maxFmcg = products
            .Where(p => p.Category == "FMCG")
            .OrderByDescending(p => p.Mrp)
            .First();

        Console.WriteLine("\nHighest FMCG Product:");
        Console.WriteLine(maxFmcg.Name + " " + maxFmcg.Mrp);

        // 10 Count all
        Console.WriteLine("\nTotal Products: " + products.Count());

        // 11 Count FMCG
        Console.WriteLine("FMCG Count: " + products.Count(p => p.Category == "FMCG"));

        // 12 Max price
        Console.WriteLine("Max Price: " + products.Max(p => p.Mrp));

        // 13 Min price
        Console.WriteLine("Min Price: " + products.Min(p => p.Mrp));

        // 14 All below 30
        Console.WriteLine("All below 30: " + products.All(p => p.Mrp < 30));

        // 15 Any below 30
        Console.WriteLine("Any below 30: " + products.Any(p => p.Mrp < 30));
    }
}