using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class RegistrationDTO
    {

        [Required(ErrorMessage = "Full Name required")]
        [MinLength(3 , ErrorMessage = "Minimum length is 3")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password required")]
        [MinLength(6 , ErrorMessage = "Minimum length is 6")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password required")]
        [MinLength(6, ErrorMessage = "Minimum length is 6")]
        [Compare("Password" , ErrorMessage = "Password is not the same")]
        public string ConfirmPassword { get; set; }
        public bool IsAgree { get; set; }
    }
}