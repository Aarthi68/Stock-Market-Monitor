using System;
using System.Collections.ObjectModel;
using Model; 
namespace Services
{
    /// <summary>
    /// Custom exception thrown when a company entered by the user is not found in the stock market list.
    /// </summary>
    public class InvalidCompanyException : Exception
    {
        public InvalidCompanyException(string msg) : base(msg) { }
    }
    /// <summary>
    /// Custom exception thrown when user invests too little amount to buy even 1 share.
    /// </summary>
    public class InsufficientAmountToBuySharesException : Exception
    {
        public InsufficientAmountToBuySharesException(string msg) : base(msg) { }
    }
    /// <summary>
    /// Custom exception thrown when user tries to sell a stock they don't own.
    /// </summary>
    public class StockNotOwnedException : Exception
    {
        public StockNotOwnedException(string msg) : base(msg) { }
    }
    /// <summary>
    /// Custom exception thrown when user tries to sell more shares than they own.
    /// </summary>
    public class InsufficientSharesException : Exception
    {
        public InsufficientSharesException(string msg) : base(msg) { }
    }
    public static class Portfolio
    {
        // ObservableCollection automatically notifies UI if items change.
        public static ObservableCollection<Stock> MyPortfolio = new ObservableCollection<Stock>();
        /// <summary>
        /// Allows the user to buy shares from the stock market.
        /// </summary>
        public static void BuyShares()
        {
            try
            {
                Console.Write("Enter Company Name to buy: ");
                string companyName = Console.ReadLine()!.Trim();

                string? foundCompany = null;
                /*
                Loop through the stock market dictionary
                to find a company name (case-insensitive).
                */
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
                    throw new InvalidCompanyException("Entered Company is not in the market");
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
                    throw new InsufficientAmountToBuySharesException("Your Amount is too low to buy even 1 share");
                }
                int remainder = (int)(amount % pricePerShare);
                if (remainder != 0)
                {
                    Console.WriteLine("Get the remaining amount : " + remainder);
                }
                Stock existingStock = FindStock(companyName);
                if (existingStock != null)
                {
                    // Update existing stock details
                    existingStock.SharesCount += sharesToBuy;
                    existingStock.AmountPaid += sharesToBuy * pricePerShare;
                    Console.WriteLine($"Added {sharesToBuy} more shares of {companyName} to your portfolio.");
                }
                else
                {
                    // Create a new stock entry and add to portfolio
                    Stock stock = new Stock(companyName, sharesToBuy, sharesToBuy * pricePerShare);
                    MyPortfolio.Add(stock);
                    Console.WriteLine($"Bought {sharesToBuy} shares of {companyName}.");
                }
            }
            catch (InsufficientAmountToBuySharesException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (InvalidCompanyException e)
            {
                Console.WriteLine(e.Message);
            }
            // Create a new stock entry and add to portfolio
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        /// <summary>
        /// Allows the user to sell shares they own.
        /// </summary>
        public static void SellShares()
        {
            try
            {
                Console.Write("Enter Company Name to sell: ");
                string companyName = Console.ReadLine()!;
                Stock existingStock = FindStock(companyName);
                if (existingStock == null)
                {
                    throw new StockNotOwnedException("You don't own this stock");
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
                    throw new InsufficientSharesException("Not enough shares to sell");
                }

                double pricePerShare = existingStock.AmountPaid / existingStock.SharesCount;
                existingStock.SharesCount -= sharesToSell;
                existingStock.AmountPaid -= sharesToSell * pricePerShare;
                Console.WriteLine($"Sold {sharesToSell} shares of {companyName}.");
                // If all shares sold, remove the stock from portfolio
                if (existingStock.SharesCount == 0)
                    MyPortfolio.Remove(existingStock);
            }
            catch (InsufficientSharesException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (StockNotOwnedException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
        }
        /// <summary>
        /// Displays all the stocks the user currently owns.
        /// </summary>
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
        /// <summary>
        /// Searches for a stock by company name in the user's portfolio.
        /// </summary>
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
