using System.Collections.Generic;

namespace FoodPickUpSystem.Data
{
    public static class CartManager
    {
        public static List<string> CartItems { get; } = new List<string>();

        public static void AddItem(string item)
        {
            CartItems.Add(item);
        }

        public static void RemoveItem(string item)
        {
            CartItems.Remove(item);
        }

        public static void ClearCart()
        {
            CartItems.Clear();
        }
    }
}
