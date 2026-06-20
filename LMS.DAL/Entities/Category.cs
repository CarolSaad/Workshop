using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Entities
{
    [Table("BookCategory")]
    public class Category : BaseEntity
    {
        
        [StringLength(50), Required]
        public string Name { get; set; }

        [StringLength(50), Required]
        public string Description { get; set; }
    }
}
