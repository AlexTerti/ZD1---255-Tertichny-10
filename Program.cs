using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 2. Вариант 10. ИСз-255 Тертичный А.Ф.");
        Console.WriteLine("============================================================");
        List<int> numbers = new List<int>();
        int n;
        Console.WriteLine("Укажите количество чисел списка (от 1 до 10): ");
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out n) && n >= 1 && n <= 10)
            {
                break;
            }
            Console.WriteLine("Ошибка! Можно ввести от 1 до 10 чисел. Попробуйте снова:");
        }
        for (int i = 0; i < n; i++)
        {
            int number;
            Console.WriteLine("Введите число списка:");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out number) && number >= 0)
                {
                    break;
                }
                Console.WriteLine("Ошибка! Введите целое неотрицательное число:");
            }
            numbers.Add(number);
        }
        int max = numbers[0];
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }
        for (int i = numbers.Count - 1; i >= 0; i--)
        {
            if (numbers[i] == max)
            {
                numbers.RemoveAt(i);
            }
        }
        Console.WriteLine("Максимальное число: " + max);
        Console.WriteLine("Список после удаления:");
        if (numbers.Count == 0)
        {
            Console.WriteLine("Список пуст.");
        }
        else
        {
            Console.WriteLine(string.Join(" ", numbers));
        }
    }
}