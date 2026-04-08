

namespace Collections
{
    internal static class BookExtensions
    {
        public static bool IsInStock(this Book book)
        {
            return book.StockCount > 0;
        }

        public static void ApplyDiscount(this Book book, double percentage)
        {
            if (percentage  > 0 && percentage <= 100)
            {
                double discountAmount = book.Price * (percentage / 100);
                book.Price -= discountAmount;
            }
            //book.Price -= book.Price * (percentage / 100);
        }
    }
}
