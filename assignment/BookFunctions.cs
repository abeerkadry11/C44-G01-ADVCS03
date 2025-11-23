using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal static class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            if (B is not null)
            {
                return $"Titles Of Book: {B.Title}";
            }
            return " ";
        }
        public static string GetAutors(Book B)
        {
            StringBuilder sb = new StringBuilder();
            if (B is not null)
            {
                sb.Append($"Autors: ");
                foreach (var item in B.Authors) sb.Append($"{item} ");
            }
            return sb.ToString();
        }

        public static string GetPrice(Book B)
        {
            if (B is not null)
            {
                return $"Price {B.Price}";
            }
            return " ";
        }

    }
}
