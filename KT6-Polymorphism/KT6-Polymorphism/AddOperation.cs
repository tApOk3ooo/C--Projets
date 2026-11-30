namespace KT6_Polymorphism
{
    internal class AddOperation : Operation
    {
        public override double Calculate(double firstValue, double secondValue)
        {
            return firstValue + secondValue;
        }

        public override double Calculate(double firstValue, double secondValue, double thirdValue)
        {
            return firstValue + secondValue + thirdValue;
        }
    }
}
