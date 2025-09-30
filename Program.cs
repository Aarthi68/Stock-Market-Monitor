using System;
using Services;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Select Operation: 1-Add Stock, 2-Display Current Prices, 3-Buy Shares, 4-Sell Shares, 5-Portfolio");
            int ch = Convert.ToInt32(Console.ReadLine());
            switch (ch)
            {

                case 1:
                    DisplayStocks disp=new DisplayStocks();
                    disp.DisplayCurrentPrices();
                    break;

                case 2:
                    AddStocks add=new AddStocks;
                    add.AddStock();
                    break;

                // case 3:
                //     Update update = new Update();
                //     update.Execute();
                //     break;

                // case 4:
                //     Delete delete = new Delete();
                //     delete.Execute();
                //     break;

                default:
                    Console.WriteLine("Program ended");
                    return;
            }
            Console.WriteLine("---------------------------");
        }
    }
}