using System;

static class Task11
{
    public static void Run()
    {
        Console.WriteLine("Задание 1.1. Вариант 26");
        double a = Input.ReadDouble("Введите a: ");
        double b = Input.ReadDouble("Введите b: ");
        double c = Input.ReadDouble("Введите c: ");
        double x = Input.ReadDouble("Введите x: ");

        double y = a * Math.Exp(b * x)
            + 4.0 / 5.0 * c * Math.Log(Math.Abs(x) + 2)
            - Math.Sqrt(x * x + 1);

        if (!double.IsFinite(y))
        {
            Console.WriteLine("Результат не может быть представлен конечным числом.");
            return;
        }

        Console.WriteLine($"y = {y:F6}");
    }
}
