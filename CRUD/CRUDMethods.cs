using EntityFrameworkTask.Interfaces;
using EntityFrameworkTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkTask.CRUD
{
    public static class CRUDMethods
    {
        public static void BookCRUD(IRepository<Book> bookRepository)
        {
            Console.WriteLine("Choose :\n[1] List all\n[2] Add\n[3] Delete\n[4] update\n=> ");
            if (int.TryParse(Console.ReadLine(), out int input))
            {
                switch (input)
                {
                    case 1:
                        var Books = bookRepository.GetAll();
                        Console.WriteLine("id     Title     genre     Year     author_id");
                        foreach (var book in Books)
                        {
                            Console.WriteLine(book);
                        }
                        break;
                    case 2:
                        Console.Write("Title: ");
                        string title = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(title))
                        {
                            Console.WriteLine("you must write title ! ");
                            break;
                        }
                        Console.Write("Year: ");
                        if (!int.TryParse(Console.ReadLine(), out int year))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        Console.Write("author id : ");
                        if (!int.TryParse(Console.ReadLine(), out int authorId))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        Console.Write("genre: ");
                        string? genre = Console.ReadLine();
                        var Nbook = new Book()
                        {
                            Title = title,
                            Year = year,
                            AuthorId = authorId,
                            Genre = genre
                        };
                        bookRepository.Add(Nbook);
                        bookRepository.save();
                        break;
                    case 3:
                        Console.Write("Enter the Id of the book : ");
                        if (!int.TryParse(Console.ReadLine(), out int choice))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        bookRepository.Delete(choice);
                        bookRepository.save();
                        break;
                    case 4:
                        Console.Write("Enter the Id : ");
                        if (!int.TryParse(Console.ReadLine(), out int UId))
                        {
                            Console.WriteLine("Invalid Input");
                            break;
                        }
                        Console.Write("new Title: ");
                        string Utitle = Console.ReadLine();
                        Console.Write("Year: ");
                        if (!int.TryParse(Console.ReadLine(), out int Uyear))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        Console.Write("author id : ");
                        if (!int.TryParse(Console.ReadLine(), out int UauthorId))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        Console.Write("genre: ");
                        string? Ugenre = Console.ReadLine();
                        var Ubook = new Book()
                        {
                            Title = Utitle,
                            Year = Uyear,
                            AuthorId = UauthorId,
                            Genre = Ugenre
                        };
                        bookRepository.Update(Ubook);
                        bookRepository.save();
                        break;
                }

            }
            else
            {
                Console.WriteLine("Wrong input!\n\n");
            }
        }
        public static void AuthorCRUD(IRepository<Author> AuthorRepository)
       {
           Console.WriteLine("Choose :\n[1] List all\n[2] Add\n[3] Delete\n[4] update\n=> ");
           if (int.TryParse(Console.ReadLine(), out int input))
           {
               switch (input)
               {
                   case 1:
                       var Authors = AuthorRepository.GetAll();
                       foreach (var author in Authors)
                       {
                           Console.WriteLine(author);
                       }
                       break;
                   case 2:
                       Console.Write("Name: ");
                       string name= Console.ReadLine();
                       if (string.IsNullOrWhiteSpace(name))
                       {
                           Console.WriteLine("you must write Name ! ");
                           break;
                       }
                       Console.Write("Birth Date(in this form 2003-03-03): ");
                       if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly birthdate))
                       {
                           Console.WriteLine("Invalid Input :");
                           break;
                       }
                       var Nauthor = new Author()
                       {
                           Name = name,
                           BirthDate = birthdate,
                       };
                       AuthorRepository.Add(Nauthor);
                       AuthorRepository.save();
                       break;
                   case 3:
                       Console.Write("Enter the Id of the author : ");
                       if (!int.TryParse(Console.ReadLine(), out int choice))
                       {
                           Console.WriteLine("Invalid input!");
                           break;
                       }
                       AuthorRepository.Delete(choice);
                       AuthorRepository.save();
                       break;
                   case 4:
                       Console.Write("Enter the author Id : ");
                       if (!int.TryParse(Console.ReadLine(), out int UId))
                       {
                           Console.WriteLine("Invalid Input");
                           break;
                       }
                       Console.Write("new Name: ");
                       string Uname = Console.ReadLine();
                       Console.Write("new Birth of date: ");
                       if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly UbirthOfDate))
                       {
                           Console.WriteLine("Invalid Input :");
                           break;
                       }
                       var Uauthor = new Author()
                       {
                           AuthorId = UId,
                           Name = Uname,
                           BirthDate=UbirthOfDate,
                       };
                       AuthorRepository.Update(Uauthor);
                       AuthorRepository.save();
                       break;
               }

           }
           else
           {
               Console.WriteLine("Wrong input!\n\n");
           }
       }
        public static void BorrowerCRUD(IRepository<Borrower> borrowerRepository)
        {
            Console.WriteLine("Choose :\n[1] List all\n[2] Add\n[3] Delete\n[4] update\n=> ");
            if (int.TryParse(Console.ReadLine(), out int input))
            {
                switch (input)
                {
                    case 1:
                        var Borrowers = borrowerRepository.GetAll();
                        foreach (var borrwer in Borrowers)
                        {
                            Console.WriteLine(borrwer);
                        }
                        break;
                    case 2:
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("you must write Name ! ");
                            break;
                        }
                        Console.Write("Email: ");
                        string email = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(email))
                        {
                            Console.WriteLine("you must write Email ! ");
                            break;
                        }
                        var NBorrower = new Borrower()
                        {
                            Name = name,
                            Email = email,
                        };
                        borrowerRepository.Add(NBorrower);
                        borrowerRepository.save();
                        break;
                    case 3:
                        Console.Write("Enter the Id of the borrower : ");
                        if (!int.TryParse(Console.ReadLine(), out int choice))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        borrowerRepository.Delete(choice);
                        borrowerRepository.save();
                        break;
                    case 4:
                        Console.Write("Enter the borrower Id : ");
                        if (!int.TryParse(Console.ReadLine(), out int UId))
                        {
                            Console.WriteLine("Invalid Input");
                            break;
                        }
                        Console.Write("new Name: ");
                        string Uname = Console.ReadLine();
                        Console.Write("new Email: ");
                        string UEmail = Console.ReadLine();
                        var UBorrower = new Borrower()
                        {
                            BorrowerId= UId,
                            Name = Uname,
                            Email = UEmail,
                        };
                        borrowerRepository.Update(UBorrower);
                        borrowerRepository.save();
                        break;
                }

            }
            else
            {
                Console.WriteLine("Wrong input!\n\n");
            }
        }
        public static void BoorroweBookCRUD(IRepository<BorrowedBook> borrowedBookRepository)
        {
            /*
             * BookId
            BarrowerId
            DueDate
            BarrowedDate
            ReturnDate
             */
            Console.WriteLine("Choose :\n[1] List all\n[2] Add\n[3] Delete\n[4] update\n=> ");
            if (int.TryParse(Console.ReadLine(), out int input))
            {
                switch (input)
                {
                    case 1:
                        var BorrowedBooks = borrowedBookRepository.GetAll();
                        foreach (var borrwedBook in BorrowedBooks)
                        {
                            Console.WriteLine(borrwedBook);
                        }
                        break;
                    case 2:
                        Console.Write("Book Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        Console.Write("Barrower Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int barrowerId))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        Console.Write("Due Date(in this form 2003-03-03): ");
                        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly dueDate))
                        {
                            Console.WriteLine("Invalid Input !");
                            break;
                        }
                        Console.Write("Barrowed Date(in this form 2003-03-03): ");
                        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly barrowedDate))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        Console.Write("Return Date(in this form 2003-03-03): ");
                        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly returnDate))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        var NBorrwedBook= new BorrowedBook()
                        {
                            BookId = bookId,
                            BarrowerId = barrowerId,
                            BarrowedDate = barrowedDate,
                            DueDate = dueDate,
                            ReturnDate = returnDate,
                        };
                        borrowedBookRepository.Add(NBorrwedBook);
                        borrowedBookRepository.save();
                        break;
                    case 3:
                        Console.Write("Enter the Id of the borrowed Book : ");
                        if (!int.TryParse(Console.ReadLine(), out int choice))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        borrowedBookRepository.Delete(choice);
                        borrowedBookRepository.save();
                        break;
                    case 4:
                        Console.Write("Enter the borrowed book Id : ");
                        if (!int.TryParse(Console.ReadLine(), out int UId))
                        {
                            Console.WriteLine("Invalid Input");
                            break;
                        }
                        Console.Write("Updated Book Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int UbookId))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        Console.Write("Updated Barrower Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int UbarrowerId))
                        {
                            Console.WriteLine("Invalid input!");
                            break;
                        }
                        Console.Write("Updated Due Date(in this form 2003-03-03): ");
                        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly UdueDate))
                        {
                            Console.WriteLine("Invalid Input !");
                            break;
                        }
                        Console.Write("Updated Barrowed Date(in this form 2003-03-03): ");
                        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly UbarrowedDate))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        Console.Write("Updated Return Date(in this form 2003-03-03): ");
                        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly UreturnDate))
                        {
                            Console.WriteLine("Invalid Input :");
                            break;
                        }
                        var UBorrwedBook = new BorrowedBook()
                        {
                            BookId = UbookId,
                            BarrowerId = UbarrowerId,
                            BarrowedDate = UbarrowedDate,
                            DueDate = UdueDate,
                            ReturnDate = UreturnDate,
                        };
                        borrowedBookRepository.Update(UBorrwedBook);
                        borrowedBookRepository.save();
                        break;
                }

            }
            else
            {
                Console.WriteLine("Wrong input!\n\n");
            }
        }
    }
}
