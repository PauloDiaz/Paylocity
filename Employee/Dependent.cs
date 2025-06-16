using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePaychecks
{
    internal interface Dependent
    {
        string Name { get; set; }
        DateTime DateOfBirth { get; set; }
        int Age { get; set; }
        string Sex { get; set; }
        string Nationality { get; set; }
        string Address { get; set; }

    }
}