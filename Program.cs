using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using Lab6;

internal class Program
{
    private static void Main(string[] args)
    {
        int a;
        Console.WriteLine("1. Создать сущность кот, с возможностью мяукать.");
        Console.WriteLine("2. Дроби, операции.");
        Console.Write("Введите номер задания: ");
        a = Convert.ToInt32(Console.ReadLine());
        switch (a)
        {
            case 1:
                Console.WriteLine("Создать кота:");
                Cat cat = new Cat("Барсик");
                Console.WriteLine(cat.ToString());
                Console.WriteLine();
                Console.WriteLine("Мяукаю");
                cat.meow();
                Console.WriteLine("Мяукаю 3 раза");
                cat.meow(3);
                Console.WriteLine($"Всего мяу: {cat.GetMeow()}");
                Console.WriteLine();
                Console.WriteLine("Создать ещё котов:");
                Cat cat1 = new Cat("Филя");
                Cat cat2 = new Cat("Рыжик");
                Cat cat3 = new Cat("Мурзик");
                Console.WriteLine(cat1.ToString());
                Console.WriteLine(cat2.ToString());
                Console.WriteLine(cat3.ToString());
                Console.WriteLine();
                MeowObjects.meowCount(new IMeow[] { cat1, cat2, cat1, cat3, cat3 });
                Console.WriteLine($"Филя мяукал: {cat1.GetMeow()} раз");
                Console.WriteLine($"Рыжик мяукал: {cat2.GetMeow()} раз");
                Console.WriteLine($"Мурзик мяукал: {cat3.GetMeow()} раз");
                Console.WriteLine();
                Dog dog = new Dog("Гарик");
                Console.WriteLine(dog.ToString());
                dog.meow(2);
                break;
            case 2:
                int n, d;
                Console.WriteLine("1. Создать дроби");
                Console.Write("Введите числитель: ");
                n = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введите знаменатель: ");
                d = Convert.ToInt32(Console.ReadLine());
                Fraction f1 = new Fraction(n, d);
                Console.WriteLine($"Создана дробь: {f1.ToString()}\n");

                Console.WriteLine("Создание второй дроби:");
                Console.Write("Введите числитель: ");
                int n2 = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введите знаменатель: ");
                int d2 = Convert.ToInt32(Console.ReadLine());
                Fraction f2 = new Fraction(n2, d2);
                Console.WriteLine($"Создана дробь: {f2.ToString()}\n");

                Console.WriteLine("2.Выполняю операции:");
                Console.WriteLine("Сложение дробей:");
                Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
                Console.WriteLine($"{f1} + 3 = {f1 + 2}");
                Console.WriteLine($"2 + {f2} = {3 + f2}");

                Console.WriteLine("Вычитание дробей:");
                Console.WriteLine($"{f2} - {f1} = {f2 - f1}");
                Console.WriteLine($"{f2} - 2 = {f2 - 1}");
                Console.WriteLine($"4 - {f1} = {2 - f1}");

                Console.WriteLine("Произведение дробей:");
                Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
                Console.WriteLine($"{f1} * 2 = {f1 * 3}");
                Console.WriteLine($"3 * {f2} = {4 * f2}");

                Console.WriteLine("Деление дробей:");
                Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
                Console.WriteLine($"{f2} / 2 = {f2 / 2}");
                Console.WriteLine($"2 / {f1} = {2 / f1}");

                Console.WriteLine();

                Console.WriteLine("Создать ещё дробь для длинных вычислений:");
                Console.Write("Введите числитель: ");
                int n3 = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введите знаменатель: ");
                int d3 = Convert.ToInt32(Console.ReadLine());
                Fraction f3 = new Fraction(n3, d3);
                Console.WriteLine($"Создана дробь: {f3.ToString()}\n");

                Fraction result = f1.Sum(f2).Div(f3).Sub(3);
                Console.WriteLine($"({f1} + {f2}) / {f3} - 3 = {result}\n");

                Console.WriteLine("3.Сравниваю дроби");

                Fraction f5 = new Fraction(1, 2);
                Fraction f6 = new Fraction(2, 4);
                Fraction f7 = new Fraction(1, 3);

                Console.WriteLine($"f5 = {f5}");
                Console.WriteLine($"f6 = {f6}");
                Console.WriteLine($"f7 = {f7}");

                Console.WriteLine($"{f5} = {f6}");
                Console.WriteLine($"Сравниваю f5 и f6: {f5.Equals(f6)}");
                Console.WriteLine($"{f6} != {f7}");
                Console.WriteLine($"Сравниваю f6 и f7: {f6.Equals(f7)}");
                Console.WriteLine();

                Console.WriteLine("4.Клонирование (ICloneable)");

                Fraction original = new Fraction(3, 7);
                Fraction clone = (Fraction)original.Clone();

                Console.WriteLine($"Оригинал: {original}");
                Console.WriteLine($"Клон: {clone}");

                // Изменяем оригинал
                original.SetNumerator(5);
                Console.WriteLine($"\nПосле изменения оригинала:");
                Console.WriteLine($"Оригинал: {original}");
                Console.WriteLine($"Клон: {clone} (не изменился)\n");

                Console.WriteLine("5.Интерфейс IFraction и кеширование");

                IFraction cachedFraction = new Fraction(2, 3);

                Console.WriteLine($"Дробь: {cachedFraction}");

                // Первый вызов - вычисление
                Console.WriteLine($"GetValue() (вычисление): {cachedFraction.GetValue()}");

                // Второй вызов - из кэша
                Console.WriteLine($"GetValue() (из кэша): {cachedFraction.GetValue()}");

                // Изменяем числитель - кэш сбрасывается
                cachedFraction.SetNumerator(4);
                Console.WriteLine($"\nПосле SetNumerator(4): {cachedFraction}");
                Console.WriteLine($"GetValue() (новое вычисление): {cachedFraction.GetValue()}");
                Console.WriteLine($"GetValue() (из кэша): {cachedFraction.GetValue()}");

                // Изменяем знаменатель - кэш сбрасывается
                cachedFraction.SetDenominator(5);
                Console.WriteLine($"\nПосле SetDenominator(5): {cachedFraction}");
                Console.WriteLine($"GetValue() (новое вычисление): {cachedFraction.GetValue()}");
                break;
        }
        
    
    }
}