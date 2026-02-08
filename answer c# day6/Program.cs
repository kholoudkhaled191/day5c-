using System;
using System.ComponentModel;

namespace answer_c__day6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problemOne
            //try
            //{

            //    int numberOne= int.Parse(Console.ReadLine());
            //    int numberTwo= int.Parse(Console.ReadLine());

            //    int divison = numberOne / numberTwo;
            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("massege: can not divide it ");

            //}
            //finally
            //{
            //    Console.WriteLine("Operation complete\"");
            //}
            #endregion
#nullable enable
            #region problemThree


            //int? x = null;
            //int y = x?? 10;

            //if (x.HasValue)
            //{
            //    Console.WriteLine(x.Value);

            //}
            //else
            //{
            //    Console.WriteLine("ut us empty");
            //}
            #endregion

            #region problemFour

            // try
            //{
            //    int[] array = { 1, 2, 3, 4, 5 };
            //    array[50] = 64;

            //}
            //catch (IndexOutOfRangeException)
            //{
            //    Console.WriteLine("message : it is a wrong index");
            //}
            #endregion

            #region problemFive
            //int[,] arr = new int[3, 3];

            //Console.WriteLine("enter your values for 3 array");
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int k = 0; k < 3; k++)
            //    {
            //        Console.Write($"Element [{i},{k}]: ");
            //        arr[i, k] = int.Parse(Console.ReadLine());
            //    }
            //}

            ////sum row 
            //Console.WriteLine("\nSum of each row:");
            //for (int i = 0; i < 3; i++)
            //{
            //    int theSumOfRow = 0;
            //    for (int k = 0; k < 3; k++)
            //    {
            //        theSumOfRow += arr[i, k];
            //    }
            //    Console.WriteLine($"Row {i + 1} = {theSumOfRow}");
            //}
            //// sum column
            //Console.WriteLine("Sum of each column:");
            //for (int k = 0; k < 3;  k++)
            //{
            //    int theSumOfColumn = 0;
            //    for (int i = 0; i < 3; i++)
            //    {
            //        theSumOfColumn += arr[i, k];
            //    }
            //    Console.WriteLine($"Column {k + 1} = {theSumOfColumn}");
            //}
            #endregion


            #region problemSix
            //int[][] arr1 = new int[3][];
            //arr1[0] = new int[2];
            //arr1[1] = new int[3];
            //arr1[2] = new int[4];


            //for (int n = 0; n < arr1.Length; n++)
            //{
            //    Console.WriteLine($"Enter values{n + 1}:");

            //    for (int j = 0; j < arr1[n].Length; j++)
            //    {
            //        Console.Write($"Element [{n}][{j}]: ");
            //        arr1[n][j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //Console.WriteLine("values:");

            //for (int n= 0; n < arr1.Length; n++)
            //{
            //    for (int j = 0; j < arr1[n].Length; j++)
            //    {
            //        Console.Write(arr1[n][j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region problemSeven
            string? address = null;   // nullable string

            Console.Write("Enter your address: ");
            string input = Console.ReadLine();

            if (!string.IsNullOrEmpty(input))
                address = input;

            // null-forgiveness operator
            Console.WriteLine(address!.Length);

            #endregion



            #region problemEight
            int x = 10;


            object obj = x;

            try
            {

                int y = (int)obj;
                Console.WriteLine(y);
            }
            catch (InvalidCastException)
            {
                Console.WriteLine("Invalid");
            }
            #endregion


            #region problemNine
            int s, p;
            Class1.SumAndMultiply(3, 4, out s, out p);

            #endregion

            #region

            #region
            int[]? youth = null;

            int? length = youth?.Length;

            Console.WriteLine(length);
            #endregion



            #region
            Console.Write("Enter day: ");
            string day = Console.ReadLine();

            int dayNumber;

            switch (day)
            {
                case "Monday":
                    dayNumber = 1;
                    break;

                case "Tuesday":
                    dayNumber = 2;
                    break;

                case "Wednesday":
                    dayNumber = 3;
                    break;

                case "Thursday":
                    dayNumber = 4;
                    break;

                case "Friday":
                    dayNumber = 5;
                    break;

                case "Saturday":
                    dayNumber = 6;
                    break;

                case "Sunday":
                    dayNumber = 7;
                    break;

                default:
                    dayNumber = 0;
                    break;
            }

            Console.WriteLine("Day number = " + dayNumber);


            #endregion
     
             #region
        Class3 obj1 = new Class3();
        int result = obj1.SumArray(1, 2, 3);

            #endregion


            int number = int.Parse(Console.ReadLine());
            for(int i=0; i <= number; i++)
            {


            }































        }



    }



































}












































}

    



    }

