using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example03
{
    internal static class FilterOfLists
    {
        // numbers[i] % 2 == 1
        public static bool CheckOdd(int number)
        {
            return number % 2 ==  1;
        }
        // numbers[i] % 2 == 0
        public static bool CheckEven(int number)
        {
            return number % 2 == 0;
        }
        // numbers[i] % 7 == 0
        public static bool CheckDivisableBy7(int number)
        {
            return number % 7 == 0;
        }
        // numbers[i] % 10 == 0
        public static bool CheckDivisableBy10(int number)
        {
            return number % 10 == 0;
        }

        // Names[i].Length < 4
        public static bool CheckLengthMoreThan4(string str)
        {
            if(string.IsNullOrWhiteSpace(str)) return false;
            return str.Length > 4;
        }

        // Names[i].Length > 4

        public static bool CheckLengthLessThan4(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return false;
            return str.Length < 4;
        }



    }
}
