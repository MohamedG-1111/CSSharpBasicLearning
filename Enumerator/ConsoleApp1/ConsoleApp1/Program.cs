using System;
using System.Runtime.InteropServices;
using System.Collections;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            FiveIntgers numbers = new FiveIntgers(new int[] { 10, 20, 30, 40, 50 });

            foreach (var num in numbers)
            {
                Console.WriteLine(num);
            }
        }
    }
    class FiveIntgers : IEnumerable
    {
        public int[] numbers;
        public FiveIntgers(int[] numbers)
        {
            this.numbers = numbers;
        }
        public IEnumerator GetEnumerator()
        {
            return new FiveIntegersEnumerator(numbers);
        }
    }
    internal class FiveIntegersEnumerator : IEnumerator
    {
        int[] Numbers;
        private int position = -1;
       public FiveIntegersEnumerator(int[]num)
        {
            Numbers = num;
        }
        public Object Current
        {
            get
            {
                if(position == -1 || Numbers.Length ==position)
                {
                    throw new InvalidOperationException();
                } 
                return Numbers[position];
                   
            }
        }
        public bool MoveNext()
            { 
            return ++position< Numbers.Length;
        }
        public void Reset()
        {
            position = -1;

        }
    }
    

}