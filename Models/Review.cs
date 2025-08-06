using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Models
{
    public class Review
    {
        public int ReviewId { get; set; }
        public int BookId { get; set; }
        public int BorrowerId { get; set; }
        public double Rating {  get; set; }
        public DateOnly ReviewDate { get; set; }
        [MaxLength(100)]
        public string? Comment { get; set; }
        public Book Book { get; set; }
        public Borrower Borrower { get; set; }
    }
}
