using System;

class Calculator
{
    private double currentValue;
    private double memory;
    private string nextOperation;
    private bool waitingForSecondOperand;

    public Calculator()
    {
        currentValue = 0;
        memory = 0;
        nextOperation = null;
        waitingForSecondOperand = false;
    }

    public void Run()
    {
        Console.WriteLine("Калькулятор. Введите 'exit' для выхода.");

        while (true)
        {
            Console.WriteLine($"Текущее значение: {currentValue}");
            if (memory != 0)
            {
                Console.WriteLine($"Память: {memory}");
            }

            Console.Write("Ввод: ");
            string input = Console.ReadLine().Trim().ToLower();

            if (input == "exit")
            {
                break;
            }

            ProcessInput(input);
        }
    }

    private void ProcessInput(string input)
    {
        if (double.TryParse(input, out double number))
        {
            if (waitingForSecondOperand)
            {
                try
                {
                    currentValue = ExecuteOperation(nextOperation, currentValue, number);
                    waitingForSecondOperand = false;
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Ошибка: деление на ноль");
                    waitingForSecondOperand = false;
                }
            }
            else
            {
                currentValue = number;
            }
            return;
        }

        switch (input)
        {
            case "+":
            case "-":
            case "*":
            case "/":
            case "%":
                if (waitingForSecondOperand)
                {
                    nextOperation = input;
                }
                else
                {
                    nextOperation = input;
                    waitingForSecondOperand = true;
                }
                break;

            case "1/x":
                try
                {
                    currentValue = 1 / currentValue;
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Ошибка: деление на ноль");
                }
                break;

            case "x^2":
                currentValue = Math.Pow(currentValue, 2);
                break;

            case "sqrt":
                try
                {
                    currentValue = Math.Sqrt(currentValue);
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Ошибка: извлечение корня из отрицательного числа");
                }
                break;

            case "m+":
                memory += currentValue;
                break;

            case "m-":
                memory -= currentValue;
                break;

            case "mr":
                if (waitingForSecondOperand)
                {
                    try
                    {
                        currentValue = ExecuteOperation(nextOperation, currentValue, memory);
                        waitingForSecondOperand = false;
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine("Ошибка: деление на ноль");
                        waitingForSecondOperand = false;
                    }
                }
                else
                {
                    currentValue = memory;
                }
                break;

            case "mc":
                memory = 0;
                break;

            case "c":
            case "ce":
                currentValue = 0;
                if (!waitingForSecondOperand)
                {
                    nextOperation = null;
                }
                break;

            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }

    private double ExecuteOperation(string operation, double first, double second)
    {
        return operation switch
        {
            "+" => first + second,
            "-" => first - second,
            "*" => first * second,
            "/" => second != 0 ? first / second : throw new DivideByZeroException(),
            "%" => second != 0 ? first % second : throw new DivideByZeroException(),
            _ => first
        };
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        calculator.Run();
    }
}
