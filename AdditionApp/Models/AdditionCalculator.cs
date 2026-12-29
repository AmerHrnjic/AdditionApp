namespace AdditionApp.Models
{
    internal class AdditionCalculator(long CalculationValue)
    {
        public long CalculationValue { get; private set; } = CalculationValue;

        private Stack<long> randValueHist = new Stack<long>();
        public void Increment() => CalculationValue++;

        public void Decrement() => CalculationValue--;

        public void DoubleValue() => CalculationValue *= 2;

        public void HalveValue() => CalculationValue /= 2;

        public void RandAdd()
        {
            var value = Random.Shared.Next(1, 101);
            randValueHist.Push(value);
            CalculationValue += value;
        }

        public void UndoRandAdd()
        {
            if (randValueHist.Count > 0)
            {
                CalculationValue -= randValueHist.Pop();
            }
        }
    }
}
