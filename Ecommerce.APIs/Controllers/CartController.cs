using AutoMapper;
using Ecommerce.APIs.Response;
using Ecommerce.Core.DTOS;
using Ecommerce.Core.Entities;
using Ecommerce.Core.Repositories.Contruct;
using Ecommerce.Repository.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICustomerCartRepository _cutomerCartRepository;
        private readonly IMapper _mapper;

        public CartController(ICustomerCartRepository cutomerCartRepository, IMapper mapper)
        {
            _cutomerCartRepository = cutomerCartRepository;
            _mapper = mapper;

        }
        [HttpGet]
        public async Task<ActionResult<CustomerCart>> Get(string CartId)
        {
            if (string.IsNullOrEmpty(CartId)) return NotFound(new ApiValidationRequest());
          var cart = await _cutomerCartRepository.GetCart(CartId);
            if(cart is null) return BadRequest(new ApiErrorResponse(400, "the Cart dosn't exist"));

            var result = _mapper.Map<CustomerCartDto>(cart);
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<CustomerCartDto>> CreateOrUpdate(CustomerCartDto model)
        {
            if (model is null) return BadRequest(new ApiErrorResponse(400, "Bad Requst: Error occur when Create Cart Because you didn't send Cart Data"));
            var Cart = await _cutomerCartRepository.CreateUpdateCart(_mapper.Map<CustomerCart>( model));
            var result = _mapper.Map<CustomerCartDto>(Cart);

            return Ok(result);
        }
        [HttpDelete]
        public async Task<ActionResult<bool>> Delete(string CartId)
        {
         if (string.IsNullOrEmpty(CartId)) return BadRequest(new ApiValidationRequest());
        return  await _cutomerCartRepository.DeleteCart(CartId);
        
        }

    }
}
