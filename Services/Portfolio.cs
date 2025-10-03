using System;
using System.Collections.ObjectModel;
using Model; 
namespace Services
{
    public static class Portfolio
    {
        public static ObservableCollection<Stock> MyPortfolio = new ObservableCollection<Stock>();

        public static void BuyShares()
        {
            try
            {
                Console.Write("Enter Company Name to buy: ");
                string companyName = Console.ReadLine()!.Trim();

                string? foundCompany = null;
                foreach (var key in MarketStocks.Stocks.Keys)
                {
                    if (key.Equals(companyName, StringComparison.OrdinalIgnoreCase))
                    {
                        foundCompany = key;
                        break;
                    }
                }

                if (foundCompany == null)
                {
                    Console.WriteLine($"Company '{companyName}' is not found in market.");
                    return;
                }
                companyName = foundCompany;

                Console.Write("Enter amount to invest: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                if (amount <= 0)
                {
                    Console.WriteLine("Invalid amount!");
                    return;
                }

                double pricePerShare = MarketStocks.Stocks[companyName];
                int sharesToBuy = (int)(amount / pricePerShare);
                if (sharesToBuy == 0)
                {
                    Console.WriteLine("Amount too low to buy even 1 share.");
                    return;
                }
                int remainder = (int)(amount % pricePerShare);
                if (remainder != 0)
                {
                    Console.WriteLine("Get the remaining amount : " + remainder);
                }
                Stock existingStock = FindStock(companyName);
                if (existingStock != null)
                {
                    existingStock.SharesCount += sharesToBuy;
                    existingStock.AmountPaid += sharesToBuy * pricePerShare;
                    Console.WriteLine($"Added {sharesToBuy} more shares of {companyName} to your portfolio.");
                }
                else
                {
                    Stock stock = new Stock(companyName, sharesToBuy, sharesToBuy * pricePerShare);
                    MyPortfolio.Add(stock);
                    Console.WriteLine($"Bought {sharesToBuy} shares of {companyName}.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void SellShares()
        {
            try
            {
                Console.Write("Enter Company Name to sell: ");
                string companyName = Console.ReadLine()!;
                Stock existingStock = FindStock(companyName);
                if (existingStock == null)
                {
                    Console.WriteLine("You don't own this stock.");
                    return;
                }

                Console.Write("Enter number of shares to sell: ");
                int sharesToSell = Convert.ToInt32(Console.ReadLine());

                if (sharesToSell <= 0)
                {
                    Console.WriteLine("Invalid number of shares.");
                    return;
                }

                if (sharesToSell > existingStock.SharesCount)
                {
                    Console.WriteLine("Not enough shares to sell.");
                    return;
                }

                double pricePerShare = existingStock.AmountPaid / existingStock.SharesCount;
                existingStock.SharesCount -= sharesToSell;
                existingStock.AmountPaid -= sharesToSell * pricePerShare;
                Console.WriteLine($"Sold {sharesToSell} shares of {companyName}.");

                if (existingStock.SharesCount == 0)
                    MyPortfolio.Remove(existingStock);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
        }
        public static void DisplayPortfolio()
        {
            try
            {
                if (MyPortfolio.Count == 0)
                {
                    Console.WriteLine("Your portfolio is empty.");
                    return;
                }

                Console.WriteLine("\n--- My Portfolio ---");
                foreach (Stock stock in MyPortfolio)
                {
                    double pricePerShare = stock.AmountPaid / stock.SharesCount;
                    Console.WriteLine($"Company: {stock.CompanyName}, Shares: {stock.SharesCount}, Amount Invested: Rs {stock.AmountPaid}, Price per Share: Rs {pricePerShare:F2}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error displaying portfolio: {ex.Message}");
            }
        }

        private static Stock FindStock(string companyName)
        {
            foreach (Stock stock in MyPortfolio)
            {
                if (stock.CompanyName.Equals(companyName, StringComparison.OrdinalIgnoreCase))
                    return stock;
            }
            return null;
        }
    }
}
