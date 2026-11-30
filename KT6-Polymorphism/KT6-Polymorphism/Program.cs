using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT6_Polymorphism
{
    internal class Program
    {
        private static double _firstInputValue;
        private static double _secondInputValue;
        private static char _operationSymbol;
        private static Operation _operation;

        static void Main(string[] args)
        {
            ReadValues();

            switch (_operationSymbol)
            {
                case '+':
                    _operation = new AddOperation();
                    break;
                case '-':
                    _operation = new SubtractOperation();
                    break;
                case '*':
                    _operation = new MultiplyOperation();
                    break;
                case '/':
                    _operation = new DivideOperation();
                    break;
                case '^':
                    _operation = new PowerOperation();
                    break;
                case '%':
                    _operation = new ModuloOperation();
                    break;
                default:
                    Console.WriteLine("Неизвестная операция.");
                    return;
            }

            double result = _operation.Calculate(_firstInputValue, _secondInputValue);

            Console.WriteLine();

            Console.WriteLine($"Результат: {result}");
        }

        private static double ReadDouble(string doubleValueInput)
        {
            while (true)
            {
                Console.Write(doubleValueInput);
                if (double.TryParse(Console.ReadLine(), out double value))
                {
                    return value;
                }

                Console.WriteLine("Неверный ввод. Введите число.");
            }
        }

        private static char ReadOperationSymbol(string operationInput)
        {
            while (true)
            {
                Console.Write(operationInput);
                if (char.TryParse(Console.ReadLine(), out char symbol))
                {
                    return symbol;
                }

                Console.WriteLine("Неверный ввод. Введите один символ операции.");
            }
        }

        private static void ReadValues()
        {
            _firstInputValue = ReadDouble("Введите первое число: ");
            _secondInputValue = ReadDouble("Введите второе число: ");
            _operationSymbol = ReadOperationSymbol("Введите операцию (+, -, *, /, ^, %): ");
        }
    }
}
