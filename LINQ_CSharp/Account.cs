using System;

namespace LINQ_CSharp
{
    public class Account
    {
        private ulong _id;
        private string _name;
        private DateTime _dayOpen;

        public Account(ulong id, string name, DateTime dayOpen)
        {
            ID = id;
            Name = name;
            DayOpen = dayOpen;
        }

        public ulong ID
        {
            private set { _id = value; }
            get { return _id; }
        }

        public string Name
        {
            set { _name = value; }
            get { return _name; }
        }

        public DateTime DayOpen
        {
            private set { _dayOpen = value; }
            get { return _dayOpen; }
        }

        public override string ToString()
        {
            return $"Аккаунт с номером: {ID}, владелец: {Name}, дата создания: {DayOpen:dd.MM.yyyy}";
        }
    }
}
