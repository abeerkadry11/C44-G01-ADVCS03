using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal class Book
    {
        public string ISBN { get; set; }

        public string Title { get; set; }

        public string[] Authors { get; set; }

        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string iSBN, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Code For Book: {ISBN}");
            sb.AppendLine($"Title: {Title}");
            sb.Append($"Autors: ");
            foreach (var item in Authors) sb.Append($"{item} ");
            sb.AppendLine($"\nPublication Date {PublicationDate}");
            sb.AppendLine($"Price = {Price}");
            return sb.ToString();
        }

    }
}
