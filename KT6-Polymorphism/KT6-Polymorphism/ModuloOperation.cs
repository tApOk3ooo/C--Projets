using System;

namespace KT6_Polymorphism
{
    internal class ModuloOperation : Operation
    {
        public override double Calculate(double firstValue, double secondValue)
        {
            if (secondValue == 0)
            {
                Console.WriteLine("На 0 делить нельзя");
                return 0;
            }

            return firstValue % secondValue;
        }

        public override double Calculate(double firstValue, double secondValue, double thirdValue)
        {
            if (secondValue == 0 || thirdValue == 0)
            {
                Console.WriteLine("На 0 делить нельзя");
                return 0;
            }

            return firstValue % secondValue % thirdValue;
        }
    }
}
