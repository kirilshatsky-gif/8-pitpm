using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _8
{
    [TestFixture]
    public class FunctionsTests
    {
        private MathFunctions f = new MathFunctions();

        [Test]
        public void TestInchToCm()
        {
            Assert.AreEqual(25.4, f.InchToCm(10));
            Assert.AreEqual(double.NaN, f.InchToCm(-1));
        }

        [Test]
        public void TestIsEven()
        {
            Assert.IsTrue(f.IsEven(4));
            Assert.IsFalse(f.IsEven(5));
        }

        [Test]
        public void TestMaxValue()
        {
            Assert.AreEqual(10, f.MaxValue(new int[] { 1, 5, 10 }));
            Assert.Throws<ArgumentException>(() => f.MaxValue(new int[] { }));
        }

        [Test]
        public void TestRemainder()
        {
            Assert.AreEqual(1, f.GetRemainder(5, 2));
            Assert.Throws<ArgumentException> (() => f.GetRemainder(5, 0));
        }

        [Test]
        public void TestCalculateInterest()
        {
            Assert.AreEqual(107, f.CalculateInterest(100));
            Assert.AreEqual(52.5, f.CalculateInterest(50));
            Assert.AreEqual(330, f.CalculateInterest(300));
        }
    }
}
