using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paractice._0._3.NewStacks
{
    class Program
    {
        static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            stack.Push(4);
            stack.Push(5);
            stack.Pop();
            Console.WriteLine($"peek[{stack.Peek()}]");
            stack.Push(8);
            stack.Push(9);
            printItems(stack);
            
            Console.WriteLine(" Enter A Stacks To The Searched: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (stack.Contains(num))
            {
                Console.WriteLine($"The Stack Number [{num}] is found");
            }
            else
            {
                Console.WriteLine($"The Stack Number [{num}] is not found");
            }



            Console.ReadKey();
        }
        private static void printItems(Stack<int> stack)
        {
            foreach (int item in stack)
            {
                Console.WriteLine($"[{item}]");
            }

        }

    }
}
