using Microsoft.VisualStudio.TestTools.UnitTesting;
using КПЗЛаб12;
using System;

namespace ExpressionCalculatorTests
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Evaluate_SimpleAddition_ReturnsCorrectResult()
        {
            Calculator calc = new Calculator();
            //перевірка плюса
            double result = calc.Evaluate("2+3");
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Evaluate_OrderOfOperations_ReturnsCorrectResult()
        {
            Calculator calc = new Calculator();
            //перевірка чи знає воно пріоритети (множення перше)
            double result = calc.Evaluate("2+2*2");
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Evaluate_ExpressionWithParentheses_ReturnsCorrectResult()
        {
            Calculator calc = new Calculator();
            // приклад з дужками
            double result = calc.Evaluate("(5+20)/5");
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Evaluate_SubtractionAndDecimal_ReturnsCorrectResult()
        {
            Calculator calc = new Calculator();
            // тест на дробові числа
            double result = calc.Evaluate("10.5-0.5");
            Assert.AreEqual(10, result);
        }

        [TestMethod]
        public void Evaluate_InvalidString_ReturnsMinusOne()
        {
            Calculator calc = new Calculator();
            // якщо передати букви то має бути -1
            double result = calc.Evaluate("abc+5");
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void Evaluate_UnclosedParentheses_ReturnsMinusOne()
        {
            Calculator calc = new Calculator();
            //якщо забув закрити дужку
            double result = calc.Evaluate("(5+5");
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void Evaluate_DivisionByZero_ReturnsMinusOne()
        {
            Calculator calc = new Calculator();
            // на нуль ділити не можна, тому вертає -1
            double result = calc.Evaluate("10/0");
            Assert.AreEqual(-1, result);
        }
    }
}
