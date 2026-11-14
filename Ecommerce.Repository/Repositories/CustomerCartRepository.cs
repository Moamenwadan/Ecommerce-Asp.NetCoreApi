using Ecommerce.Core.Repositories.Contruct;
using Ecommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using StackExchange.Redis;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace Ecommerce.Repository.Repositories
{
    public class CustomerCartRepository : ICustomerCartRepository
    {
        private readonly IDatabase _redis;
        public CustomerCartRepository(IConnectionMultiplexer redis)
        {
            _redis = redis.GetDatabase();
        }
        public async Task<CustomerCart?> GetCart(string CartId)
        {
            var Cart = await _redis.StringGetAsync(CartId);
            return Cart.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerCart>(Cart.ToString());
        }
        public async Task<CustomerCart?> CreateUpdateCart(CustomerCart Cart)
        {
            var NewCart = await _redis.StringSetAsync(Cart.Id, JsonSerializer.Serialize(Cart), TimeSpan.FromDays(10));
            var CurrentCart = await _redis.StringGetAsync(Cart.Id);
            return JsonSerializer.Deserialize<CustomerCart>(CurrentCart.ToString());
        }

        public async Task<bool> DeleteCart(string CartId)
        {
            var Cart =await _redis.KeyDeleteAsync(CartId);
            return Cart; // this will be false or true
        }

    }
}
