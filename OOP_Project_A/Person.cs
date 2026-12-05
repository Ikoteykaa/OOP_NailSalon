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

        public Person(string name, string phoneNumber)
        {
            throw new NotImplementedException();
        }
        public string GetInfo()
        {
            throw new NotImplementedException();
        }
    }
}
