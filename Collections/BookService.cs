

namespace Collections
{
    internal class BookService : IBookService
    {
        private  static List<Book> books = new List<Book>();

        public void Add(Book book)
        {
            bool isExist = books.Any(b => b.Title == book.Title && b.Author == book.Author);

            if (isExist)
            {
                Console.WriteLine($"Bu  {book.Title}kitap zaten mevcut.");
                return;
            }
            books.Add(book);
        }
        public Book? GetById(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

    }
}
