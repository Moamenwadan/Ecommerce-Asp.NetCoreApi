using Ecommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Core.Repositories.Contruct
{
    public interface ICustomerCartRepository
    {
        Task<CustomerCart?> GetCart(string CartId);
        Task<CustomerCart?> CreateUpdateCart(CustomerCart Cart);

        Task<bool> DeleteCart(string CartId);

    }
}
