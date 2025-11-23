using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Example02
{
    //// Non Generic
    //public delegate bool SortingStrategyFuncDelegate(int x, int y);
    // Generic Delegate
    //public delegate bool SortingStrategyFuncDelegate<T>(T x, T y);

    // More Generic 
    public delegate TResult SortingStrategyFuncDelegate<in T1, in T2, out TResult>(T1 x, T2 y);
    internal static class SortingAlgorithm<T>
    {
        #region Without Delegate
        //public static void BubbleSort(int[]? arr)
        //{
        //    if(arr is not null && arr.Length > 0)
        //    {
        //        for(int i = 0; i < arr.Length; i++)
        //        {
        //            for(int j = 0; j < arr.Length - 1 - i; j++)
        //            {
        //                if (arr[j] > arr[j + 1])
        //                    // Let User Choose Sorting Strategy At RunTime
        //                    // Strategy Pattern
        //                    Swap(ref arr[j], ref arr[j+1]);
        //            }    
        //        }
        //    }
        //}
        //public static void BubbleSortDesc(int[]? arr)
        //{
        //    if(arr is not null && arr.Length > 0)
        //    {
        //        for(int i = 0; i < arr.Length; i++)
        //        {
        //            for(int j = 0; j < arr.Length - 1 - i; j++)
        //            {
        //                if (arr[j] < arr[j + 1])
        //                    Swap(ref arr[j], ref arr[j+1]);
        //            }    
        //        }
        //    }
        //} 
        #endregion

        #region With Delegate Non Generic
        //public static void BubbleSort(int[]? arr, SortingStrategyFuncDelegate sortingStrategy)
        //{
        //    if (arr is not null && arr.Length > 0 && sortingStrategy is not null)
        //    {
        //        for (int i = 0; i < arr.Length; i++)
        //        {
        //            for (int j = 0; j < arr.Length - 1 - i; j++)
        //            {
        //                // Let User Choose Sorting Strategy At RunTime
        //                // Strategy Pattern
        //                if (sortingStrategy.Invoke(arr[j] , arr[j+1]))
        //                Swap(ref arr[j], ref arr[j + 1]);
        //            }
        //        }
        //    }
        //}

        //private static void Swap(ref int v1, ref int v2)
        //{
        //    int temp = v1;
        //    v1 = v2;
        //    v2 = temp;
        //} 
        #endregion

        public static void BubbleSort(T[]? arr, SortingStrategyFuncDelegate<T, T, bool>? sortingStrategy)
        {
            if (arr is not null && arr.Length > 0 && sortingStrategy is not null)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    for (int j = 0; j < arr.Length - 1 - i; j++)
                    {
                        // Let User Choose Sorting Strategy At RunTime
                        // Strategy Pattern
                        if (sortingStrategy.Invoke(arr[j], arr[j + 1]))
                            Swap(ref arr[j], ref arr[j + 1]);
                    }
                }
            }
        }

        private static void Swap(ref T v1, ref T v2)
        {
            T temp = v1;
            v1 = v2;
            v2 = temp;
        }
    }
}
