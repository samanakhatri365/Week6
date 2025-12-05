using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6
{
    internal class DiscountManager
    {
        public delegate double DiscountStrategy(double price);

        // Creating three discount methods
        public static double FestivalDiscount(double price)
        {
            // 10% off 
            return price * 0.90;
        }

        public static double SeasonalDiscount(double price)
        {
            // 20% off 
            return price * 0.80;
        }

        public static double NoDiscount(double price)
        {
            return price;
        }

        // Create method CalculateFinalPrice
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            // Invoke the delegate 
            double finalPrice = strategy(originalPrice);
            return finalPrice;
        }
    }
}