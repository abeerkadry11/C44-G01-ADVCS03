using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example03
{
    // Non Generic
    //public delegate bool FilterListFuncDelegate(int n);
    // Generic
    public delegate bool FilterListFuncDelegate<T>(T n);
    internal static class FilterLists
    {
        #region Without Delegate
        //public static List<int> FindOddNumbers(List<int> numbers)
        //{
        //    List<int> result = new List<int>();
        //    if(numbers is not null && numbers.Count > 0)
        //    {
        //        for (int i = 0; i < numbers.Count; i++)
        //        {
        //            if (numbers[i] % 2 == 1) 
        //                result.Add(numbers[i]);
        //        }
        //    }    
        //    return result;
        //}
        //public static List<int> FindEvenNumbers(List<int> numbers)
        //{
        //    List<int> result = new List<int>();
        //    if(numbers is not null && numbers.Count > 0)
        //    {
        //        for (int i = 0; i < numbers.Count; i++)
        //        {
        //            if (numbers[i] % 2 == 0) 
        //                result.Add(numbers[i]);
        //        }
        //    }    
        //    return result;
        //} 
        #endregion

        #region With Delegate Non Generic
        //public static List<int> FindNumbersBasedOnPassedFilter(List<int> numbers, FilterListFuncDelegate filter)
        //{
        //    List<int> result = new List<int>();
        //    if (numbers is not null && numbers.Count > 0)
        //    {
        //        for (int i = 0; i < numbers.Count; i++)
        //        {
        //            // if(number[i] % 2 == 0)
        //            if (filter(numbers[i]))
        //                result.Add(numbers[i]);
        //        }
        //    }
        //    return result;
        //} 
        #endregion

        public static List<T> FindElements<T>(List<T> Elements, FilterListFuncDelegate<T> filter)
        {
            List<T> result = new List<T>();
            if (Elements is not null && Elements.Count > 0)
            {
                for (int i = 0; i < Elements.Count; i++)
                {
                    if (filter(Elements[i]))
                        result.Add(Elements[i]);
                }
            }
            return result;
        }

    }
}
