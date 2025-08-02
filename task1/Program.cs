namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int costOfLargeCarpet, costOfSmallCarpet, totalCost, pricePerSmallRoom = 25, pricePerLargeRoom = 35;
            double total, tax;
            Console.WriteLine("Estimate for carpet cleaning service");
            Console.Write("Enter Number of Small Carpets : ");
            costOfSmallCarpet = Convert.ToInt32(Console.ReadLine()) * pricePerSmallRoom;
            Console.Write("Number of large Carpets : ");
            costOfLargeCarpet = Convert.ToInt32(Console.ReadLine()) * pricePerLargeRoom;
            totalCost = costOfLargeCarpet + costOfSmallCarpet;
            tax = totalCost * .06;
            total = tax + totalCost;
            Console.WriteLine($"Price per small room : $ {pricePerSmallRoom}");
            Console.WriteLine($"Price per large room : ${ pricePerLargeRoom}");
            Console.WriteLine($"Cost : ${ totalCost}");
            Console.WriteLine($"Tax : ${tax}");
            Console.WriteLine("==========================");
            Console.WriteLine($"Total estimate : ${ total}");
            Console.WriteLine("This estimate is avalid for 30 days");
        }
    }
}
