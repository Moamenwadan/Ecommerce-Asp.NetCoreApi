using Ecommerce.Core.DTOS.CategoryDTOS;
using Ecommerce.Core.DTOS.ProductTypesDTOS;
using System;
using System.Collections.Generic;
using System.Text;
using static Ecommerce.Core.DTOS.CategoryDTOS.CreateUpdateCategoryDto;

namespace Ecommerce.Core.Services.Contruct
{
    public interface ICategoryService
    {
       Task<IEnumerable<CategoryDto>> GetAllCategoryAsync();

        Task<CategoryDto> GetCategoryById(int id);

        Task<IEnumerable<ProductTypeDto>> GetTypesByCategoryIdAsync(int categoryId);


       

       Task<CategoryDto> CreateCateogry(CreateCategoryDto Entity);

    }
}
