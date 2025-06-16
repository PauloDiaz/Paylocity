using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePaychecks
{
    internal class Paycheck
    {
       public int PayWeekNumber { get; set; }
       public DateTime PayDate { get; set; }
       public double WeeklySalary { get; set; }
       public double BaseWeeklyCostBenefit { get; set; }
       public double additionalBaseWeeklyCostBenefit { get; set; }
       public double additionalWeekly2PercentBenefit { get; set; }
       public double additionalWeeklyBenefitDependedOver50 { get; set; }
       public double totalWeeklyIncome { get; set; }
       public double additionalWeeklyCostBenefit { get; set; }

        public Paycheck() { }

        public int getNextWeekNumber()
        {
            //To-Do:    Code to retrieve next week number from the DB
            return 0;
        }

    }
}
