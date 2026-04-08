
namespace Collections
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PageCount { get; set; }
        public double Price { get; set; }
        public int StockCount { get; set; }
        public Genre Genre { get; set; }

        public DateTime CreatedAt { get; set; }

        private static int idBook =35;

        public Book( string title, string author, int pageCount, double price, int stockCount)
        {
            Id = ++idBook;
            Title = title;
            Author = author;
            PageCount = pageCount;
            Price = price;
            StockCount = stockCount;
            CreatedAt = DateTime.Now;
        }

    }
}
