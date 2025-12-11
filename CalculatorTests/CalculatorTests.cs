using ExerciseCalculatorTDD;

namespace CalculatorTests
{
    public class CalculatorTests
    {
        [InlineData(1, 2, 3)]
        [InlineData(-10, -8, -18)]
        [InlineData(-5, 2, -3)]
        [InlineData(1050, 3000, 4050)]
        [Theory]
        public void Add_WithValidInput_ReturnsCorrectResult(int a, int b, int expectedSum)
        {
            // Arrange
            int actualSum;

            // Act
            actualSum = Calculator.Add(a, b);

            // Assert
            Assert.Equal(expectedSum, actualSum);
        }

        [InlineData(int.MaxValue, 1)]
        [InlineData(1, int.MaxValue)]
        [InlineData(int.MaxValue, int.MaxValue)]
        [InlineData(int.MinValue, -1)]
        [InlineData(-1, int.MinValue)]
        [InlineData(int.MinValue, int.MinValue)]
        [Theory]
        public void Add_WithInvalidInput_ThrowsException(int a, int b)
        {
            // Arrange

            // Act

            // Assert
            Assert.Throws<InvalidOperationException>(() => Calculator.Add(a, b));
        }
    }
}
