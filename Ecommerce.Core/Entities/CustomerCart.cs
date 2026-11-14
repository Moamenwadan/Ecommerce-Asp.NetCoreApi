using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Core.Entities
{
    public class CustomerCart
    {
        public string Id { get; set; }

        public List<CartItem> Items { get; set; } = new List<CartItem>();


    }
}
