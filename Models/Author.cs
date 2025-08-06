using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public DateOnly BirthDate { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
        public override string ToString()
        {
            return $"[{AuthorId}] {Name} {BirthDate}\n";
        }
    }
}
