
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal delegate string ProcessBookFuncDelegate(Book B);
    internal static class LibraryEngine
    {
        // User Defined Delegate Datatype
        public static void ProcessBooks01(List<Book> bList, ProcessBookFuncDelegate fPrt)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPrt(B));
            }
        }

        // Built In Func
        public static void ProcessBooks(List<Book> bList, Func<Book , string> fPrt)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPrt(B));
            }
        }


    }
}
