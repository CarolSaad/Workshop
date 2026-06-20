using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class ResetPasswordDTO
    {

        [Required(ErrorMessage = "Password required")]
        [MinLength(6, ErrorMessage = "Minimum length is 6")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password required")]
        [MinLength(6, ErrorMessage = "Minimum length is 6")]
        [Compare("Password", ErrorMessage = "password is not the same")]
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }

    }
}
