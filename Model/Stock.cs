using System;
namespace Models
{
    public class Stock
    {
        public string StockName;
        public double PricePerShare;
        public int SharesCount;

        public Stock(string name, double price, int quantity)
        {
            StockName = name;
            PricePerShare = price;
            SharesCount = quantity;
        }
    }
}
