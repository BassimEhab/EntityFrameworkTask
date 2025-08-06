using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.Queries
{
    public static class QueryMenu
    {
        public static void queryMenu()
        {
            Console.WriteLine("Choose :" +
                "\n[1] List all overdue books and borrowers." +
                "\n[2] List top 3 books by average rating." +
                "\n[3]  List all books by genre and author." +
                "\n[4]  List borrowers who have never returned a book late." +
                "\n[5]  List reviews for a book, including reviewer name and rating." +
                "\n[6]  Books never borrowed" +
                "\n[7] Books with no reviews" +
                "\n[8] Average rating for each genre" +
                "\n[9] Borrowers who reviewed more than 3 books" +
                "\n[10] Books borrowed most times in the last year" +
                "\n[11] Find author with the most books in the library." +
                "\n[12]  List authors whose books have never been reviewed." +
                "\n=> ");
            if (int.TryParse(Console.ReadLine(), out int input))
            {
                switch (input)
                {
                    case 1:
                        Query.ListAllOverdueBooksAndBorrowers();
                        break;
                    case 2:
                        Query.Top3BooksByAveragerRating();
                        break;
                    case 3:
                        Query.ListAllBooksByGenreAndAuthor();
                    break;
                    case 4:
                        Query.ListBorrowersWhoHaveNeverReturnedABookIate();
                        break;
                    case 5:
                        Query.ListReviewsForABookIncludingReviewerNameAndRating();
                        break;
                    case 6:
                        Query.BooksNeverBorrowed();
                        break;
                    case 7:
                        Query.BooksWithNoRreviews();
                        break;
                    case 8:
                        Query.AverageRatingForEachGenre();
                        break;
                    case 9:
                        Query.BorrowersWhoReviewedMoreThan3Books();
                        break;
                    case 10:
                        Query.BooksBorrowedMostTimesInTheLastYear();
                        break;
                    case 11:
                        Query.FindAuthorWithTheMostBooksInTheLibrary();
                        break;
                    case 12:
                        Query.ListAuthorsWhoseBooksHaveNeverBeenReviewed();
                        break;
                }
            }
            else
            {
                Console.WriteLine("Wrong Input");
            }
        }
    }
}
