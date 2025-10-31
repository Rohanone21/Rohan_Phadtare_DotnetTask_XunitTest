using Xunit;
using ArithmeticLib;

namespace XunitTestProject
{
    public class ArithmeticOperationsTests
    {
        private readonly ArithmeticOperations _arithmetic;

        public ArithmeticOperationsTests()
        {
            _arithmetic = new ArithmeticOperations();
        }

        // Test cases for SumOfTwoNumbers
        [Fact]
        public void SumOfTwoNumbers_PositiveNumbers_ReturnsCorrectSum()
        {
            int num1 = 1;
            int num2 = 2;
            int expected = 3;
            int actual= _arithmetic.SumOfTwoNumbers(num1, num2);
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void SumOfTwoNumbers_NegativeNumbers_ReturnsCorrectSum()
        {
            // Arrange
            int num1 = -5;
            int num2 = -10;
            int expected = -15;

            // Act
           int actual=_arithmetic.SumOfTwoNumbers(num1, num2);
            Assert.Equal(expected,actual);
        }

        

        [Fact]
        public void SumOfTwoNumbers_Zero_ReturnsCorrectSum()
        {
            int num1 = 5;
            int num2 = 0;
            int expected = 5;
            int actual=_arithmetic.SumOfTwoNumbers(num1,num2);  
            Assert.Equal(expected,actual);
        }

      
        [Fact]
        public void DifferenceOfTwoNumbers_PositiveNumbers_ReturnsCorrectDifference()
        {
            // Arrange
            int num1 = 15;
            int num2 = 5;
            int expected = 10;

            // Act
            int actual = _arithmetic.DifferenceOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_NegativeResult_ReturnsCorrectDifference()
        {
            // Arrange
            int num1 = 5;
            int num2 = 15;
            int expected = -10;

            // Act
            int actual = _arithmetic.DifferenceOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }

        // Test cases for ProductOfTwoNumbers
        [Fact]
        public void ProductOfTwoNumbers_PositiveNumbers_ReturnsCorrectProduct()
        {
            // Arrange
            int num1 = 5;
            int num2 = 4;
            int expected = 20;
            int actual = _arithmetic.ProductOfTwoNumbers(num1, num2);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ProductOfTwoNumbers_WithZero_ReturnsZero()
        {
            // Arrange
            int num1 = 5;
            int num2 = 0;
            int expected = 0;

            // Act
            int actual = _arithmetic.ProductOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ProductOfTwoNumbers_NegativeNumbers_ReturnsPositiveProduct()
        {
            // Arrange
            int num1 = -5;
            int num2 = -4;
            int expected = 20;

            // Act
            int actual = _arithmetic.ProductOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }

        // Test cases for DivisionOfTwoNumbers
        [Fact]
        public void DivisionOfTwoNumbers_ExactDivision_ReturnsCorrectResult()
        {
            // Arrange
            int num1 = 10;
            int num2 = 2;
            double expected = 5.0;

            // Act
            double actual = _arithmetic.DivisionOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DivisionOfTwoNumbers_DecimalResult_ReturnsCorrectResult()
        {
            // Arrange
            int num1 = 5;
            int num2 = 2;
            double expected = 2.5;

            // Act
            double actual = _arithmetic.DivisionOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DivisionOfTwoNumbers_DivideByZero_ThrowsDivideByZeroException()
        {
            // Arrange
            int num1 = 5;
            int num2 = 0;

            // Act & Assert
            //Assert.Throws<DivideByZeroException>(() => _arithmetic.DivisionOfTwoNumbers(num1, num2));
            Assert.Throws<DivideByZeroException>(()=>_arithmetic.DivisionOfTwoNumbers(num1,num2));
        }

        // Parameterized tests for more comprehensive testing
        [Theory]
        [InlineData(2, 3, 5)]
        [InlineData(-2, -3, -5)]
        [InlineData(0, 5, 5)]
        [InlineData(5, 0, 5)]
        [InlineData(0, 0, 0)]
        [InlineData(0,0,0)]

        public void SumOfTwoNumbers_VariousInputs_ReturnsCorrectSum(int num1, int num2, int expected)
        {
            // Act
           int actual=_arithmetic.SumOfTwoNumbers(num1, num2);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(10, 2, 5.0)]
        [InlineData(9, 2, 4.5)]
        [InlineData(1, 4, 0.25)]
        public void DivisionOfTwoNumbers_VariousInputs_ReturnsCorrectResult(int num1, int num2, double expected)
        {
            // Act
            double actual = _arithmetic.DivisionOfTwoNumbers(num1, num2);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}