using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Email required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password required")]
        [MinLength(6, ErrorMessage = "Minimum length is 6")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }

    }
}
