using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8
{
    internal class MathFunctions
    {
        public double InchToCm(double inches) => inches >= 0 ? inches * 2.54 : double.NaN;
        public bool IsEven(int n) => n % 2 == 0;
        public int MaxValue(int[] arr)
        {
            if (arr == null || arr.Length == 0) throw new ArgumentException("Массив пуст");
            return arr.Max();
        }
        public int GetRemainder(int a, int b)
        {
            if (b <= 0) throw new ArgumentException("Делитель должен быть > 0");
            return a % b;
        }
        public double CalculateInterest(double sum)
        {
            double percent;
            if (sum < 100)
                percent = 0.05;
            else if (sum <= 200)
                percent = 0.07;
            else
                percent = 0.10;

            return sum + (sum * percent);
        }
    }
}
