using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_CSharp
{
    public class Output
    {
        public static void PrintList<T>(List<T> list)
        {
            int bottom = Check.InputInt($"Введите начальную границу(от 1 до {list.Count-1}):", 1, list.Count - 1);
            int up = Check.InputInt($"Введите конечную границу(от {bottom} до {list.Count}):", bottom, list.Count);

            for (int i = bottom-1; i <= up-1; i++)
            {
                Console.WriteLine(list[i].ToString());
            }
            Console.WriteLine();
        }


    }
}
