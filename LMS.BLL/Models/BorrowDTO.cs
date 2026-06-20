using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LMS.DAL.Entities;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Http;

namespace LMS.BLL.Models
{
    public class BorrowDTO : BaseEntityDTO
    {
        [Required]
        public DateTime? ReturnDate { get; set; }

        public string UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
    }
}
