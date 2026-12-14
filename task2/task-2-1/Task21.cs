using System;

enum SolidType
{
    Sphere = 1,
    Hemisphere = 2
}

static class Task21
{
    public static void Run()
    {
        Console.WriteLine("Задание 2-1. Вариант 26");
        Console.WriteLine("1. Сфера");
        Console.WriteLine("2. Полушарие");
        SolidType solid = (SolidType)Input.ReadInt("Выберите тело: ", 1, 2);
        double radius = Input.ReadDouble("Введите радиус: ", 0, false);

        double surfaceArea;
        double volume;

        if (solid == SolidType.Sphere)
        {
            surfaceArea = 4 * Math.PI * radius * radius;
            volume = 4.0 / 3.0 * Math.PI * radius * radius * radius;
            Console.WriteLine("Выбрана сфера.");
        }
        else
        {
            surfaceArea = 3 * Math.PI * radius * radius;
            volume = 2.0 / 3.0 * Math.PI * radius * radius * radius;
            Console.WriteLine("Выбрано полушарие. Площадь поверхности включает основание.");
        }

        Console.WriteLine($"Площадь поверхности = {surfaceArea:F6}");
        Console.WriteLine($"Объём = {volume:F6}");
    }
}
