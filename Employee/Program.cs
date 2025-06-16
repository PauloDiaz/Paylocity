using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePaychecks
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Employee employee = new Employee(10);
            employee.CalculatePayCheck();

            //Show data in Console
            Console.WriteLine("Employee data and Payment Infornmation\n\r");
            Console.WriteLine("DepartmentID: " + employee.DepartmentId.ToString());
            Console.WriteLine("  First Name: " + employee.FirstName.ToString());
            Console.WriteLine("   Last Name: " + employee.LastName.ToString());
            Console.WriteLine("         Age: " + employee.Age.ToString());
            Console.WriteLine("   Hire Date: " + employee.HireDate.ToString());
            Console.WriteLine("      Salary: " + employee.Salary.ToString());
        }
    }
}
