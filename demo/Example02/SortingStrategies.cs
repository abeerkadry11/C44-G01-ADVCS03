using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example02
{
    internal static class SortingStrategies
    {
        // Arr[j] ? Arr[j+1]

        // 1
        // Arr[j] > Arr[j+1]

        public static bool SortAsc(int x, int y)
        {
            return x > y;
        }
        public static bool SortAsc(string x, string y)
        {
            return x?.Length > y?.Length;
        }

        // 2
        // Arr[j] < Arr[j+1]

        public static bool SortDesc(int x, int y)
        {
            return x < y;
        }
        public static bool SortDesc(string x, string y)
        {
            return x?.Length < y?.Length;
        }

        //public static bool SortStringAsc(string x , string y)
        //{
        //    return x?.Length > y?.Length;
        //}
        //public static bool SortStringDesc(string x , string y)
        //{
        //    return x?.Length < y?.Length;
        //}

    }
}
