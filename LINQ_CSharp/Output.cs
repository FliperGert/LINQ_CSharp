using System;
using System.Collections.Generic;

namespace LINQ_CSharp
{
    public class Output
    {
        public static void PrintList<T>(List<T> list)
        {
            if (list == null || list.Count == 0)
            {
                Console.WriteLine("Список пуст.\n");
                return;
            }

            int bottom = Check.InputInt($"Введите начальную границу (от 1 до {list.Count}):", 1, list.Count);
            int up = Check.InputInt($"Введите конечную границу (от {bottom} до {list.Count}):", bottom, list.Count);

            for (int i = bottom - 1; i <= up - 1; i++)
            {
                Console.WriteLine(list[i].ToString());
            }
            Console.WriteLine();
        }
    }
}
