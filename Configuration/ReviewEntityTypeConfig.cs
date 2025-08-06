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
    public class ReviewEntityTypeConfig : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasOne(b => b.Book)
                .WithMany(r => r.Reviews)
                .HasForeignKey(b => b.BookId);

            builder.HasOne(br => br.Borrower)
                .WithMany(r => r.Reviews)
                .HasForeignKey(br=>br.BorrowerId);
        }
    }
}
