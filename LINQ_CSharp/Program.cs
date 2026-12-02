using NPOI.HSSF.Record;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LINQ_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:/Users/Maksim/Desktop/LR5-var13.xls";
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не найден");
                return;
            }

            IWorkbook workbook;
            using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                workbook = WorkbookFactory.Create(file);
            }

            ISheet sheetAccounts = workbook.GetSheet("Счета");
            List<Account> listAccounts = new List<Account>();

            foreach (IRow record in sheetAccounts.Cast<IRow>().Skip(1))
            {
                if (record == null || GetCellValue(record.GetCell(0)) == null) continue;

                listAccounts.Add(new Account(
                    Convert.ToUInt32(GetCellValue(record.GetCell(0))),
                    Convert.ToString(GetCellValue(record.GetCell(1)))?.Trim(),
                    ParseExcelDate(GetCellValue(record.GetCell(2)))
                ));
            }


            ISheet sheetCurrency = workbook.GetSheet("Курс валют");
            List<CurrencyRate> listCurrency = new List<CurrencyRate>();

            foreach (IRow record in sheetCurrency.Cast<IRow>().Skip(1))
            {
                if (record == null || GetCellValue(record.GetCell(0)) == null) continue;

                listCurrency.Add(new CurrencyRate(
                    Convert.ToUInt32(GetCellValue(record.GetCell(0))),
                    Convert.ToString(GetCellValue(record.GetCell(1)))?.Trim(),
                    Convert.ToString(GetCellValue(record.GetCell(3)))?.Trim(), 
                    Convert.ToDecimal(GetCellValue(record.GetCell(2)))         
                ));
            }

            ISheet sheetOperation = workbook.GetSheet("Поступления");
            List<Operation> listOperation = new List<Operation>();

            foreach (IRow record in sheetOperation.Cast<IRow>().Skip(1))
            {
                if (record == null || GetCellValue(record.GetCell(0)) == null) continue;

                listOperation.Add(new Operation(
                    Convert.ToUInt32(GetCellValue(record.GetCell(0))),
                    Convert.ToUInt32(GetCellValue(record.GetCell(1))),
                    Convert.ToUInt32(GetCellValue(record.GetCell(2))),
                    ParseExcelDate(GetCellValue(record.GetCell(3))),
                    Convert.ToDecimal(GetCellValue(record.GetCell(4)))
                ));
            }

            Console.WriteLine($"Загружено: счетов = {listAccounts.Count}," +
                $" валют = {listCurrency.Count}, операций = {listOperation.Count}");

            bool work = true;
            int n;
            while (work)
            {
                Console.WriteLine("------Действия------");
                Console.WriteLine("1.Просмотр открытых счетов");
                Console.WriteLine("2.Просмотр курс валют");
                Console.WriteLine("3.Просмотр операций у счета");
                Console.WriteLine("4.Добавление операций");
                Console.WriteLine("5.Добавление курса валюты");
                Console.WriteLine("6.Добавление счета");
                Console.WriteLine("7.Удаление операции у счета");
                Console.WriteLine("8.Удаление счета");
                Console.WriteLine("0.Закрыть приложение");

                n = Check.InputInt("Выберете действие:", 0, 8);
                
                switch (n)
                {
                    case 1:
                        {
                            Console.WriteLine("Выберите промежуток, который нужно вывести:");
                            Output.PrintList(listAccounts);
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("Выберите промежуток, который нужно вывести:");
                            Output.PrintList(listCurrency);
                            break;
                        }
                    case 3:
                        {
                            int id = Check.InputInt($"Введите ID счета(от 1 до {listAccounts.Count}):");

                            var listIDOperation = from op in listOperation where op.IDAccount == (ulong)id select op;
                            Console.WriteLine("Выберите промежуток, который нужно вывести:");
                            Output.PrintList(listIDOperation.ToList());
                            break;
                        }
                    case 4:
                        {

                            int idAccount = Check.InputInt($"Введите ID счета(от 1 до {listAccounts.Count}):");
                            if (!listAccounts.Any(acc => acc.ID == (ulong)idAccount))
                            {
                                Console.WriteLine("Такого счета не существует");
                                break;
                            }

                            string nameCurrency = Check.InputString("Введите буквенный код валюты:");
                            if (!(from c in listCurrency select c.CharCode).ToList().Contains(nameCurrency)){
                                Console.WriteLine("Валюты с таким кодом не существует");
                                break;
                            }

                            decimal sum = Check.InputDecimal("Введите сумму операции:");

                            listOperation.Add(new Operation(
                                (from op in listOperation select op.ID).Max() + 1,
                                (ulong)idAccount,
                                (from c in listCurrency where c.CharCode == nameCurrency select c.ID).First(),
                                DateTime.Now,
                                sum));
                            break;

                        }
                    case 5:
                        {
                            int id = Check.InputInt($"Введите ID валюты(от 1 до {int.MaxValue}):", 1, int.MaxValue);
                            if ((from c in listCurrency select c.ID).ToList().Contains((ulong)id)) 
                            {
                                Console.WriteLine("Валюта с таким ID уже существует");
                                break;
                            }

                            string charCode = Check.InputString("Введите буквенный код валюты(3 символа):");
                            if (charCode.Length != 3)
                            {
                                Console.WriteLine("Неподходящий формат кода");
                                break;
                            }

                            string name = Check.InputString("Введите название валюты:");

                            decimal value = Check.InputDecimal("Введите курс валюты:", 0, decimal.MaxValue);

                            listCurrency.Add(new CurrencyRate((ulong)id, charCode, name, value));
                            break;
                        }
                    case 6:
                        {

                        }

                    default:
                        return;
                }
            }
        }

        public static DateTime ParseExcelDate(object value)
        {
            if (value is DateTime dt) return dt;
            if (value is double d) return DateTime.FromOADate(d);
            return Convert.ToDateTime(value);
        }

        public static object GetCellValue(ICell cell)
        {
            if (cell == null) return null;

            switch (cell.CellType)
            {
                case CellType.String:
                    return cell.StringCellValue;

                case CellType.Numeric:
                    if (DateUtil.IsCellDateFormatted(cell))
                        return cell.DateCellValue;
                    return cell.NumericCellValue;

                case CellType.Boolean:
                    return cell.BooleanCellValue;

                default:
                    return null;
            }
        }


    }
}
