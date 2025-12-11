namespace ExerciseCalculatorTDD
{
    public static class Calculator
    {
        public static int Add(int a, int b)
        {
            if (a > 0 && int.MaxValue - a < b 
                || b > 0 && int.MaxValue - b < a
                || a < 0 && int.MinValue - a > b
                || b < 0 && int.MinValue - a > b)
                throw new InvalidOperationException("Overflow error: inputs too large.");
            return a + b;
        }
    }
}
