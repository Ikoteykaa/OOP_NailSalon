using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NailSalon
{
    public abstract class Person
    {
        private string name;
        private string phoneNumber;
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ім'я не може бути порожнім.");
                }
                name = value.Trim();
            }
        }
        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Номер телефону не може бути порожнім.");
                    int digits = 0;
                    foreach (var item in value)
                        if (char.IsDigit(item)) digits++;
                        if (digits < 10)
                            throw new ArgumentException("Номер телефону має містити щонайменше 10 цифр.");
                        phoneNumber = value.Trim();
            }
        }
        public abstract string Role { get; }


        public Person(string name, string phoneNumber)
        {
            Name = name;
            PhoneNumber = phoneNumber;
        }
        public virtual string GetInfo()
        {
            return$"{Role}:{Name},тел.{PhoneNumber}";
        }
        public override string ToString()
        {
            return GetInfo();
        }
    }
}
