using System;

namespace KT6_Polymorphism
{
    internal class PowerOperation : Operation
    {
        public override double Calculate(double firstValue, double secondValue)
        {
            return CalculatePower(firstValue, secondValue);
        }

        public override double Calculate(double firstValue, double secondValue, double thirdValue)
        {
            double intermediateValue = CalculatePower(firstValue, secondValue);
            return CalculatePower(intermediateValue, thirdValue);
        }

        private double CalculatePower(double baseValue, double exponent)
        {
            if (baseValue == 0 && exponent < 0)
            {
                Console.WriteLine("На 0 делить нельзя");
                return 0;
            }

            double result = Math.Pow(baseValue, exponent);

            if (double.IsNaN(result))
            {
                Console.WriteLine("Невозможно возвести отрицательное число в дробную степень");
                return 0;
            }

            if (double.IsInfinity(result))
            {
                Console.WriteLine("Результат возведения в степень слишком велик");
                return 0;
            }

            return result;
        }
    }
}
