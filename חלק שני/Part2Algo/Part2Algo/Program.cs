using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part2Algo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Exercise1.GetNumLength(5454));
            Console.WriteLine(Exercise2.IsSortedPalindrome("abcdcba"));
            Console.WriteLine(Exercise2.IsSortedPalindrome("sis"));
            Exercise3.GetNum();
        }
    }
}
