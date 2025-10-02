using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Угадай число!");
        Console.WriteLine("Загадайте число от 0 до 63");
        Console.WriteLine("Отвечайте: 1 - да, 0 - нет");
        Console.WriteLine("***************************");
        
        int low = 0;
        int high = 63;
        int questions = 0;
        int guess = 0;
        
        while (low <= high && questions < 7)
        {
            guess = (low + high) / 2;
            questions++;
            
            // Если остался один вариант - угадываем его
            if (low == high)
            {
                guess = low;
                break;
            }
            
            Console.Write($"Вопрос {questions}: Ваше число больше {guess}? (1-да/0-нет): ");
            int answer = int.Parse(Console.ReadLine());
            
            if (answer == 1)
            {
                low = guess + 1; // Число больше, сдвигаем нижнюю границу
            }
            else
            {
                high = guess; // Число не больше, сдвигаем верхнюю границу
            }
        }
        
        // Финальное угадывание
        Console.WriteLine($"\nЯ думаю, вы загадали число: {guess}");
        Console.WriteLine($"Потребовалось вопросов: {questions}");
    }
}