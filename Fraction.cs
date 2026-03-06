using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    public interface IFraction
    {
        /// <summary>
        /// Получить вещественное значение дроби
        /// </summary>
        double GetValue();

        /// <summary>
        /// Установить числитель
        /// </summary>
        /// <param name="numerator">Новый числитель</param>
        void SetNumerator(int numerator);

        /// <summary>
        /// Установить знаменатель
        /// </summary>
        /// <param name="denominator">Новый знаменатель (не может быть отрицательным)</param>
        void SetDenominator(int denominator);
    }
    public class Fraction : ICloneable, IFraction
    {
        private int numerator;
        private int denominator;
        private double? cachedRealValue; // для кэширования (задание 4)

        /// <summary>
        /// Конструктор дроби
        /// </summary>
        /// <param name="numerator">Числитель</param>
        /// <param name="denominator">Знаменатель (не может быть отрицательным)</param>
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен 0");
            if (denominator < 0)
                throw new ArgumentException("Знаменатель не может быть отрицательным");

            this.numerator = numerator;
            this.denominator = denominator;
            NormalizeSign();
        }

        /// <summary>
        /// Конструктор из целого числа
        /// </summary>
        /// <param name="number">Целое число</param>
        public Fraction(int number) : this(number, 1) { }

        /// <summary>
        /// Нормализация знака (перенос минуса в числитель)
        /// </summary>
        private void NormalizeSign()
        {
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
        }

        /// <summary>
        /// Наибольший общий делитель
        /// </summary>
        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        /// <summary>
        /// Строковое представление дроби
        /// </summary>
        /// <returns>Формат "числитель/знаменатель"</returns>
        public override string ToString()
        {
            if (denominator == 1)
                return numerator.ToString();
            return $"{numerator}/{denominator}";
        }

        /// <summary>
        /// Сложение с дробью
        /// </summary>
        public static Fraction operator +(Fraction a, Fraction b)
        {
            int newNumerator = a.numerator * b.denominator + b.numerator * a.denominator;
            int newDenominator = a.denominator * b.denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        /// <summary>
        /// Сложение с целым числом
        /// </summary>
        public static Fraction operator +(Fraction a, int b)
        {
            return a + new Fraction(b);
        }

        /// <summary>
        /// Сложение целого числа с дробью
        /// </summary>
        public static Fraction operator +(int a, Fraction b)
        {
            return new Fraction(a) + b;
        }

        /// <summary>
        /// Вычитание дроби
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            int newNumerator = a.numerator * b.denominator - b.numerator * a.denominator;
            int newDenominator = a.denominator * b.denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        /// <summary>
        /// Вычитание целого числа
        /// </summary>
        public static Fraction operator -(Fraction a, int b)
        {
            return a - new Fraction(b);
        }

        /// <summary>
        /// Вычитание дроби из целого числа
        /// </summary>
        public static Fraction operator -(int a, Fraction b)
        {
            return new Fraction(a) - b;
        }

        /// <summary>
        /// Умножение на дробь
        /// </summary>
        public static Fraction operator *(Fraction a, Fraction b)
        {
            int newNumerator = a.numerator * b.numerator;
            int newDenominator = a.denominator * b.denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        /// <summary>
        /// Умножение на целое число
        /// </summary>
        public static Fraction operator *(Fraction a, int b)
        {
            return a * new Fraction(b);
        }

        /// <summary>
        /// Умножение целого числа на дробь
        /// </summary>
        public static Fraction operator *(int a, Fraction b)
        {
            return new Fraction(a) * b;
        }

        /// <summary>
        /// Деление на дробь
        /// </summary>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");

            int newNumerator = a.numerator * b.denominator;
            int newDenominator = a.denominator * b.numerator;
            return new Fraction(newNumerator, newDenominator);
        }

        /// <summary>
        /// Деление на целое число
        /// </summary>
        public static Fraction operator /(Fraction a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль");
            return a / new Fraction(b);
        }

        /// <summary>
        /// Деление целого числа на дробь
        /// </summary>
        public static Fraction operator /(int a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            return new Fraction(a) / b;
        }


        /// <summary>
        /// Сложение с дробью
        /// </summary>
        public Fraction Sum(Fraction other)
        {
            return this + other;
        }

        /// <summary>
        /// Сложение с целым числом
        /// </summary>
        public Fraction Sum(int number)
        {
            return this + number;
        }

        /// <summary>
        /// Вычитание дроби
        /// </summary>
        public Fraction Sub(Fraction other)
        {
            return this - other;
        }

        /// <summary>
        /// Вычитание целого числа
        /// </summary>
        public Fraction Sub(int number)
        {
            return this - number;
        }

        /// <summary>
        /// Умножение на дробь
        /// </summary>
        public Fraction Mult(Fraction other)
        {
            return this * other;
        }

        /// <summary>
        /// Умножение на целое число
        /// </summary>
        public Fraction Mult(int number)
        {
            return this * number;
        }

        /// <summary>
        /// Деление на дробь
        /// </summary>
        public Fraction Div(Fraction other)
        {
            return this / other;
        }

        /// <summary>
        /// Деление на целое число
        /// </summary>
        public Fraction Div(int number)
        {
            return this / number;
        }

        /// <summary>
        /// Переопределение Equals для сравнения дробей
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Fraction))
                return false;

            Fraction other = (Fraction)obj;
            // Приводим к общему знаменателю для сравнения
            return this.numerator * other.denominator == other.numerator * this.denominator;
        }

        /// <summary>
        /// Переопределение GetHashCode
        /// </summary>
        public override int GetHashCode()
        {
            // Приводим к несократимому виду для корректного хеша
            int gcd = GCD(Math.Abs(numerator), denominator);
            int reducedNum = numerator / gcd;
            int reducedDen = denominator / gcd;
            return HashCode.Combine(reducedNum, reducedDen);
        }

        /// <summary>
        /// Клонирование дроби (реализация ICloneable)
        /// </summary>
        /// <returns>Новый объект дроби с теми же значениями</returns>
        public object Clone()
        {
            return new Fraction(this.numerator, this.denominator);
        }

        /// <summary>
        /// Получение вещественного значения (с кэшированием)
        /// </summary>
        public double GetValue()
        {
            if (cachedRealValue == null)
            {
                cachedRealValue = (double)numerator / denominator;
            }
            return cachedRealValue.Value;
        }

        /// <summary>
        /// Установка числителя
        /// </summary>
        public void SetNumerator(int numerator)
        {
            this.numerator = numerator;
            cachedRealValue = null; // сброс кэша
            NormalizeSign();
        }

        /// <summary>
        /// Установка знаменателя
        /// </summary>
        public void SetDenominator(int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен 0");
            if (denominator < 0)
                throw new ArgumentException("Знаменатель не может быть отрицательным");

            this.denominator = denominator;
            cachedRealValue = null; // сброс кэша
            NormalizeSign();
        }

    }
}
