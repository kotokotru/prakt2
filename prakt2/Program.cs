using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Простой калькулятор");

     
        double num1 = GetNumberFromUser("Введите первое число:");

        
        string operation = GetOperationFromUser();

    
        double num2 = GetNumberFromUser("Введите второе число:");

        
        double result = Calculate(num1, num2, operation);

      
        Console.WriteLine($"Результат вычисления {num1} {operation} {num2}: {result}");
    }

    private static double GetNumberFromUser(string prompt)
    {
        while (true)
        {
            try
            {
                Console.Write(prompt + " ");
                return Convert.ToDouble(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка ввода числа. Попробуйте снова.");
            }
        }
    }

    private static string GetOperationFromUser()
    {
        while (true)
        {
            Console.Write("Выберите операцию (+, -, *, /): ");
            string op = Console.ReadLine().Trim();

            if (op == "+" || op == "-" || op == "*" || op == "/")
            {
                return op;
            }
            else
            {
                Console.WriteLine("Недопустимая операция. Повторите ввод.");
            }
        }
    }

    private static double Calculate(double x, double y, string op)
    {
        switch (op)
        {
            case "+":
                return x + y;
            case "-":
                return x - y;
            case "*":
                return x * y;
            case "/":
                if (y != 0)
                    return x / y;
                else
                    throw new DivideByZeroException("Деление на ноль невозможно!");
            default:
                throw new ArgumentException("Неверная операция.");
        }
    }
}