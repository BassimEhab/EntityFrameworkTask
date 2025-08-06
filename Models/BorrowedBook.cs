using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Models
{
    public class BorrowedBook
    {
        public int BorrowedBookId { get; set; }
        public int BookId { get; set; }
        public int BarrowerId { get; set; }
        public DateOnly DueDate{ get; set; }    
        public DateOnly BarrowedDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public Book Book { get; set; }
        public Borrower Barrower { get; set; }
        public override string ToString()
        {
            return $"[{BorrowedBookId}]   {BookId}   {BarrowerId}   {DueDate}   {BarrowedDate}" +
                $"{ReturnDate}";
        }
    }
}
