using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LMS.DAL.Extend;

namespace LMS.DAL.Entities
{
    [Table("Borrow")]
    public class Borrow : BaseEntity
    {
        public DateTime? ReturnDate { get; set; }

        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
