using System;
using System.Collections;
using System.Linq;

namespace Assignment_2_Advanced
{
    internal class Program
    {
        #region question_1
        //static void BubbleSort(int[] arr)
        //{
        //    bool swap;
        //    int count = arr.Length;
        //    for (int i = 0; i < count - 1; i++)
        //    {
        //        swap = false;
        //        for (int j = 0; j < count - i - 1; j++)
        //        {
        //            if (arr[j] > arr[j + 1])
        //            {
        //                int temp = arr[j];
        //                arr[j] = arr[j + 1];
        //                arr[j + 1] = temp;
        //                swap = true;
        //            }
        //        }
        //        if (!swap)
        //            break;
        //        //Console.WriteLine(arr[i]);
        //    }
        //}
        #endregion
        #region question_2
        //static void ReverseArrList(ArrayList arr)
        //{
        //    for (int i = arr.Count-1; i > 0; i--)
        //    {
        //        Console.Write(arr[i]);
        //    }
        //}
        #endregion
        #region question_3
        //static void FindQueryGreaterThannNumber(List<int> arr, int x)
        //{
        //    int result=arr.BinarySearch(x);
        //    int count = 0;
        //    for (int i = 0; i < arr.Count; i++) {
        //            if (arr[i] > x)
        //            {
        //                ++count;
        //                Console.WriteLine(count);
        //            }

        //    }
        //}
        #endregion
        #region question_5,6
        //static void ReverseQueue(Queue<int> q)
        //{
        //    Stack<int> stack = new Stack<int>();

        //    while (q.Count > 0)
        //    {
        //        stack.Push(q.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        q.Enqueue(stack.Pop());
        //    }
        //}
        #endregion
        #region question_8
        //static void RemoveAllOdd(List<int> arr)
        //{
        //    for (int i = 0; i < arr.Count; i++) {
        //        if (arr[i] % 2 != 0) Console.WriteLine(arr[i]);
        //    }
        //}
        #endregion

        #region question_10
        //static void SearchInStack(Stack<int> stack, int target)
        //{
        //    int count = 0;
        //    bool found = false;

        //    Stack<int> temp = new Stack<int>(stack);

        //    while (temp.Count > 0)
        //    {
        //        count++;
        //        int current = temp.Pop();

        //        if (current == target)
        //        {
        //            found = true;
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            break;
        //        }
        //    }

        //    if (!found)
        //    {
        //        Console.WriteLine("Target was not found");
        //    }
        //}

        
        #endregion
        #region question_12
        //static void SumContinousNum(List<int> list, int target)
        //{
        //    for (int start = 0; start < list.Count; start++)
        //    {
        //        int sum = 0;

        //        for (int end = start; end < list.Count; end++)
        //        {
        //            sum += list[end];

        //            if (sum == target)
        //            {
        //                Console.Write("Sublist found: [ ");
        //                for (int k = start; k <= end; k++)
        //                    Console.Write(list[k] + " ");
        //                Console.WriteLine("]");
        //                return;
        //            }
        //        }
        //    }
        //}
        #endregion

        static void Main(string[] args)
            {
            #region question_1
            //int[] arr = { 5, 3, 9, 6, 1, 2 };
            //BubbleSort(arr);
            //foreach (int i in arr)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion
            #region question_2
            //ArrayList arrList = new ArrayList() { 1, 2, 3, 4, 5 };
            //ReverseArrList(arrList);
            #endregion
            #region question_3
            //List<int> arr = new List<int>() { 5,12,3,8,15,10};
            //Console.Write("Please Enter your number");
            //int x;
            // int.TryParse(Console.ReadLine(),out x);
            //FindQueryGreaterThannNumber(arr,x);

            #endregion
            #region question_4
            //Console.Write("Enter N (number of elements): ");
            //int N = int.Parse(Console.ReadLine());

            //int[] arr = new int[N];
            //Console.WriteLine("Enter the array elements:");
            //for (int i = 0; i < N; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //bool isPalindrome = arr.SequenceEqual(arr.Reverse());

            //if (isPalindrome)
            //    Console.WriteLine("The array is Palindrome.");
            //else
            //    Console.WriteLine("The array is NOT Palindrome.");
            #endregion
            #region question_5,6
            //Queue<int> queue = new Queue<int>(new int[] { 10, 20, 30, 40, 50 });
            //Console.WriteLine("Original Queue: " + string.Join(", ", queue));

            //ReverseQueue(queue);

            //Console.WriteLine("Reversed Queue: " + string.Join(", ", queue));            #endregion
            //#region question_8
            #endregion
            #region question_9
            //Queue ints = new Queue();
            //ints.Enqueue(1);
            //ints.Enqueue("Apple");
            //ints.Enqueue(5.28);
            #endregion
            #region question_10
            //    Stack<int> numbers = new Stack<int>();

            //    Console.WriteLine("Enter 5 integers to push into the stack:");
            //    for (int i = 0; i< 5; i++)
            //    {
            //        Console.Write($"Enter number {i + 1}: ");
            //        int num = int.Parse(Console.ReadLine());
            //    numbers.Push(num);
            //    }

            //Console.Write("\nEnter the target number to search: ");
            //    int target = int.Parse(Console.ReadLine());

            //SearchInStack(numbers, target);
            #endregion
            #region question_11
            //int num1, num2;
            //Console.WriteLine("Enter Length of Array {1}");
            //int.TryParse(Console.ReadLine(), out  num1);
            //List<int> arr_1 = new List<int>(num1) ;
            //Console.WriteLine("Enter Length of Array {2}");
            //int.TryParse(Console.ReadLine(), out num2);
            //List<int> arr_2 = new List<int>(num2) ;
            //for (int k = 0; k < num1; k++)
            //{
            //    Console.WriteLine("Array one");
            //    Console.Write($"Enter Length of number of array {k+1} : ");
            //    int number=Convert.ToInt32(Console.ReadLine());
            //    arr_1.Add(number);

            //}
            //for (int k = 0; k < num2; k++)
            //{
            //    Console.WriteLine("Array two");
            //    Console.Write($"Enter Length of number of array {k+1} : ");
            //    int number = Convert.ToInt32(Console.ReadLine());
            //    arr_2.Add(number);

            //}

            //for (int i =0;i<arr_1.Count;i++)
            //{
            //    for(int j = 0; j < arr_2.Count; j++)
            //    {
            //        if(arr_1[i] == arr_2[j])
            //        {
            //            Console.WriteLine(arr_1[i]);
            //        }
            //    }
            //}
            #endregion
            #region question12
            //List<int> numbers = new List<int> { 1, 2, 3, 7, 5 };
            //int target = 12;

            //SumContinousNum(numbers, target);
            #endregion

        }
    }
}
