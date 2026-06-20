using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace LMS.DAL.Extend
{
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole()
        {
            IsActive = true;
        }
        public bool IsActive { get; set; }

        [StringLength(50, ErrorMessage = "Maximum length is 50")]
        [Required(ErrorMessage = "Role name is required")]
        [MinLength(3, ErrorMessage = "Minimum length is 3")]
        public override string? Name { get => base.Name; set => base.Name = value; }
    }
}
