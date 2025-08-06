using EntityFrameworkTask.Context;
using EntityFrameworkTask.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EntityFrameworkTask.Queries
{
    public static class Query
    {
        private static ApplicationDbContext _context = new ApplicationDbContext();
        public static void ListAllOverdueBooksAndBorrowers()
        {
            var Query1 = _context.BorrowedBooks
                .Where(x => x.ReturnDate > x.DueDate)
                .Select(x => new { x.Book.Title, x.Barrower.Name });
            foreach (var item in Query1)
            {
                Console.WriteLine($"Book: {item.Title}, Borrower: {item.Name}");
            }

        }
        public static void Top3BooksByAveragerRating()
        {
            var Query = _context.Books
                .Select(book => new
                {
                    BookTitle = book.Title,
                    AverageRating = book.Reviews.Any() ? book.Reviews.Average(r => r.Rating) : 0
                })
                .OrderByDescending(x => x.AverageRating)
                .Take(3)
                .ToList();
            foreach (var item in Query)
            {
                Console.WriteLine($"BookTitle: {item.BookTitle}, Average: {Math.Round(item.AverageRating,2)}\n");
            }

        }
        public static void ListAllBooksByGenreAndAuthor()
        {
            var Query = _context.Books.Select(x => new { AuthorName = x.Author.Name, x.Genre });
            foreach (var item in Query)
            {
                Console.WriteLine($"author: {item.AuthorName}, Genere: {item.Genre}\n");
            }

        }
        public static void ListBorrowersWhoHaveNeverReturnedABookIate()
        {
            var Query1 = _context.BorrowedBooks
               .Where(x => x.ReturnDate <= x.DueDate)
               .Select(x =>  x.Barrower.Name );
            foreach (var item in Query1)
            {
                Console.WriteLine($" Borrower: {item}");
            }
        }
        public static void ListReviewsForABookIncludingReviewerNameAndRating()
        {
            var Query = _context.Reviews.Select(x => new { BookName=x.Book.Title ,ReviewerName = x.Borrower.Name, Rate = Math.Round(Convert.ToDouble(x.Rating),2) });
            foreach (var item in Query)
            {
                Console.WriteLine($"book: {item.BookName} --- Reviewer: {item.ReviewerName} --- Rate: {item.Rate}");
            }
        }
        public static void BooksNeverBorrowed()
        {
            var Query = _context.Books.Where(x => !x.BorrowedBooks.Any());
            foreach (var item in Query)
            {
                Console.WriteLine($"Book title : {item.Title}");
            }
           
        }
        public static void BooksWithNoRreviews()
        {
            var Query = _context.Books.Where(x=> !x.Reviews.Any());
            foreach (var item in Query)
            {
                Console.WriteLine($"Book title : {item.Title}");
            }
        }
        public static void AverageRatingForEachGenre()
        {
            var Query = _context.Books
                .Where(b => b.Reviews.Any())
                .GroupBy(b => b.Genre)
                .Select(g => new
                {
                    Genre = g.Key,
                    AverageRating = Math.Round(
                        g.SelectMany(b => b.Reviews).Average(r => r.Rating), 2)
                });
            foreach (var item in Query)
            {
                Console.WriteLine($"Genre: {item.Genre} --- AverageRating: {item.AverageRating}");
            }

        }
        public static void BorrowersWhoReviewedMoreThan3Books()
        {
            var Query = _context.Reviews
                .GroupBy(r => r.Borrower)
                .Where(g => g.Count() > 3)
                .Select(g => new
                {
                    BorrowerName = g.Key.Name,
                    ReviewCount = g.Count()
                });
            foreach (var item in Query)
            {
                Console.WriteLine($"Borrower: {item.BorrowerName} --- Number of Reviews: {item.ReviewCount}");
            }

        }
        public static void BooksBorrowedMostTimesInTheLastYear()
        {
            var YearAgo = DateOnly.FromDateTime(DateTime.Today.AddYears(-1));

            var query = _context.BorrowedBooks
                .Where(b => b.BarrowedDate >= YearAgo)
                .GroupBy(b => b.Book)
                .Select(g => new
                {
                    BookTitle = g.Key.Title,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount);
            foreach (var item in query)
            {
                Console.WriteLine($"book title : {item.BookTitle} --- Number of borrow: {item.BorrowCount}");
            }


        }
        public static void FindAuthorWithTheMostBooksInTheLibrary()
        {
            var Author = _context.Books
                .GroupBy(b => b.Author)
                .Select(g => new
                {
                    AuthorName = g.Key.Name,
                    BookCount = g.Count()
                })
                .OrderByDescending(x => x.BookCount)
                .FirstOrDefault();
            Console.WriteLine($"Author name : {Author.AuthorName} --- number of books {Author.BookCount}");

        }
        public static void ListAuthorsWhoseBooksHaveNeverBeenReviewed()
        {
            var Query = _context.Authors
                .Where(author => author.Books.All(book => !book.Reviews.Any()))
                .Select(x => x.Name);
            foreach (var item in Query)
            {
                Console.WriteLine($"Author: {item}");
            }

        }

    }
}
