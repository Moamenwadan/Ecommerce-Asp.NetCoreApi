using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecommerce.Core.DTOS.CategoryDTOS
{
    public class CreateUpdateCategoryDto
    {
        public class CreateCategoryDto
        {
            [Required(ErrorMessage = "Category name is required")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
            public string Name { get; set; }
        }

        public class UpdateCategoryDto
        {
            [Required(ErrorMessage = "Category name is required")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
            public string Name { get; set; }
        }
    }
}
