using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            for (int i = 0; i < n; i++)//outer loop
            {
                Char ch='A' ;
                for (int j = 0; j < n; j++)//inner loop
                {
                    Console.Write(ch + " ");// Print each number followed by a space
                    ch = (char)(ch + 1);
                }
                Console.WriteLine(); // Move to the next line after inner loop



            }
        }
    }
}

