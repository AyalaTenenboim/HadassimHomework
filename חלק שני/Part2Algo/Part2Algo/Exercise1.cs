using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part2Algo
{
    class Exercise1
    {
        //בדיקת אורך מספר
        public static double GetNumLength(int num)
        {
            return Math.Ceiling(Math.Log10(num));
        }
    }
}
