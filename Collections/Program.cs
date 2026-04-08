using System;
using System.Threading.Channels;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBookService bookService = new BookService();

            Book book1 = new Book("C# Programming", "Anders Hejlsberg", 500, 50.0, 10);
            book1.Genre = Genre.Programming; 

            bookService.Add(book1);
            Console.WriteLine($"{book1.Title} ugurla elave edildi! (Author: {book1.Author})");
            Console.WriteLine($"Kitabin id: {book1.Id}");


            book1.ApplyDiscount(10); 
            Console.WriteLine($"Endirimli qiymet: {book1.Price} AZN");
            Console.WriteLine($"Stokdadirmi?: {book1.IsInStock()}");

            Console.WriteLine("-------------------------");
  
            try
            {
                Book book2 = new Book("C# Programming", "Basqa Muellif", 300, 40.0, 5);
                bookService.Add(book2); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }
        }
    }
}