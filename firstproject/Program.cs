namespace firstproject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("how many small carpets");
            long small = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine("how many large carpets");
            long large = Convert.ToInt64(Console.ReadLine());
            long price_small = small * 25;
            Console.WriteLine($"The price per small carpets={price_small}");
            long price_large = large * 35;
            Console.WriteLine($"The price per larg carpets={price_large}");
            double tax = 6.6;
            double Total_Cost = price_large + price_small + tax;
            Console.WriteLine($"The total estimate = {Total_Cost}");
        }
    }
}
