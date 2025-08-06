using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Models
{
    public class Borrower
    {
        public int BorrowerId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(50)]
        public string Email{ get; set; }
        public ICollection<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public override string ToString()
        {
            return $"[{BorrowerId}]   {Name}   {Email}\n";
        }
    }
}
