using System;

static class Task22
{
    public static void Run()
    {
        Console.WriteLine("Задание 2-2. Вариант 26");
        int month = Input.ReadInt("Введите номер месяца (1–12): ", 1, 12);
        string season = month switch
        {
            12 or 1 or 2 => "Зима",
            3 or 4 or 5 => "Весна",
            6 or 7 or 8 => "Лето",
            9 or 10 or 11 => "Осень",
            _ => throw new InvalidOperationException("Недопустимый номер месяца.")
        };
        Console.WriteLine($"Время года: {season}");
    }
}
