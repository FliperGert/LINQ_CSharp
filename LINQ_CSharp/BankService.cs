using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LINQ_CSharp
{
    public class BankService
    {
        public List<Account> Accounts { get; private set; }
        public List<CurrencyRate> Currencies { get; private set; }
        public List<Operation> Operations { get; private set; }

        private IWorkbook _workbook;
        private string _filePath;

        public BankService(string filePath)
        {
            _filePath = filePath;
        }

        public void LoadFromExcel()
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException("Файл базы данных не найден.", _filePath);

            using (FileStream file = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            {
                _workbook = WorkbookFactory.Create(file);
            }

            Accounts = _workbook.GetSheet("Счета").Cast<IRow>().Skip(1)
                .Where(r => r != null && GetCellValue(r.GetCell(0)) != null)
                .Select(r => new Account(
                    Convert.ToUInt32(GetCellValue(r.GetCell(0))),
                    Convert.ToString(GetCellValue(r.GetCell(1)))?.Trim(),
                    ParseExcelDate(GetCellValue(r.GetCell(2)))
                )).ToList();

            Currencies = _workbook.GetSheet("Курс валют").Cast<IRow>().Skip(1)
                .Where(r => r != null && GetCellValue(r.GetCell(0)) != null)
                .Select(r => new CurrencyRate(
                    Convert.ToUInt32(GetCellValue(r.GetCell(0))),
                    Convert.ToString(GetCellValue(r.GetCell(1)))?.Trim(),
                    Convert.ToString(GetCellValue(r.GetCell(3)))?.Trim(),
                    Convert.ToDecimal(GetCellValue(r.GetCell(2)))
                )).ToList();

            Operations = _workbook.GetSheet("Поступления").Cast<IRow>().Skip(1)
                .Where(r => r != null && GetCellValue(r.GetCell(0)) != null)
                .Select(r => new Operation(
                    Convert.ToUInt32(GetCellValue(r.GetCell(0))),
                    Convert.ToUInt32(GetCellValue(r.GetCell(1))),
                    Convert.ToUInt32(GetCellValue(r.GetCell(2))),
                    ParseExcelDate(GetCellValue(r.GetCell(3))),
                    Convert.ToDecimal(GetCellValue(r.GetCell(4)))
                )).ToList();
        }

        public bool RemoveOperation(ulong accountId, ulong operationId)
        {
            var target = Operations.FirstOrDefault(op => op.IDAccount == accountId && op.ID == operationId);
            if (target == null) return false;
            return Operations.Remove(target);
        }

        public bool RemoveAccount(ulong accountId)
        {
            var acc = Accounts.FirstOrDefault(a => a.ID == accountId);
            if (acc == null) return false;

            Operations = Operations.Where(op => op.IDAccount != accountId).ToList();
            return Accounts.Remove(acc);
        }

        public void AddOperation(ulong accountId, string charCode, decimal sum)
        {
            var currency = Currencies.First(c => c.CharCode == charCode);
            ulong nextId = Operations.Any() ? Operations.Max(op => op.ID) + 1 : 1;
            Operations.Add(new Operation(nextId, accountId, currency.ID, DateTime.Now, sum));
        }

        public void AddCurrency(ulong id, string charCode, string name, decimal value)
        {
            Currencies.Add(new CurrencyRate(id, charCode, name, value));
        }

        public void AddAccount(ulong id, string name)
        {
            Accounts.Add(new Account(id, name, DateTime.Now));
        }

        public Account GetOldestAccount()
        {
            return (from a in Accounts
                    orderby a.DayOpen ascending
                    select a).FirstOrDefault();
        }

        public IEnumerable<string> GetCurrencyStatistics()
        {
            return from op in Operations
                   join cur in Currencies on op.IDCurrencyRate equals cur.ID
                   group op by new { cur.CharCode, cur.Name, cur.Value } into info
                   orderby info.Count() descending
                   select $"{info.Key.CharCode} ({info.Key.Name}): операций = {info.Count()}, " +
                          $"приход = {info.Where(x => x.Sum > 0).Sum(x => x.Sum):F2}, " +
                          $"расход = {info.Where(x => x.Sum < 0).Sum(x => x.Sum):F2}, " +
                          $"итого = {info.Sum(x => x.Sum) * info.Key.Value:F2} руб.";
        }

        public IEnumerable<string> GetTop5ActiveClients()
        {
            return (from a in Accounts
                    join op in Operations on a.ID equals op.IDAccount
                    join c in Currencies on op.IDCurrencyRate equals c.ID
                    group new { op, c } by new { a.ID, a.Name } into info
                    let totalRub = info.Sum(x => Math.Abs(x.op.Sum) * x.c.Value)
                    orderby totalRub descending
                    select $"{info.Key.Name} (Счет №{info.Key.ID}) | Операций: {info.Count()} | Оборот: {totalRub:F2} руб.")
                   .Take(5);
        }

        public string GetMaxSingleAccrualHolderSurname()
        {
            var holderName = (from op in Operations
                              join acc in Accounts on op.IDAccount equals acc.ID
                              join cur in Currencies on op.IDCurrencyRate equals cur.ID
                              orderby op.Sum * cur.Value descending
                              select acc.Name).FirstOrDefault();

            if (string.IsNullOrEmpty(holderName)) return "Не найдено";
            return holderName.Split(' ')[0].ToUpper();
        }

        public void SaveToExcel()
        {
            ICellStyle dateStyle = _workbook.CreateCellStyle();
            dateStyle.DataFormat = _workbook.CreateDataFormat().GetFormat("dd.MM.yyyy");

            ISheet sheetAccounts = _workbook.GetSheet("Счета");
            ClearDataRows(sheetAccounts);
            for (int i = 0; i < Accounts.Count; i++)
            {
                IRow row = sheetAccounts.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(Accounts[i].ID);
                row.CreateCell(1).SetCellValue(Accounts[i].Name);
                ICell dateCell = row.CreateCell(2);
                dateCell.SetCellValue(Accounts[i].DayOpen);
                dateCell.CellStyle = dateStyle;
            }

            ISheet sheetCurrency = _workbook.GetSheet("Курс валют");
            ClearDataRows(sheetCurrency);
            for (int i = 0; i < Currencies.Count; i++)
            {
                IRow row = sheetCurrency.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(Currencies[i].ID);
                row.CreateCell(1).SetCellValue(Currencies[i].CharCode);
                row.CreateCell(2).SetCellValue((double)Currencies[i].Value);
                row.CreateCell(3).SetCellValue(Currencies[i].Name);
            }

            ISheet sheetOperation = _workbook.GetSheet("Поступления");
            ClearDataRows(sheetOperation);
            for (int i = 0; i < Operations.Count; i++)
            {
                IRow row = sheetOperation.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(Operations[i].ID);
                row.CreateCell(1).SetCellValue(Operations[i].IDAccount);
                row.CreateCell(2).SetCellValue(Operations[i].IDCurrencyRate);
                ICell dateCell = row.CreateCell(3);
                dateCell.SetCellValue(Operations[i].Date);
                dateCell.CellStyle = dateStyle;
                row.CreateCell(4).SetCellValue((double)Operations[i].Sum);
            }

            using (FileStream fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write))
            {
                _workbook.Write(fs);
            }
        }

        private static DateTime ParseExcelDate(object value)
        {
            if (value is DateTime dt) return dt;
            if (value is double d) return DateTime.FromOADate(d);
            return Convert.ToDateTime(value);
        }

        private static object GetCellValue(ICell cell)
        {
            if (cell == null) return null;
            switch (cell.CellType)
            {
                case CellType.String: return cell.StringCellValue;
                case CellType.Numeric: return DateUtil.IsCellDateFormatted(cell) ? (object)cell.DateCellValue : cell.NumericCellValue;
                case CellType.Boolean: return cell.BooleanCellValue;
                default: return null;
            }
        }

        private static void ClearDataRows(ISheet sheet)
        {
            for (int i = sheet.LastRowNum; i >= 1; i--)
            {
                IRow row = sheet.GetRow(i);
                if (row != null) sheet.RemoveRow(row);
            }
        }
    }
}
