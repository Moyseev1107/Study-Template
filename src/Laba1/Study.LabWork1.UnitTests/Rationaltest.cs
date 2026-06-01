using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using Study.LabWork1.Features.Task1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Study.LabWork1.Features.Task1;  // ← Добавить ссылку на класс Rational

namespace Study.LabWork1.UnitTests
{
    [TestClass]  // ← Атрибут для КЛАССА (обязательно!)
    public class RationalTests
    {
        [TestMethod]  // ← Атрибут для МЕТОДА
        public void Constructor_ShouldReduceFraction()
        {
            var r = new Rational(5, 10);
            Assert.AreEqual(1, r.Numerator);
            Assert.AreEqual(2, r.Denominator);
        }

        [TestMethod]
        public void ToString_Integer_ShouldReturnOnlyNumerator()
        {
            var r = new Rational(8, 4);
            Assert.AreEqual("2", r.ToString());
        }

        [TestMethod]
        public void Addition_ShouldWorkCorrectly()
        {
            var a = new Rational(1, 2);
            var b = new Rational(1, 3);
            var result = a + b;
            Assert.AreEqual(5, result.Numerator);
            Assert.AreEqual(6, result.Denominator);
        }

        [TestMethod]
        public void Subtraction_ShouldWorkCorrectly()
        {
            var a = new Rational(1, 2);
            var b = new Rational(1, 3);
            var result = a - b;
            Assert.AreEqual(1, result.Numerator);
            Assert.AreEqual(6, result.Denominator);
        }

        [TestMethod]
        public void Multiplication_ShouldWorkCorrectly()
        {
            var a = new Rational(1, 2);
            var b = new Rational(1, 3);
            var result = a * b;
            Assert.AreEqual(1, result.Numerator);
            Assert.AreEqual(6, result.Denominator);
        }

        [TestMethod]
        public void Division_ShouldWorkCorrectly()
        {
            var a = new Rational(1, 2);
            var b = new Rational(1, 3);
            var result = a / b;
            Assert.AreEqual(3, result.Numerator);
            Assert.AreEqual(2, result.Denominator);
        }

        [TestMethod]
        public void ComparisonOperators_ShouldWorkCorrectly()
        {
            var a = new Rational(2, 3);
            var b = new Rational(3, 4);

            Assert.IsTrue(a < b);
            Assert.IsFalse(a > b);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_WithDenominatorZero_ShouldThrowException()
        {
            var r = new Rational(1, 0);
        }
    }
}
