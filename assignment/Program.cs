namespace assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("001" , "Journey To Love" , ["Ahmed" , "Amr"] , new DateTime(2004 , 3 , 9) , 500),
                new Book("002" , "Atomic Habits" , ["Ali" , "Mona"] , new DateTime(2010 , 2 , 8) , 900),
                new Book("003" , "Where To Go" , ["Abdo" , "Youssef"] , new DateTime(2025 , 8 ,3) , 2100),
            };

            foreach (var item in books)
            {
                Console.WriteLine(item);
            }

            #region a. User Defined Delegate Datatype

            ProcessBookFuncDelegate process01 = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks01(books, process01);

            LibraryEngine.ProcessBooks01(books, BookFunctions.GetAutors);

            LibraryEngine.ProcessBooks01(books, BookFunctions.GetPrice);

            #endregion

            #region b. BCL Delegates

            Func<Book , string> process02 = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(books, process02);

            LibraryEngine.ProcessBooks(books, BookFunctions.GetAutors);

            LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

            #endregion

            #region c. Anonymous Method (GetISBN)

            LibraryEngine.ProcessBooks(books, delegate (Book b) { return $"ISBN = {b.ISBN}"; }); 

            #endregion

            #region d. Lambda Expression (GetPublicationDate)

            LibraryEngine.ProcessBooks(books, b => $"Publication Date = {b.PublicationDate}" );


            #endregion
        }
    }
}
