using System;

namespace FoodPickUpSystem.Models
{
    public class CartItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }

        public CartItem()
        {
            Name = string.Empty;
            Price = 0;
            Quantity = 0;
            ImagePath = string.Empty;
        }
    }
}
