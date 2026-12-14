using System;

static class Task12
{
    public static void Run()
    {
        Console.WriteLine("Задание 1.2. Вариант 26");
        double radius = Input.ReadDouble("Введите радиус основания конуса: ", 0, false);
        double generatrix = Input.ReadDouble("Введите образующую конуса: ", 0, false);
        double lateralArea = Math.PI * radius * generatrix;
        Console.WriteLine($"Площадь боковой поверхности конуса = {lateralArea:F6}");
    }
}
