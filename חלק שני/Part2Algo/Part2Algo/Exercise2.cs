using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part2Algo
{
    class Exercise2
    {
        //בדיקה פולינדרום ממוין 
        public static bool IsSortedPalindrome(string str)
        {
            int i = 0, j = str.Length - 1;
            if (str[i] != str[j])
                return false;
            else
            {
                i++;
                j--;
            }
            while (i != j && str[i - 1] < str[i] && str[i] == str[j])
            {
                i++;
                j--;
            }
            if (str[i] > str[i - 1])
                return true;
            return false;
        }
    }
}
