using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePaychecks
{
    internal class Child: Dependent
    {
       
        //Determine if Child is adopted or biological for future benefits or document revision
        bool IsBiological { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }
        public string Nationality { get; set; }
        public string Address { get; set; }

        public Child() { }
        public Child(bool isBiological, string name, DateTime dateOfBirth, int age, string sex, string nationality, string address)
        {
            IsBiological = isBiological;
            this.Name = name;
            this.DateOfBirth = dateOfBirth;
            this.Age = age;
            this.Sex = sex;
            this.Nationality = nationality;
            this.Address = address;
        }
    }
}
