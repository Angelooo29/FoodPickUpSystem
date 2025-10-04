using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodPickUpSystem.Models
{
    public static class CartStorage
    {
        public static List<CartItem> Cart { get; } = new List<CartItem>();
    }
}
