using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Models
{
    public class Book
    {
        public int BookId { get; set; }
        [MaxLength(50)]
        public string Title { get; set; }
        [MaxLength(20)]
        public string? Genre { get; set; }
        public int Year { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public ICollection<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public override string ToString()
        {
            return $"{BookId}     {Title}     {Genre}     {Year}     {AuthorId}\n";
        }
    }


}
