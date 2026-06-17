using System;

namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ПРОСТОЙ КАЛЬКУЛЯТОР ===");

            try
            {
                // Ввод первого числа
                Console.Write("Введите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                // Ввод второго числа
                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                // Выбор операции
                Console.WriteLine("Выберите операцию (+, -, *, /): ");
                string operation = Console.ReadLine();

                double result = 0;
                bool isValid = true;

                // Выполнение вычисления
                switch (operation)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                        {
                            result = num1 / num2;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: Деление на ноль!");
                            isValid = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Ошибка: Неверная операция!");
                        isValid = false;
                        break;
                }
                // Вывод результата
                if (isValid)
                {
                    Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введите корректное число!");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
            rtytrytryrtytrytrytrytrytryytrjuyjytjytujtyrujytrjytrjytrjytrjtyrjytr
        }
    }
}
