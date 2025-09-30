using System;
using System.Collections.ObjectModel;
using Models;

namespace Services
{
    public class AddStocks
    {
        // Collection to store all stocks
        public ObservableCollection<Stock> StocksList = new ObservableCollection<Stock>();

        // Add stock by investing an amount
        public void AddStock(string name, double amountPaid, double pricePerShare)
        {
            if (amountPaid <= 0 || pricePerShare <= 0)
            {
                Console.WriteLine("Invalid amount or price!");
                return;
            }

            // Calculate number of shares based on amountPaid
            int SharesCount = (int)(amountPaid / pricePerShare);  // integer shares only
            if (SharesCount == 0)
            {
                Console.WriteLine("Amount too low to buy even 1 share.");
                return;
            }

            // Check if stock already exists
            Stock? existingStock = FindStockByName(name);
            if (existingStock != null)
            {
                existingStock.SharesCount += SharesCount;    // add new shares
                existingStock.PricePerShare = pricePerShare; // update price
                Console.WriteLine($"Updated stock: {name}, Shares: {existingStock.SharesCount}, Price per share: {pricePerShare}");
            }
            else
            {
                Stock stock = new Stock(name, pricePerShare, SharesCount);
                StocksList.Add(stock);
                Console.WriteLine($"Added stock: {name}, Shares: {SharesCount}, Price per share: {pricePerShare}");
            }
        }

        // Find stock by name
        public Stock? FindStockByName(string name)
        {
            foreach (Stock st in StocksList)
            {
                if (st.StockName == name)
                {
                    return st;
                }
            }
            return null;
        }
    }
}
