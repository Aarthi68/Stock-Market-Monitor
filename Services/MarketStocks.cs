using System;
using System.Collections.Generic;
namespace Services
{
    public static class MarketStocks
    {
        public static Dictionary<string, double> Stocks = new Dictionary<string, double>
        {
            { "Apple", 150 },
            { "Google", 2800 },
            { "Tesla", 750 },
            { "Amazon", 3400 },
            { "Microsoft", 300 },
            { "Facebook", 350 },
            { "Netflix", 500 },
            { "Intel", 55 },
            { "Nvidia", 220 },
            { "IBM", 140 },
            { "Oracle", 90 },
            { "Adobe", 500 },
            { "Samsung", 80 },
            { "Sony", 120 },
            { "PayPal", 200 },
            { "Twitter", 60 },
            { "Zoom", 120 }
        };
        /// <summary>
        /// Function to display the Companies and their amount per share in the market
        /// </summary>
        public static void DisplayMarketStocks()
        {
            Console.WriteLine("\n--- Stock Market ---");
            foreach (var stock in Stocks)
            {
                Console.WriteLine($"Company: {stock.Key}, Price per share: Rs {stock.Value}");
            }
        }
    }
}
