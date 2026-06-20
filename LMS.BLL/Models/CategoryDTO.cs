using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class CategoryDTO : BaseEntityDTO
    {
        [StringLength(50,ErrorMessage = "Maximum length is 50")]
        [Required(ErrorMessage = "Category name is required")]
        [MinLength(3,ErrorMessage = "Minimum length is 3")]
        public string Name { get; set; }

        [StringLength(300, ErrorMessage = "Maximum length is 300")]
        [Required(ErrorMessage = "Category description is required")]
        [MinLength(3, ErrorMessage = "Minimum length is 3")]
        public string Description { get; set; }
    }
}
