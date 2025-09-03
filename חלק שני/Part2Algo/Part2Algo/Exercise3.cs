using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part2Algo
{
    class Exercise3
    {
        //בדיקת ממוצע, כמות חיובי ומיון למספרים שנקלטו
        public static void GetNum()
        {
            List<float> listNum = new List<float>();
            int countPositive = 0;
            while (true)
            {
                Console.WriteLine("Enter Number:  (To Stop Enter -1)");
                int num = Convert.ToInt32(Console.ReadLine());
                if (num == -1)
                    break;
                listNum.Add(num);
                if (num > 0)
                    countPositive++;
            }
            listNum.Sort();
            Console.WriteLine("Average is: " + listNum.Average());
            Console.WriteLine("Positive numbers : " + countPositive);
            Console.WriteLine("Sort Numbers: " + string.Join(",", listNum));
        }
    }
}
