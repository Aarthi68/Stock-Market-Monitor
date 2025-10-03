namespace Model
{
    public class Stock
    {
        public string CompanyName; 
        public int SharesCount;      
        public double AmountPaid;
        public Stock(string companyName, int sharesCount, double amountPaid)
        {
            CompanyName = companyName;
            SharesCount = sharesCount;
            AmountPaid = amountPaid;
        }
    }
}
