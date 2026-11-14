using Ecommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Core.DTOS
{
    public class CustomerCartDto
    {
        public string Id { get; set; }

        public List<CartItem> Items { get; set; } = new List<CartItem>();


    }
}
