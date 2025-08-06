using EntityFrameworkTask.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Configuration
{
    public class BorrowedBookEntityTypeConfig : IEntityTypeConfiguration<BorrowedBook>
    {
        public void Configure(EntityTypeBuilder<BorrowedBook> builder)
        {
            builder.HasOne(b=>b.Book)
                .WithMany(b=>b.BorrowedBooks)
                .HasForeignKey(b=>b.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(br=>br.Barrower)
                .WithMany(br=>br.BorrowedBooks)
                .HasForeignKey(br=>br.BarrowerId)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
