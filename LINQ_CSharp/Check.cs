using System;
using System.Collections.Generic;

namespace LINQ_CSharp
{
    public class Check
    {
        static public bool IsInt(string data)
        {
            return Int32.TryParse(data, out _);
        }

        static public bool IsDecimal(string data)
        {
            return Decimal.TryParse(data, out _);
        }

        static public int InputInt(string info)
        {
            string data;

            do
            {
                Console.WriteLine(info);
                data = Console.ReadLine();

                if (!IsInt(data))
                {
                    Console.WriteLine("Вы ввели не целое число, повторите попытку");
                }
            }
            while (!IsInt(data));

            return Int32.Parse(data);
        }

        static public int InputInt(string info, int min, int max)
        {
            int number;

            do
            {
                number = InputInt(info);

                if (number < min || number > max)
                {
                    Console.WriteLine($"Число должно быть от {min} до {max}, повторите попытку");
                }
            }
            while (number < min || number > max);

            return number;
        }

        static public decimal InputDecimal(string info)
        {
            string data;

            do
            {
                Console.WriteLine(info);
                data = Console.ReadLine();

                if (!IsDecimal(data))
                {
                    Console.WriteLine("Вы ввели не дробное число, повторите попытку");
                }
            }
            while (!IsDecimal(data));

            return Decimal.Parse(data);
        }

        static public decimal InputDecimal(string info, decimal min, decimal max)
        {
            decimal number;

            do
            {
                number = InputDecimal(info);

                if (number < min || number > max)
                {
                    Console.WriteLine($"Число должно быть от {min} до {max}, повторите попытку");
                }
            }
            while (number < min || number > max);

            return number;
        }

        static public string InputString(string info)
        {
            string data;

            do
            {
                Console.WriteLine(info);
                data = Console.ReadLine();

                if (data == null || data.Trim() == "")
                {
                    Console.WriteLine("Строка не должна быть пустой, повторите попытку");
                }
            }
            while (data == null || data.Trim() == "");

            return data.Trim();
        }
    }
}
