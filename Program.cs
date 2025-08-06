using EntityFrameworkTask.Context;
using EntityFrameworkTask.CRUD;
using EntityFrameworkTask.Interfaces;
using EntityFrameworkTask.Models;
using EntityFrameworkTask.Queries;

namespace EntityFrameworkTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            
            var _context = new ApplicationDbContext();  
            IRepository<Book> bookRepository = new Repository<Book>(_context);
            IRepository<Author> authorRepository = new Repository<Author>(_context);
            IRepository<Borrower> borrowerRepository = new Repository<Borrower>(_context);
            IRepository<BorrowedBook> borrowedBookRepository = new Repository<BorrowedBook>(_context);


            while (true)
            {
                Console.WriteLine("Choose :\n[1] Books\n[2] Author\n[3] Borrower\n[4] BoorroweBook\n[5] Queries\n=> ");
                if (int.TryParse(Console.ReadLine(), out int input))
                {
                    switch(input)
                    {
                        case 1:
                            CRUDMethods.BookCRUD(bookRepository); break;
                        case 2:
                            CRUDMethods.AuthorCRUD(authorRepository); break;
                        case 3:
                            CRUDMethods.BorrowerCRUD(borrowerRepository); break;
                        case 4:
                            CRUDMethods.BoorroweBookCRUD(borrowedBookRepository); break;
                        case 5:
                            QueryMenu.queryMenu();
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
}
