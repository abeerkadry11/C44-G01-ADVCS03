using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example01
{
    internal static class StringFunctions
    {
        public static int GetCountOfUpperCase(string? str)
        {
            int count = 0;
            // if(str is not null && str.Length > 0)
            // It Could Be white Space "     "
            if(!string.IsNullOrWhiteSpace(str))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsUpper(str[i])) count++;
                }

            }
            Console.WriteLine("Hello From Upper");
            return count;
        }
        public static int GetCountOfLowerCase(string? str)
        {
            int count = 0;
            if(!string.IsNullOrWhiteSpace(str))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsLower(str[i])) count++;
                }

            }
            Console.WriteLine("Hello From Lower");
            return count;
        }
    }
}
