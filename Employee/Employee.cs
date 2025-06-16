using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeePaychecks
{
    internal class Employee
    {

        //Employee monthly base cost benefit
        const int BaseCostBenefit = 1000;
        //Base cost benefit per month for each dependent
        const int AdditionalCostBenefit = 600;
        //Additional cost benefit per month for each dependent over 50 YO
        const int AdditionalCostBenefitOver50 = 200;
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public DateTime HireDate { get; set; }
        public double Salary { get; set; }
        public List<Dependent> Dependents { get; set; }

        public Employee() {
        }

        public Employee(int id) {
            Id = id;
            getEmployeeDetails(Id);
        }

        private void getEmployeeDetails(int Id)
        {
            //This is a hardcoded version of what would be retrieval of information from the DB
            //to get the Employee details along with his dependents
            DepartmentId = 1 + Id;
            FirstName = "Paulo"; //+ Id.ToString();
            LastName = "Diaz"; //+ Id.ToString();
            DateOfBirth = new DateTime(2000, 12, 25);
            Age = 24;
            HireDate = new DateTime(2023, 12, 01);
            Salary = 5000;
            Dependents = new List<Dependent>();
            Dependents.Add(new Partner(true, "Spouse Name" + Id.ToString(), new DateTime(2001, 07, 15), 23, "female", "Cuban", "Main st 123"));
            Dependents.Add(new Child(true, "1st Child Name" + Id.ToString(), new DateTime(2020, 07, 15), 4, "female", "Cuban", "Main st 123"));
            Dependents.Add(new Child(true, "2nd Child Name" + Id.ToString(), new DateTime(2023, 08, 10), 1, "male", "Cuban", "Main st 123"));

        }

        public Paycheck CalculatePayCheck() {
            Paycheck paycheck = new Paycheck();
            double yearSalary = Salary * 12;
            paycheck.WeeklySalary = Salary / 4;
            paycheck.totalWeeklyIncome += paycheck.WeeklySalary;

            if (yearSalary > 80000)
            {
                paycheck.additionalWeekly2PercentBenefit = (Salary * 0.02) / 4;
                paycheck.totalWeeklyIncome += paycheck.additionalWeekly2PercentBenefit;
            }
            paycheck.BaseWeeklyCostBenefit = BaseCostBenefit / 4;
            paycheck.totalWeeklyIncome += paycheck.BaseWeeklyCostBenefit;

            //getEmployeeDetails(10);
            foreach (Dependent dependent in Dependents)
            { 
                    paycheck.additionalWeeklyCostBenefit += AdditionalCostBenefit / 4;
                if (dependent.Age >= 50)
                {
                    paycheck.additionalWeeklyBenefitDependedOver50 += (AdditionalCostBenefitOver50 / 4);
                }
            }

            paycheck.totalWeeklyIncome += paycheck.additionalWeeklyCostBenefit;
            paycheck.totalWeeklyIncome += paycheck.additionalWeeklyBenefitDependedOver50;

            paycheck.PayDate = DateTime.Now;
            paycheck.PayWeekNumber = paycheck.getNextWeekNumber();

            return paycheck; }

        public bool AddPartner()
        {
            if (Dependents.OfType<Partner>().Count() > 0)
            {
                //There can only be one partner either wife or domestic partner for an Employee.
                //Select an potential edit option insead
                return false;
            }
            //Add Partner for the employee
            Dependents.Add(new Partner());
            return true;
        }

        public bool AddChild()
        {
            //Add a new child for the employee
            Dependents.Add(new Child());
            return true; 
        }

        public List<Paycheck> Viewpaycheck(DateTime toDate)
        {
            List<Paycheck> paychecks = new List<Paycheck>();
            //Retrieve paychecks for Employee.Id from the provided date backwards
            //To-Do: Retrieve employee paycheks from the DB
            return paychecks;
        }
    }
}
