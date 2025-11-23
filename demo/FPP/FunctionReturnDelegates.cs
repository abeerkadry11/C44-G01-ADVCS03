using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.FPP
{
    internal static class FunctionReturnDelegates
    {
        //public static void Print()
        //{
        //    Console.WriteLine("Hello Route");
        //}
        public static Action DelegateAction()
        {
            return delegate () { Console.WriteLine("Hello Route"); };
        }

        //public static bool CheckPosistive(int X)
        //{
        //    return X > 0;
        //}

        public static Predicate<int> DelegatePredict()
        {
            return X => X > 0;
        }

        //public static string ConvertToString(char[] chars)
        //{
        //    return new string(chars);
        //}

        public static Func<char[], string> DelegateFunc()
        {
            return chars => new string(chars);
        }


    }
}
