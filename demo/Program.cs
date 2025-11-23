using demo.BuiltInDelegateExample;
using demo.Example01;
using demo.Example02;
using demo.Example03;
using demo.FPP;
using demo.ListMethods;
using System;
using System.Text.RegularExpressions;

namespace demo
{
    // Step 0
    public delegate int StringFuncDelegate(string? s);
    // New Delegate [Class]
    // Reference From This Delegate Can Refer To
    // One Function Or More [Pointer To Function]
    // This Function May Be Static or Non Static Function
    // But Theses Functions Must Be With Same Signature Of Delegate 
    // Parameter List - Return Type
    // Regardless Of Function Name And Access Modifier 
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Example 01
            //// Step 01 : Declare For Reference From Delegate 
            //StringFuncDelegate? stringFunc;
            //// refere to default [null]

            //// Step 02 : Initialize Reference From Delegate [Pointer To Method]
            //stringFunc = new StringFuncDelegate(StringFunctions.GetCountOfUpperCase);
            //// Refere To Only Get The Count Of Upper Case
            //stringFunc = StringFunctions.GetCountOfUpperCase; // Syntax Sugar

            //// Step 03 : Use Delegate Reference [Invoke [Call] Method]

            //int? Result = stringFunc.Invoke("RoUtE");
            //Result = stringFunc("RoUtE");
            //Console.WriteLine(Result); // 3

            ////// Refere To Only [Reassign] Get The Count Of Lower Case
            ////stringFunc = StringFunctions.GetCountOfLowerCase; // Create New Object

            //// To Add The New Method To The Old One +=
            //stringFunc += StringFunctions.GetCountOfLowerCase;
            //// Add New Reference For Function 'GetCountOfLowerCase' To Reference From Delegate
            //Result = stringFunc("RoUtE");
            //Console.WriteLine(Result); // 2

            //// To remove A reference Of Method from Reference From Delegate

            //stringFunc -= StringFunctions.GetCountOfUpperCase;
            //if (stringFunc is not null)
            //{
            //    Result = stringFunc("RoUtE");
            //}else
            //{
            //    Result = -1;
            //}    
            //    Console.WriteLine(Result); // 2

            #endregion

            #region Example 02

            //int[] numbers = { 1, 2, 5, 4, 7, 8, 9, 4, 5, 2, 6 };
            #region Without Delegate
            //SortingAlgorithm.BubbleSort(numbers); // ASC Order
            //SortingAlgorithm.BubbleSortDesc(numbers); // Desc Order 
            #endregion

            //// 1
            //SortingAlgorithm<int>.BubbleSort(numbers, SortingStrategies.SortAsc); // ASC Order
            //                                                                      // 1 1 2 2 3 4 5 6 6 8 9 

            //// 2
            //SortingStrategyFuncDelegate<int, int , bool> sortingStrategy = SortingStrategies.SortDesc;
            //SortingAlgorithm<int>.BubbleSort(numbers, sortingStrategy); // Desc Order
            //// 9 8 6 6 5 4 3 2 2 1 1

            //Console.WriteLine("After Sorting");
            //foreach (int item in numbers) Console.Write($"{item} ");


            #endregion

            #region Example 02 With Generic

            //string[] Names = ["omar", "Mohammed", "Salma", "Amr"];
            //SortingAlgorithm<string>.BubbleSort(Names, SortingStrategies.SortAsc); // ASC Order
            //                                                                       // Amr omar Salma Mohammed                                          
            //SortingStrategyFuncDelegate<string, string,bool> sortingStrategy = SortingStrategies.SortDesc;
            //SortingAlgorithm<string>.BubbleSort(Names, sortingStrategy); // Desc Order
            //                                                             // Mohammed Salma omar Amr

            //Console.WriteLine("After Sorting");
            //foreach (string item in Names) Console.Write($"{item} ");

            #endregion

            #region Example 03

            #region Without Delegate
            //List<int> numbers = Enumerable.Range(0, 100).ToList();
            ////foreach (var item in numbers) Console.Write($"{item} ");

            //List<int>  OddNumbers  = FilterLists.FindOddNumbers(numbers);
            ////foreach (var item in OddNumbers) Console.Write($"{item} ");
            //// 1 3 5 7 9 11 13 15 17 19 21 23 25 27 29 31 33 35 37 39 41 43 45 47 49
            //// 51 53 55 57 59 61 63 65 67 69 71 73 75 77 79 81 83 85 87 89 91 93 95 97 99

            //List<int> EvenNumbers = FilterLists.FindEvenNumbers(numbers);
            //foreach (var item in EvenNumbers) Console.Write($"{item} ");
            ////0 2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32 34 36 38 40 42 44 46 48
            ////50 52 54 56 58 60 62 64 66 68 70 72 74 76 78 80 82 84 86 88 90 92 94 96 98 

            #endregion

            #region With Delegate Non Generic
            //List<int> numbers = Enumerable.Range(0, 100).ToList();
            ////foreach (var item in numbers) Console.Write($"{item} ");

            //List<int> OddNumbers = FilterLists.FindNumbersBasedOnPassedFilter(numbers , FilterOfLists.CheckOdd );
            ////foreach (var item in OddNumbers) Console.Write($"{item} ");
            //// 1 3 5 7 9 11 13 15 17 19 21 23 25 27 29 31 33 35 37 39 41 43 45 47 49
            //// 51 53 55 57 59 61 63 65 67 69 71 73 75 77 79 81 83 85 87 89 91 93 95 97 99

            //FilterListFuncDelegate Filter01 = FilterOfLists.CheckEven;
            //List<int> EvenNumbers = FilterLists.FindNumbersBasedOnPassedFilter(numbers, Filter01);
            ////foreach (var item in EvenNumbers) Console.Write($"{item} ");
            ////0 2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32 34 36 38 40 42 44 46 48
            ////50 52 54 56 58 60 62 64 66 68 70 72 74 76 78 80 82 84 86 88 90 92 94 96 98 

            //FilterListFuncDelegate Filter02  = FilterOfLists.CheckDivisableBy7;
            //List<int> NumbersDivisableBy7 = FilterLists.FindNumbersBasedOnPassedFilter(numbers, Filter02);
            //foreach (var item in NumbersDivisableBy7) Console.Write($"{item} ");
            //// 0 7 14 21 28 35 42 49 56 63 70 77 84 91 98 
            #endregion

            //List<int> numbers = Enumerable.Range(0, 100).ToList();
            ////foreach (var item in numbers) Console.Write($"{item} ");

            //List<int> OddNumbers = FilterLists.FindElements<int>(numbers, FilterOfLists.CheckOdd);
            ////foreach (var item in OddNumbers) Console.Write($"{item} ");
            //// 1 3 5 7 9 11 13 15 17 19 21 23 25 27 29 31 33 35 37 39 41 43 45 47 49
            //// 51 53 55 57 59 61 63 65 67 69 71 73 75 77 79 81 83 85 87 89 91 93 95 97 99

            //FilterListFuncDelegate<int> Filter01 = FilterOfLists.CheckEven;
            //List<int> EvenNumbers = FilterLists.FindElements(numbers, Filter01);
            ////foreach (var item in EvenNumbers) Console.Write($"{item} ");
            ////0 2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32 34 36 38 40 42 44 46 48
            ////50 52 54 56 58 60 62 64 66 68 70 72 74 76 78 80 82 84 86 88 90 92 94 96 98 

            //FilterListFuncDelegate<int> Filter02 = FilterOfLists.CheckDivisableBy7;
            //List<int> NumbersDivisableBy7 = FilterLists.FindElements(numbers, Filter02);
            //foreach (var item in NumbersDivisableBy7) Console.Write($"{item} ");
            //// 0 7 14 21 28 35 42 49 56 63 70 77 84 91 98 

            //                            ============                         //

            //// List Of Strings

            //List<string> Names = ["Ahmed", "Aya", "Khalid", "Rawan", "Amr", "Youssef"];

            //List<string> NamesWithLengthLessThan4 = FilterLists.FindElements(Names, FilterOfLists.CheckLengthLessThan4);
            //foreach (var item in NamesWithLengthLessThan4) Console.Write($"{item} ");
            //// Aya Amr

            //FilterListFuncDelegate<string> filter03 = FilterOfLists.CheckLengthMoreThan4;
            //List<string> NamesWithLengthMoreThan4 = FilterLists.FindElements(Names, filter03);
            //foreach (var item in NamesWithLengthMoreThan4) Console.Write($"{item} ");
            //// Ahmed Khalid Rawan Youssef



            #endregion

            #region Built In Delegate [Func - Predicate - Action]

            //Predicate<int> predicate = TestBuiltInDelegates.CheckPositive;

            //bool result = predicate.Invoke(1);

            //Console.WriteLine(result); // True

            //Func<int, string> func = TestBuiltInDelegates.Casting;
            //string number = func.Invoke(10);
            //Console.WriteLine(number); // 10

            //Action action = TestBuiltInDelegates.Print;
            //action.Invoke(); // Hello Route
            //action();        // Hello Route
            //                 //Console.WriteLine(action);

            //Action<string> action1 = TestBuiltInDelegates.Print;
            //action1("ahmed"); // Hello ahmed

            //// You Can Go And Edit All Previous Examples
            //// And Use Built in Delegates
            #endregion

            #region Anonymous Method


            ////Predicate<int> predicate = TestBuiltInDelegates.CheckPositive;

            //// public static bool CheckPositive(int number)  return number > 0;

            ////Predicate<int> predicate = (int number) => number > 0;

            //// Anonymous Method 
            //Predicate<int> predicate = delegate (int number) { return number > 0; };

            //bool result = predicate.Invoke(1);
            //Console.WriteLine(result); // True


            ////Func<int, string> func = TestBuiltInDelegates.Casting;
            //// public stati c string Casting(int number)  return number.ToString();
            //Func<int, string> func = delegate (int number) { return number.ToString(); };
            //string number = func.Invoke(10);
            //Console.WriteLine(number); // 10



            ////Action action = TestBuiltInDelegates.Print;
            ////  public static void Print() Console.WriteLine("Hello Route");

            ////Action action = delegate () { Console.WriteLine("Hello Route"); };
            //// Or
            //Action action = delegate  { Console.WriteLine("Hello Route"); };

            //action.Invoke(); // Hello Route
            //action();        // Hello Route


            ////Action<string> action1 = TestBuiltInDelegates.Print;
            //// public static void Print(string name) Console.WriteLine($"Hello {name}");
            //Action<string> action1 = delegate(string name) { Console.WriteLine($"Hello {name}"); };
            //action1("ahmed"); // Hello ahmed

            //// You Can Go And Edit All Previous Examples
            //// And Use Built in Delegates

            #endregion

            #region lambda Expression

            //// Anonymous Method 
            ////Predicate<int> predicate = delegate (int number) { return number > 0; };
            //// Lambda                          goes to
            //Predicate<int> predicate = (number) => number > 0;

            //bool result = predicate.Invoke(1);
            //Console.WriteLine(result); // True


            ////Func<int, string> func = delegate (int number) { return number.ToString(); };
            //Func<int, string> func = (number) => number.ToString();
            //string number = func.Invoke(10);
            //Console.WriteLine(number); // 10


            ////Action action = delegate { Console.WriteLine("Hello Route"); };
            //Action action =  () => Console.WriteLine("Hello Route");

            //action.Invoke(); // Hello Route
            //action();        // Hello Route


            ////Action<string> action1 = delegate (string name) { Console.WriteLine($"Hello {name}"); };
            //Action<string> action1 =  name => Console.WriteLine($"Hello {name}");
            //action1("ahmed"); // Hello ahmed

            //// You Can Go And Edit All Previous Examples
            //// And Use Built in Delegates

            #endregion

            #region List Methods [Take Functions As Parameter]

            //List<int> numbers = Enumerable.Range(1, 10).ToList();

            //// Exists
            //// bool List<T>Exist(Predicate<T> match) 
            //bool result = numbers.Exists(x => x == 10);
            //Console.WriteLine(result); // true

            //// Find
            //// T Find(Predicate<T> match) => return First Element Match
            //int Element = numbers.Find(x => x % 2 == 0);
            //Console.WriteLine(Element); // 2

            //// FindLast
            //// T FindLast(Predicate<T> match) => return Last Element Match
            //Element = numbers.FindLast(x => x % 2 == 0);
            //Console.WriteLine(Element); // 10

            //// FindIndex
            //// int FindIndex(Predicate<T> match) => return The First index Match
            //int Index = numbers.FindIndex(N => N % 2 == 0);
            //Console.WriteLine(Index); // 1

            //// FindLastIndex
            //// int FindLastIndex(Predicate<T> match) => return The Last index Match
            //Index = numbers.FindLastIndex(N => N % 2 == 0);
            //Console.WriteLine(Index); // 9

            //// FindAll
            //// List<T> FindAll(Predicate<T> match) => return All Elements Match In List 
            //List<int> Evens = numbers.FindAll(numbers => numbers % 2 == 0);
            //foreach (int item in Evens) Console.Write($"{item} ");
            //// 2 4 6 8 10
            //Console.WriteLine();

            //// RemoveAll()
            //// RemoveAll(Predicate<T> match) => Remove All Numbers Matc And
            //// Return The Number Of Elements Removed
            //foreach (int item in numbers) Console.Write($"{item} ");
            //Console.WriteLine("\n after Remove");
            //// 1 2 3 4 5 6 7 8 9 10
            //int RemovedNUmbers = numbers.RemoveAll(numbers => numbers % 2 == 0);
            //foreach (int item in numbers) Console.Write($"{item} ");
            //// 1 3 5 7 9
            //Console.WriteLine($"\n Removed Numbers = {RemovedNUmbers}"); // 5 


            //// TrueForAll
            ////bool TrueForAll(Predicate<int> match) => return true If All Elements Match

            //bool flag =  numbers .TrueForAll(x => x > 0);
            //Console.WriteLine(flag); // true

            //flag = numbers.TrueForAll(x => x % 2 == 0);
            //Console.WriteLine(flag); // false


            //// foreach 
            //// Normal foreach
            ////foreach (var item in numbers) Console.Write($"{item} ");
            ////foreach (var item in numbers)
            ////{
            ////    ++item; // Invalid
            ////}

            //numbers.ForEach(x => Console.Write($"{x} "));
            //Console.WriteLine();
            //numbers.ForEach(x => ++x);
            //// Value Type Will not Do Any Thing
            //// If You Change It Will Break

            //// Reference Type

            //List<Employee> employees = new List<Employee>()
            //{
            //    new Employee(){Id = 1 , Name = "Omar" , Age = 20},
            //    new Employee(){Id = 2 , Name = "Ahmed" , Age = 30},
            //    new Employee(){Id = 3 , Name = "Ali" , Age = 40},
            //};

            ////foreach (var item in employees)
            ////{
            ////    item.Age = 25; // Now Valid 
            ////}

            //foreach (var item in employees) Console.WriteLine(item);
            //// 1 : Omar : 20
            //// 2 : Ahmed : 30
            //// 3 : Ali : 40
            //Console.WriteLine("After Change");
            //employees.ForEach(E => E.Age++);
            //foreach (var item in employees) Console.WriteLine(item);
            //// 1 : Omar : 21
            //// 2 : Ahmed : 31
            //// 3 : Ali : 41

            #endregion

            #region Functional Programming Paradigm

            ////FunctionReturnDelegates.Print(); // Calling
            ////// Hello Route

            ////bool result = FunctionReturnDelegates.CheckPosistive(-10);
            ////Console.WriteLine(result); // False

            ////char[] chars = ['R' , 'O' , 'U' , 'T' , 'E']; // ROUTE
            ////Console.WriteLine(FunctionReturnDelegates.ConvertToString(chars));

            //// Function Call Function

            ////FunctionReturnDelegates.DelegateAction(); // Calling Do Nothing 
            //// 1
            //Action action = FunctionReturnDelegates.DelegateAction();
            //action(); // Calling Returned Function
            //// Hello Route
            //// 2
            //FunctionReturnDelegates.DelegateAction().Invoke();
            //// 3
            //FunctionReturnDelegates.DelegateAction()();

            //// 1
            //Predicate<int> predicate = FunctionReturnDelegates.DelegatePredict();
            //bool result = predicate.Invoke(5);
            //// 2
            //result = predicate(5);
            //// 3
            //result = FunctionReturnDelegates.DelegatePredict()(5);
            //Console.WriteLine(result); // true

            #endregion

        }
    }
}
