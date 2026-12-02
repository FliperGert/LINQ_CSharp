using System;

namespace LINQ_CSharp
{
    public class CurrencyRate
    {
        private ulong _id;
        private string _charCode;
        private string _name;
        private decimal _value;


        public CurrencyRate(ulong id, string charCode, string name, decimal value)
        {
            ID = id;
            CharCode = charCode;
            Name = name;
            Value = value;

        }

        public ulong ID
        {
            private set { _id = value; }
            get { return _id; }
        }

        public string CharCode
        {
            private set { _charCode = value; }
            get { return _charCode; }
        }

        public string Name
        {
            private set { _name = value; }
            get { return _name; }
        }

        public decimal Value
        {
            set { if (value < 0) 
                {
                    throw new ArgumentException("Значение валюты не может быть отрицательным");
                }
                else
                {
                    _value = value;
                }
            }
            get { return _value; }
        }

        public override string ToString()
        {
            return $"Валюта {Name} с id {ID} с буквенным кодом {CharCode} со значением {Value}";
        }
    }
}
