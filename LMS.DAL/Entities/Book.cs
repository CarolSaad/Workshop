using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Entities
{
    [Table("Books")]
    public class Book : BaseEntity
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        public int Rate { get; set; }
        public string? ImageName { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
