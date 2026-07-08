using Assignment2Linq;
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>()
        {
            new Product { Code = 1, Name = "Soap", Category = "FMCG", Mrp = 25 },
            new Product { Code = 2, Name = "Rice", Category = "Grain", Mrp = 50 },
            new Product { Code = 3, Name = "Oil", Category = "FMCG", Mrp = 120 },
            new Product { Code = 4, Name = "Wheat", Category = "Grain", Mrp = 40 },
            new Product { Code = 5, Name = "Shampoo", Category = "FMCG", Mrp = 90 }
        };

        // 1. FMCG
        var fmcg = products.Where(p => p.Category == "FMCG");
        Print("FMCG Products", fmcg);

        // 2. Grain
        var grain = products.Where(p => p.Category == "Grain");
        Print("Grain Products", grain);

        // 3. Sort by Code
        var sortCode = products.OrderBy(p => p.Code);
        Print("Sorted by Code", sortCode);

        // 4. Sort by Category
        var sortCategory = products.OrderBy(p => p.Category);
        Print("Sorted by Category", sortCategory);

        // 5. Sort by MRP Asc
        var sortMrpAsc = products.OrderBy(p => p.Mrp);
        Print("MRP Ascending", sortMrpAsc);

        // 6. Sort by MRP Desc
        var sortMrpDesc = products.OrderByDescending(p => p.Mrp);
        Print("MRP Descending", sortMrpDesc);

        // 7. Group by Category
        var groupCategory = products.GroupBy(p => p.Category);
        Console.WriteLine("\nGroup by Category:");
        foreach (var group in groupCategory)
        {
            Console.WriteLine($"Category: {group.Key}");
            foreach (var p in group)
                Console.WriteLine($"{p.Name} - {p.Mrp}");
        }

        // 8. Group by MRP
        var groupMrp = products.GroupBy(p => p.Mrp);
        Console.WriteLine("\nGroup by MRP:");
        foreach (var group in groupMrp)
        {
            Console.WriteLine($"MRP: {group.Key}");
            foreach (var p in group)
                Console.WriteLine(p.Name);
        }

        // 9. Highest price in FMCG
        var maxFmcg = products
            .Where(p => p.Category == "FMCG")
            .OrderByDescending(p => p.Mrp)
            .First();

        Console.WriteLine($"\nHighest FMCG: {maxFmcg.Name} - {maxFmcg.Mrp}");

        // 10. Total count
        Console.WriteLine($"\nTotal Products: {products.Count()}");

        // 11. FMCG count
        Console.WriteLine($"FMCG Count: {products.Count(p => p.Category == "FMCG")}");

        // 12. Max price
        Console.WriteLine($"Max Price: {products.Max(p => p.Mrp)}");

        // 13. Min price
        Console.WriteLine($"Min Price: {products.Min(p => p.Mrp)}");

        // 14. All below 30
        Console.WriteLine($"All below 30: {products.All(p => p.Mrp < 30)}");

        // 15. Any below 30
        Console.WriteLine($"Any below 30: {products.Any(p => p.Mrp < 30)}");
    }

    static void Print(string title, IEnumerable<Product> list)
    {
        Console.WriteLine($"\n{title}:");
        foreach (var p in list)
        {
            Console.WriteLine($"{p.Code} | {p.Name} | {p.Category} | {p.Mrp}");
        }
    }
}