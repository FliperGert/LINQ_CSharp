using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_CSharp
{
    public class Operation
    {
        private ulong _id;
        private ulong _idAccount;
        private ulong _idCurrencyRate;
        private DateTime _date;
        private decimal _sum;

        public Operation(ulong id, ulong idAccount, ulong idCurrencyRate, DateTime date, decimal sum)
        {
            ID = id;
            IDAccount = idAccount;
            IDCurrencyRate = idCurrencyRate;
            Date = date;
            Sum = sum;
        }

        public ulong ID
        {
            private set { _id = value; }
            get {  return _id; }
        }

        public ulong IDAccount
        {
            private set { _idAccount = value; }
            get { return _idAccount; }
        }

        public ulong IDCurrencyRate
        {
            private set { _idCurrencyRate = value; }
            get { return _idCurrencyRate; }
        }

        public DateTime Date
        {
            private set { _date = value; }
            get { return _date; }
        }

        public decimal Sum
        {
            set { _sum = value; }
            get { return _sum; }
        }

        public override string ToString()
        {
            return $"Операция\n" +
                $"номер: {ID}\n" +
                $"ID аккаунта: {IDAccount}\n" +
                $"в валюте (ID): {IDCurrencyRate}\n" +
                $"дата операции: {Date.Day}\n" +
                $"сумма: {Sum}\n";
        }
    }
}
