using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePaychecks
{
    internal class Partner:Dependent
    {
        // Determine if partner is a legal spouse or domestic partner for future benefits
        bool  IsLegalSpouse { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }
        public  string Nationality { get; set; }
        public string Address { get; set; }

        public Partner() { }

        public Partner(bool isLegalSpouse, string name, DateTime dateOfBirth, int age, string sex, string nationality, string address)
        {
            IsLegalSpouse = isLegalSpouse;
            this.Name = name;
            this.DateOfBirth = dateOfBirth;
            this.Age = age;
            this.Sex = sex;
            this.Nationality = nationality;
            this.Address = address;
        }
    }
}
