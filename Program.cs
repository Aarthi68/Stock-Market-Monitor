using System;
using Services;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nSelect an operation:");
            Console.WriteLine("1 - View Stock Market");       
            Console.WriteLine("2 - Buy Shares");               
            Console.WriteLine("3 - Sell Shares");            
            Console.WriteLine("4 - View My Portfolio");  

            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            
            switch (choice)
            {
                case 1:
                    MarketStocks.DisplayMarketStocks();
                    break;
                case 2:
                    Portfolio.BuyShares();
                    break;
                case 3:
                    Portfolio.SellShares();
                    break;
                case 4:
                    Portfolio.DisplayPortfolio();
                    break;
                default:
                    Console.WriteLine("Exit the program...");
                    return;  
            }
            Console.WriteLine("---------------------------");
        }
    }
}
