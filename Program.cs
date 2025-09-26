using System;

namespace Homework1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("num.1");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("num.2");
            int num2 = int.Parse(Console.ReadLine());
            Console.WriteLine(num1 + num2);
            Console.WriteLine(num1 - num2);
            Console.WriteLine(num2 * num1);
            Console.WriteLine(num1 / num2);
            //2
            Console.WriteLine("name?");
            string name = Console.ReadLine();
            Console.WriteLine("age?");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("favourite programming language?");
            string lang = Console.ReadLine();
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age} лет.");
            Console.WriteLine($"Твой любимый язык программирования — {lang}.");
            //3
            Console.WriteLine("Введите числа a, b, c.");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            int x = 5;
            Console.WriteLine(a * x ^ 2 + b * x + c);
            //4
            Console.WriteLine("Введите Ваше имя: ");
            string name4 = Console.ReadLine();
            Console.WriteLine("Введите Ваш возраст: ");
            int age4 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите Ваш город: ");
            string city = Console.ReadLine();
            Console.WriteLine("Введите Ваше любимое число: ");
            int favnum = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите температуру в С: ");
            int temp = int.Parse(Console.ReadLine());
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age4} лет. Через год тебе будет {age4+1} лет.");
            Console.WriteLine($"Ты живешь в городе {city}.");
            Console.WriteLine($"Твое любимое число - {favnum} (в квадрате - {favnum ^ 2})");
            Console.WriteLine("Температура за окном:");
            Console.WriteLine($"- в Цельсиях: {temp}");
            Console.WriteLine($"- в Фаренгейтах: {((temp * 9/5) + 32)}");

        }
    }
}
