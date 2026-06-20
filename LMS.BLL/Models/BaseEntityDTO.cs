using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Models
{
    public class BaseEntityDTO
    {
        public BaseEntityDTO()
        {
            IsActive = true;
            CreatedOn = DateTime.Now;
        }

        public int Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
