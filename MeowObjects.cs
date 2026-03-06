using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    /// <summary>
    /// Класс с методом для работы с мяукающими объектами
    /// </summary>
    public class MeowObjects
    {
        /// <summary>
        /// Каждый элемент массива - мякающий объект и каждый реализует интерфейс.
        /// </summary>
        /// <param name="meows">Массив мяукающих объектов</param>
        public static void meowCount(IMeow[] meows)
        {
            foreach (var m in meows)
            {
                m.meow();
            }
        }
    }
}
