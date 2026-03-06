using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    /// <summary>
    /// Интерфейс для мяукающих объектов
    /// </summary>
    public interface IMeow
    {
        /// <summary>
        /// Издаётся звук один раз
        /// </summary>
        void meow();
    }
    /// <summary>
    /// Класс кот, реализует интерфейс IMeow.
    /// Функции для реализации мяуканья и подсчёта количества мяуканий.
    /// </summary>
    internal class Cat : IMeow
    {
        private string name;
        private int meowCount = 0;
        /// <summary>
        /// Конструктор кота
        /// </summary>
        /// <param name="_name">Имя кота</param>
        public Cat(string _name) 
        {
            name = _name;
        }
        /// <summary>
        /// Мяукнуть один раз
        /// </summary>
        public void meow() 
        {
            Console.WriteLine($"{name}: мяу!");
            meowCount++;
        }
        /// <summary>
        /// Мяукнуть несколько раз подряд
        /// </summary>
        /// <param name="n">Количество мяуканий</param>
        public void meow(int n)
        {
            string m = "";
            if (n <= 0)
            {
                return;
            }
            for (int i = 0; i < n; i++)
            {
                m += "мяу";
            }
            Console.WriteLine($"{name}: {m}!");
            meowCount += n;
        }
        /// <summary>
        /// Имя созданного кота.
        /// </summary>
        /// <returns>"кот: Имя"</returns>
        public override string ToString()
        {
            return $"кот: {name}";
        }
        /// <summary>
         /// Общее количество мяуканий
         /// </summary>
         /// <returns>Количество мяуканий</returns>
        public int GetMeow()
        {
            return meowCount;
        }
    }
}
