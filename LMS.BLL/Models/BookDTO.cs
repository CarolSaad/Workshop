using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace LMS.BLL.Models
{
    public class BookDTO : BaseEntityDTO
    {
        [StringLength(50, ErrorMessage = "Maximum length is 50")]
        [Required(ErrorMessage = "Category name is required")]
        [MinLength(3, ErrorMessage = "Minimum length is 3")]
        public string Title { get; set; }

        [StringLength(50, ErrorMessage = "Maximum length is 50")]
        [Required(ErrorMessage = "Category description is required")]
        [MinLength(3, ErrorMessage = "Minimum length is 3")]
        public string Author { get; set; }
        public int Rate { get; set; }
        public string? ImageName { get; set; }
        public IFormFile? Image { get; set; }
        public int CategoryId { get; set; }
        public CategoryDTO? Category { get; set; }
    }
}
