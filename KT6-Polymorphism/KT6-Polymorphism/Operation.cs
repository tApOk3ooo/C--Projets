namespace KT6_Polymorphism
{
    internal class Operation
    {
        public virtual double Calculate (double firstValue, double secondValue)
        {
            return 0;
        }

        public virtual double Calculate(double firstValue, double secondValue, double thirdValue)
        {
            return 0;
        }
    }
}
