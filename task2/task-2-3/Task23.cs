using System;

static class Task23
{
    public static void Run()
    {
        Console.WriteLine("Задание 2-3. Вариант 26");
        double a = Input.ReadDouble("Введите a: ");
        double b = Input.ReadDouble("Введите b: ");
        double c = Input.ReadDouble("Введите c: ");
        double x = Input.ReadDouble("Введите x для вычисления y: ");

        double y = a * x * x + b * x + c;
        Console.WriteLine($"y = {y:F6}");

        if (a == 0)
        {
            if (b == 0)
            {
                Console.WriteLine(c == 0
                    ? "Уравнение имеет бесконечно много корней."
                    : "Уравнение не имеет корней.");
            }
            else
            {
                double root = -c / b;
                Console.WriteLine($"Линейное уравнение. Корень: x = {root:F6}");
            }
            return;
        }

        double discriminant = b * b - 4 * a * c;
        Console.WriteLine($"Дискриминант D = {discriminant:F6}");

        if (discriminant > 0)
        {
            double sqrtD = Math.Sqrt(discriminant);
            double x1 = (-b - sqrtD) / (2 * a);
            double x2 = (-b + sqrtD) / (2 * a);
            Console.WriteLine($"Два вещественных корня: x1 = {x1:F6}, x2 = {x2:F6}");
        }
        else if (discriminant == 0)
        {
            double root = -b / (2 * a);
            Console.WriteLine($"Один вещественный корень: x = {root:F6}");
        }
        else
        {
            Console.WriteLine("Вещественных корней нет.");
        }
    }
}
