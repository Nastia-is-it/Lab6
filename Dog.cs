using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    /// <summary>
    /// Класс собаки (так же реализует интерфейс)
    /// </summary>
    public class Dog : IMeow
    {
        private string name;
        /// <summary>
        /// Конструктор собаки
        /// </summary>
        /// <param name="name">Имя собаки</param>
        public Dog(string name)
        {
            this.name = name;
        }
        /// <summary>
        /// Собака гавкает, звук "гав" можно реализовать с использованием интерфейса.
        /// </summary>
        public void meow()
        {
            Console.WriteLine($"{name}: гав!");
        }
        /// <summary>
        /// Повторение "гав" собаки
        /// </summary>
        /// <param name="n">Количество повторений</param>
        public void meow(int n)
        {
            string m = "";
            if (n <= 0)
            {
                return;
            }
            for (int i = 0; i < n; i++)
            {
                m += "гав";
            }
            Console.WriteLine($"{name}: {m}!");
        }
        /// <summary>
        /// Имя созданной собаки
        /// </summary>
        /// <returns>"Пёс: Имя"</returns>
        public override string ToString()
        {
            return $"Пёс: {name}";
        }
    }
}
