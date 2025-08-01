using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    //public void Withoutduplicate(int[] array)
    //{
    //    if (array != null)
    //    {
    //        Array.Sort(array);
    //        for (int i = 0; i < array.Length; i++)
    //        {
    //            if (i == 0) { continue; }
    //            if (array[i] == array[i - 1])
    //            {
    //                continue;
    //            }
    //            Console.WriteLine(array[i]);
    //        }
    //    }
    //}
    internal class Program
    {

        static void Main(string[] args)
        {
            #region _1
            ////1.Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X
            //List<int> a = new List<int>();
            //Console.WriteLine("enter size and num of query");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int query = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("enter element");
            //for (int i = 0; i < n; i++)
            //{
            //    int num = Convert.ToInt32(Console.ReadLine());
            //    a.Add(num);
            //}
            //for (int i = 0; i < query; i++)
            //{
            //    Console.WriteLine($"enter query no {i + 1}");
            //    int q = Convert.ToInt32(Console.ReadLine());
            //    int total = 0;
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (a[j] > q)
            //        {
            //            total++;
            //        }
            //    }
            //    Console.WriteLine(total);
            //} 
            #endregion

            #region _2
            //2. Given a number N and an array of N numbers. Determine if it's palindrome or not.
            //List<int> a = new List<int>();
            //Console.WriteLine("enter size ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("enter element");
            //for (int i = 0; i < n; i++)
            //{
            //    int num = Convert.ToInt32(Console.ReadLine());
            //    a.Add(num);
            //}
            //bool total = true;
            //for (int i = 0; i < n; i++)
            //{

            //    for (int j = 0; j < n; j++)
            //    {
            //        if (a[j] != a[(n-1)-j])
            //        {
            //            total=false;
            //            break;
            //        }
            //    }

            //}
            //Console.WriteLine(total);
            #endregion

            #region _3
            ////3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(stack.Pop());
            //queue.Enqueue(stack.Pop());
            //queue.Enqueue(stack.Pop());
            //foreach (int item in queue) { 
            //    Console.WriteLine(item);

            //}
            //Console.ReadLine();
            #endregion

            #region _4
            //Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //Stack<string> parentheses  = new Stack<string>();
            //string input = "";
            //Console.WriteLine("plese enter -1  when end ");
            //bool f= true;
            //do
            //{
            //    input = Console.ReadLine();
            //    if (input == "(" || input == "{" || input == "[")
            //    {
            //        parentheses.Push(input);
            //    }
            //    else if (input == "(" || input == "{" || input == "[")
            //    {
            //        string top = parentheses.Pop();

            //        if (parentheses.Count == 0)
            //        {
            //            f = false;
            //            break;
            //        }

            //        if (!(
            //            (input == ")" && top == "(") ||
            //            (input == "}" && top == "{") ||
            //            (input == "]" && top == "[")
            //            ))
            //        {
            //            f = false;
            //            break;
            //        }


            //    }
            //}
            //while (input != "-1");
            //if (f && parentheses.Count == 0)
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");
            //Console.WriteLine(f);
            //Console.ReadLine(); 
            #endregion

            #region _5
            // 5. Given an array, implement a function to remove duplicate elements from an array.
            //int[] a = { 1, 2, 3, 4, 5, 5, 5 };
            //Withoutduplicate(a);
            #endregion

            #region 6
            //6. Given an array list , implement a function to remove all odd numbers from it.
            //ArrayList array = new ArrayList();
            //array.Add(1);   
            //array.Add(2);
            //array.Add(3);
            //array.Add(4);
            //array.Add(5);
            //array.Add(6);
            //array.Add(7);
            //for (int i = array.Count - 1; i >= 0; i--)
            //{
            //    if (array[i] != null) { 
            //        if (Convert.ToInt32(array[i]) % 2 != 0)
            //        {
            //            array.RemoveAt(i);
            //        }
            //    }
            //}
            //foreach (int item in array) { 
            //    Console.WriteLine(item);    
            //} 
            #endregion

            #region 7
            //Implement a queue that can hold different data types. 
            //And insert the following data:
            //queue.Enqueue(1)
            //queue.Enqueue(“Apple”)
            //queue.Enqueue(5.28) 
            //Queue queue = new Queue();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28) ;
            //foreach (var item in queue)
            //    Console.WriteLine(item);
            #endregion

            #region 8
            //Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).

            //    Stack<int> stack = new Stack<int>();
            //    stack.Push(3); stack.Push(7); stack.Push(5); stack.Push(10); stack.Push(2);

            //    Console.Write("Enter target: ");
            //    int target = int.Parse(Console.ReadLine());
            //    int count = 0;
            //    bool found = false;

            //    foreach (var item in stack)
            //    {
            //        count++;
            //        if (item == target)
            //        {
            //            found = true;
            //            break;
            //        }
            //    }

            //    if (found)
            //        Console.WriteLine($"Target was found successfully and the count = {count}");
            //    else
            //        Console.WriteLine("Target was not found");
            //} 
            #endregion

            #region 9
            //Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //int n=Convert.ToInt32( Console.ReadLine());
            //int l=Convert.ToInt32( Console.ReadLine());
            //List<int> list = new List<int>();
            //List<int> list2 = new List<int>();

            //for (int i = 0; i < n; i++)
            //{
            //    int a= Convert.ToInt32(Console.ReadLine());
            //    list2.Add(a);
            //}
            //for (int i = 0; i < l; i++)
            //{
            //    int a=Convert.ToInt32(Console.ReadLine());
            //    list.Add(a);
            //}

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = list.Count-1; j >= 0; j--) {
            //        if (list[j] ==(list2[i])) { 
            //            Console.WriteLine(list[j]);
            //            list.RemoveAt(j);
            //            continue;
            //        }
            //    }
            //}
            //Console.ReadLine();
            #endregion

            #region 10
            // Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.
            //ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;

            //bool found = false;

            //for (int start = 0; start < list.Count; start++)
            //{
            //    int sum = 0;
            //    for (int end = start; end < list.Count; end++)
            //    {
            //        sum += (int)list[end];

            //        if (sum == target)
            //        {
            //            for (int k = start; k <= end; k++)
            //            {
            //                Console.Write(list[k] + " ");
            //            }
            //            Console.WriteLine();
            //            found = true;
            //            break; 
            //        }

            //    }

            //}

            //if (!found)
            //{
            //    Console.WriteLine("Not found ");
            //}
            #endregion

            #region 11
            ////1. Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order
            //Queue<int> queue = new Queue<int>() ;
            //Queue<int> queue2 = new Queue<int>();
            //Stack<int> stack = new Stack<int>();


            //string input = "";
            //Console.WriteLine("plese enter -1  when end ");
            //input = Console.ReadLine();
            //do
            //{

            //    queue.Enqueue(Convert.ToInt32(input));
            //    queue2.Enqueue(Convert.ToInt32(input));
            //    input = Console.ReadLine();
            //}
            //while (input != "-1");

            //Console.WriteLine("enter value");
            //int x = Convert.ToInt32(Console.ReadLine());

            //for (int i = 0; i < queue.Count; i++) {

            //    stack.Push(queue2.Dequeue());
            //}
            //int n = Convert.ToInt32(queue.Count);
            //int diff=Convert.ToInt32(queue.Count)-x;

            //if (diff > 0)
            //{
            //    for (int i = 0; i < diff; i++) {
            //        stack.Pop();
            //    }
            //}
            //x--;
            //for (int i = 0; i < n; i++) {
            //    if (i <= x)
            //    {
            //        Console.WriteLine(stack.Pop());
            //        queue.Dequeue();
            //    }
            //    else
            //    {
            //        Console.WriteLine(queue.Dequeue());
            //    }
            //}

            //Console.ReadLine(); 
            #endregion

        }
    }
 }
