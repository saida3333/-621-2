using System;

static class Task13
{
    public static void Run()
    {
        Console.WriteLine("Задание 1.3. Вариант 26");
        double voltage = Input.ReadDouble("Введите напряжение лампы, В: ", 0, false);
        double resistance = Input.ReadDouble("Введите сопротивление спирали, Ом: ", 0, false);
        double power = voltage * voltage / resistance;
        Console.WriteLine($"Мощность электрической лампы = {power:F6} Вт");
    }
}
