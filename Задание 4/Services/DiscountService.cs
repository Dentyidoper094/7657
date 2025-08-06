using Models;
using System;

namespace Services
{
    public static class DiscountService
    {
        public static decimal ApplyDiscount(Product product)
        {
            if (DateTime.UtcNow.Subtract(product.CreatedAt).TotalDays > 15)
            {
                return product.Price * 0.9m;
            }
            return product.Price;
        }
    }
}