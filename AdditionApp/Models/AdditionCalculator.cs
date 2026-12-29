namespace AdditionApp.Models
{
    internal class AdditionCalculator(int CalculationValue)
    {
        public int CalculationValue { get; private set; } = CalculationValue;

        private Stack<int> randValueHist = new Stack<int>();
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
