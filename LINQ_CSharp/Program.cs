using System;
using System.IO;
using System.Linq;

namespace LINQ_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:/Users/Maksim/Desktop/LR5-var13.xls";
            BankService db = new BankService(filePath);

            try
            {
                db.LoadFromExcel();
                Console.WriteLine($"Загружено: счетов = {db.Accounts.Count}, валют = {db.Currencies.Count}, операций = {db.Operations.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
                return;
            }

            bool work = true;
            while (work)
            {
                Console.WriteLine("\n------Действия------");
                Console.WriteLine("1. Просмотр открытых счетов");
                Console.WriteLine("2. Просмотр курса валют");
                Console.WriteLine("3. Просмотр операций у счета");
                Console.WriteLine("4. Добавление операции");
                Console.WriteLine("5. Добавление курса валюты");
                Console.WriteLine("6. Добавление счета");
                Console.WriteLine("7. Удаление операции у счета");
                Console.WriteLine("8. Удаление счета");
                Console.WriteLine("9. 4 LINQ-запроса (по заданию)");
                Console.WriteLine("10. Сохранение изменений");
                Console.WriteLine("0. Закрыть приложение");

                int n = Check.InputInt("Выберите действие:", 0, 10);

                switch (n)
                {
                    case 1:
                        Console.WriteLine("Выберите промежуток, который нужно вывести:");
                        Output.PrintList(db.Accounts);
                        break;

                    case 2:
                        Console.WriteLine("Выберите промежуток, который нужно вывести:");
                        Output.PrintList(db.Currencies);
                        break;

                    case 3:
                        {
                            int maxId = db.Accounts.Any() ? (int)db.Accounts.Max(a => a.ID) : 1;
                            int id = Check.InputInt($"Введите ID счета (от 1 до {maxId}):", 1, maxId);
                            if (!db.Accounts.Any(acc => acc.ID == (ulong)id))
                            {
                                Console.WriteLine("Такого счета не существует");
                                break;
                            }

                            var ops = db.Operations.Where(op => op.IDAccount == (ulong)id).ToList();
                            Console.WriteLine("Выберите промежуток, который нужно вывести:");
                            Output.PrintList(ops);
                            break;
                        }

                    case 4:
                        {
                            int maxId = db.Accounts.Any() ? (int)db.Accounts.Max(a => a.ID) : 1;
                            int idAccount = Check.InputInt($"Введите ID счета (от 1 до {maxId}):", 1, maxId);
                            if (!db.Accounts.Any(acc => acc.ID == (ulong)idAccount))
                            {
                                Console.WriteLine("Такого счета не существует");
                                break;
                            }

                            string charCode = Check.InputString("Введите буквенный код валюты:").ToUpper();
                            if (!db.Currencies.Any(c => c.CharCode == charCode))
                            {
                                Console.WriteLine("Валюты с таким кодом не существует");
                                break;
                            }

                            decimal sum = Check.InputDecimal("Введите сумму операции:");
                            db.AddOperation((ulong)idAccount, charCode, sum);
                            Console.WriteLine("Операция успешно добавлена");
                            break;
                        }

                    case 5:
                        {
                            int id = Check.InputInt($"Введите ID валюты (от 1 до {int.MaxValue}):", 1, int.MaxValue);
                            if (db.Currencies.Any(c => c.ID == (ulong)id))
                            {
                                Console.WriteLine("Валюта с таким ID уже существует");
                                break;
                            }

                            string charCode = Check.InputString("Введите буквенный код валюты (3 символа):").ToUpper();
                            if (charCode.Length != 3 || db.Currencies.Any(c => c.CharCode == charCode))
                            {
                                Console.WriteLine("Неподходящий формат кода или такой код уже существует");
                                break;
                            }

                            string name = Check.InputString("Введите название валюты:");
                            decimal value = Check.InputDecimal("Введите курс валюты:", 0, decimal.MaxValue);
                            db.AddCurrency((ulong)id, charCode, name, value);
                            Console.WriteLine("Валюта успешно добавлена");
                            break;
                        }

                    case 6:
                        {
                            int minId = db.Accounts.Any() ? (int)db.Accounts.Max(a => a.ID) + 1 : 1;
                            int id = Check.InputInt($"Введите ID счета (от {minId}):", minId, int.MaxValue);
                            string name = Check.InputString("Введите ФИО владельца:");
                            db.AddAccount((ulong)id, name);
                            Console.WriteLine("Счет успешно добавлен");
                            break;
                        }

                    case 7:
                        {
                            int maxId = db.Accounts.Any() ? (int)db.Accounts.Max(a => a.ID) : 1;
                            int id = Check.InputInt($"Введите ID счета (от 1 до {maxId}):", 1, maxId);
                            int idOp = Check.InputInt("Введите ID операции:", 1, int.MaxValue);

                            if (db.RemoveOperation((ulong)id, (ulong)idOp))
                                Console.WriteLine("Операция успешно удалена");
                            else
                                Console.WriteLine("Счет или операция не найдены");
                            break;
                        }

                    case 8:
                        {
                            int maxId = db.Accounts.Any() ? (int)db.Accounts.Max(a => a.ID) : 1;
                            int idAccount = Check.InputInt($"Введите ID счета (от 1 до {maxId}):", 1, maxId);

                            if (db.RemoveAccount((ulong)idAccount))
                                Console.WriteLine("Счет и все его операции успешно удалены");
                            else
                                Console.WriteLine("Такого счета не существует");
                            break;
                        }

                    case 9:
                        {
                            Console.WriteLine("\n5.1 Самый давний клиент:");
                            Console.WriteLine(db.GetOldestAccount());

                            Console.WriteLine("\n5.2 Статистика по каждой валюте:");
                            foreach (var line in db.GetCurrencyStatistics())
                                Console.WriteLine(line);

                            Console.WriteLine("\n5.3а Топ-5 клиентов с наибольшим оборотом в рублях:");
                            foreach (var line in db.GetTop5ActiveClients())
                                Console.WriteLine(line);

                            Console.WriteLine("\n5.3б Держатель счёта с максимальным начислением в рублях:");
                            Console.WriteLine(db.GetMaxSingleAccrualHolderSurname());
                            break;
                        }

                    case 10:
                        {
                            try
                            {
                                db.SaveToExcel();
                                Console.WriteLine("Изменения успешно сохранены в файл!");
                            }
                            catch (IOException)
                            {
                                Console.WriteLine("Ошибка: закройте файл LR5-var13.xls в Excel и повторите попытку.");
                            }
                            break;
                        }

                    case 0:
                        work = false;
                        break;
                }
            }
        }
    }
}
