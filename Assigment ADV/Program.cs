namespace Assigment_ADV
{
    internal class Program
    {

        #region Example01
        //static void Swap<T>(List<T> list)
        //{
        //    int start = 0;
        //    int end = list.Count - 1;


        //    while (start < end)
        //    {
        //        T temp = list[start];
        //        list[start] = list[end];
        //        list[end] = temp;
        //        start++;
        //        end--;
        //    }
        //}


        //static void PrintList<T>(List<T> list)
        //{
        //    foreach (var item in list)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //} 
        #endregion

        #region Example02
        //static void GetEven(List<int> Number)
        //{

        //    List<int> evenNumbers = new List<int>();

        //    foreach (int num in Number)
        //    {
        //        if (num % 2 == 0)
        //        {
        //            evenNumbers.Add(num);
        //        }
        //    }
        //    PrintList(evenNumbers);
        //}

        //static void PrintList<T>(List<T> list)
        //{
        //    foreach (var item in list)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //}
        #endregion

        #region Example05

        //static void StackReverse<T>(Queue<T>queue)
        //{
        //    Stack<T> stack = new Stack<T>();

        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }
        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }
        //}

        //static void PrintQueue<T>(Queue<T> queue)
        //{
        //    foreach (var item in queue)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //}
        #endregion

        #region Example07

        //static int[] RemoveDuplicates(int[] arr)
        //{
        //    List<int> result = new List<int>();

        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        bool isDuplicate = false;


        //        for (int j = 0; j < result.Count; j++)
        //        {
        //            if (arr[i] == result[j])
        //            {
        //                isDuplicate = true;
        //                break;
        //            }
        //        }

        //        if (!isDuplicate)
        //        {
        //            result.Add(arr[i]);
        //        }
        //    }
        //    return result.ToArray();

        //}

        //static void PrintList(int[] arr)
        //    {
        //    foreach (var item in arr)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //}

        #endregion

        #region Example08
        //static void RemoveOddNumbers(List<int> list)
        //{
        //    for (int i = list.Count - 1; i >= 0; i--)
        //    {
        //        if (list[i] % 2 != 0)
        //        {
        //            list.RemoveAt(i);
        //        }
        //    }
        //}

        //static void PrintList<T>(List<T> list)
        //{
        //    foreach (var item in list)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //}
        #endregion

        #region Example11
        //static List<int> Findintersection( int[] arr1, int[] arr2)
        //{

        //    Array.Sort(arr1);
        //    Array.Sort(arr2);

        //    List<int> Result = new List<int>();
        //    int i = 0, j = 0;

        //    while (i < arr1.Length && j < arr2.Length) 
        //    {
        //        if (arr1[i] == arr2[j])
        //        {
        //            Result.Add(arr1[i]);
        //            i++;
        //            j++;
        //        }
        //        else if (arr1[i] < arr2[j])
        //        {
        //            i++;
        //        }
        //        else
        //        {
        //            j++;
        //        }
        //    }
        //    return Result;
        //}

        //static void PrintList<T>(List<T> list)
        //{
        //    foreach (var item in list)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //}
        #endregion

        #region Example12
        //static List<int> FindSubarrayWithSum(List<int> arr, int target)
        //{
        //    int start = 0,
        //    currentSum = 0;

        //    for (int end = 0; end < arr.Count; end++)
        //    {
        //        currentSum += arr[end];

        //        while (currentSum > target && start <= end)
        //        {
        //            currentSum -= arr[start];
        //            start++;
        //        }


        //        if (currentSum == target)
        //        {
        //            List<int> result = new List<int>();
        //            for (int k = start; k <= end; k++)
        //            {
        //                result.Add(arr[k]);
        //            }
        //            return result;
        //        }
        //    }
        //    return new List<int>();
        //}

        //    static void PrintList<T>(List<T> list)
        //    {
        //        foreach (var item in list)
        //        {
        //            Console.Write(item + " ");
        //        }
        //        Console.WriteLine();
        //    }
        #endregion

        #region Example13

        //static void ReverseFirstKElements(Queue<int> queue, int k)
        //{
        //    if (k <= 0 || k > queue.Count)
        //    {
        //        Console.WriteLine("Invalid value of K");
        //        return;
        //    }

        //    Stack<int> stack = new Stack<int>();

        //    for (int i = 0; i < k; i++)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }

        //    int Ready = queue.Count - k;
        //    for (int i = 0; i < Ready; i++)
        //    {
        //        queue.Enqueue(queue.Dequeue());
        //    }
        //}
        //static void PrintList(Queue<int> queue)
        //{
        //    foreach (var item in queue)
        //    {
        //        Console.Write(item + " ");
        //    }
        //    Console.WriteLine();
        //}
        #endregion


        static void Main(string[] args)
            {
            #region Example01
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // Console.WriteLine("With No Reverse: ");
            // PrintList(numbers);

            // Swap(numbers);

            // Console.WriteLine("With Reverse: ");
            // PrintList(numbers);

            #endregion


            #region Example02
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Console.WriteLine("Really List:");
            //PrintList(numbers);
            //List<int> evenNumbers = new List<int>();
            //Console.WriteLine("Even Numbers:");
            //GetEven(numbers);


            #endregion


            #region Example03
            //int Num =3;
            //int Qun = 3;

            //int[] Arr = { 11, 5, 3 };
            //int[] Queries = { 1, 5, 13 };

            //for (int i = 0; i < Qun; i++)
            //{
            //    int x = Queries[i];
            //    int count = 0;

            //    foreach (int item in Arr)
            //    {
            //        if (item <= x)
            //        {
            //            count++;
            //        }

            //    }

            //    Console.WriteLine($"Queries : {i+1}, Count : {count}");
            //}


            #endregion


            #region Example04
            //int n = 5;
            //int[] arr = { 1, 3, 2, 3, 1, };

            //bool Palindrome= true;

            //for (int i = 0; i < n / 2; i++)
            //{
            //    if (arr[i] != arr[n - 1 - i])
            //    {
            //        Palindrome= false;
            //        break;
            //    }
            //}


            //if (Palindrome)

            //    Console.WriteLine("Yes");
            //else 
            //    Console.WriteLine("No");

            #endregion


            #region Example05
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(100);
            //queue.Enqueue(200);
            //queue.Enqueue(300);
            //queue.Enqueue(400);
            //queue.Enqueue(500);

            //Console.WriteLine("Before Reverse : ");
            //PrintQueue(queue);
            //StackReverse(queue);
            //Console.WriteLine("After Reverse : ");
            //PrintQueue(queue);

            #endregion


            #region Example06

            //I Don not understand the question
            #endregion


            #region Example07

            //int[] arr = { 1, 2, 3, 2, 4, 1, 2, 3, 10, 2, 10, 5 };
            //Console.WriteLine("Original Array:");

            //PrintList(arr);

            //int[] result = RemoveDuplicates(arr);
            //Console.WriteLine("Array after removing duplicates:");
            //PrintList(result);

            #endregion


            #region Example08


            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Console.WriteLine("Original List:");
            //PrintList(numbers);

            //RemoveOddNumbers(numbers);
            //Console.WriteLine("List after removing odd numbers:");
            //PrintList(numbers);
            #endregion


            #region Example09
            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //Console.WriteLine("Queue Elements:");

            //foreach (object item in queue)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region Example10
            //I Don not understand the question
            #endregion


            #region Example11
            //int[] arr1 = { 1, 2, 3, 4, 5 };
            //int[] arr2 = { 4, 5, 6, 7, 8 };

            //List<int> inter = Findintersection(arr1, arr2);

            //Console.WriteLine("OutPut");
            //PrintList(inter);

            #endregion


            #region Example12
            //List<int> arr = new List<int> { 1, 2, 3, 7, 5 };
            //int target = 12;


            //List<int> subarray = FindSubarrayWithSum(arr, target);
            //if (subarray.Count > 0)
            //{
            //    Console.WriteLine("Subarray with the given sum:");
            //    PrintList(subarray);
            //}
            //else
            //{
            //    Console.WriteLine("No subarray found with the given sum.");
            //}
            #endregion

            #region Example13

            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);


            //int k = 3;
            //Console.WriteLine("Original Queue:");
            //PrintList(queue);

            //ReverseFirstKElements(queue, k);

            //Console.WriteLine($"Queue after reversing first {k} elements:");
            
            //PrintList(queue);

            #endregion


        }
        }
    }

