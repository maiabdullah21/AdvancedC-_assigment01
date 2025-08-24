using System.Collections;

namespace AdvancedC__assigment01
{
    internal class Program
    {
        #region Q2
        public static void ReverseArrayList(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        #endregion

        #region Q3
        public static List<int> EvenNumbers(List<int> numbers)
        {
            List<int> even = new List<int>();
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    even.Add(num);
                }
            }
            return even;
        }
        #endregion

        #region Q5
        public static int GetUniqueChar(string s)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();
            foreach (char c in s)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }
            for (int i = 0; i < s.Length; i++)
            {
                if (freq[s[i]] == 1)
                    return i;
            }
            return -1;
        }
        #endregion
        static void Main(string[] args)
        {
            #region Q1 
            //var Range = new Range<int>(5, 10);
            //Console.WriteLine(Range.IsInRange(5));  
            //Console.WriteLine(Range.IsInRange(10));  
            //Console.WriteLine(Range.Length());       

            //var DRange = new Range<double>(3.5, 6.5);
            //Console.WriteLine(DRange.IsInRange(1.2));  
            //Console.WriteLine(DRange.Length());
            #endregion

            #region Q2
            //ArrayList arr = new ArrayList() { 2, 4, 6, 8, 10 };

            //Console.WriteLine("Original ");
            //foreach (var item in arr) Console.Write(item + " ");
            //Console.WriteLine();

            //ReverseArrayList(arr);

            //Console.WriteLine("Reversed");
            //foreach (var item in arr) Console.Write(item + " ");
            #endregion

            #region Q3
            //List<int> arr = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //List<int> even = EvenNumbers(arr);

            //Console.WriteLine("Even numbers:");
            //foreach (var n in even)
            //{
            //    Console.Write(n + " ");
            //}

            #endregion

            #region Q4
            //FixedSizeList<int> list = new FixedSizeList<int>(4);

            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);
            //Console.WriteLine($"List capacity:{list.Capacity} ");
            //Console.WriteLine($"List count:{list.Count} ");

            //Console.WriteLine($"Element at index 1:{list.Get(1)} ");

            //try
            //{
            //    list.Add(5); 
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Error: " + ex.Message);
            //}

            //try
            //{
            //    Console.WriteLine(list.Get(5)); 
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Error: " + ex.Message);
            //}

            #endregion

            #region Q5
            //string input = "MMAMB";

            //int index = GetUniqueChar(input);

            //if (index != -1)
            //    Console.WriteLine($"First Unique character: '{input[index]}' at index {index}");
            //else
            //    Console.WriteLine("No Unique character found.");
        
        #endregion
    }
    }
}
