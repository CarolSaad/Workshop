using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace LMS.DAL.Extend
{
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            IsActive = true;
        }
        public bool IsActive { get; set; }
        public bool IsAgree { get; set; }
    }
}
