using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Tranning_C__Set3
{

    public class EmployeeComp
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public decimal Salary { get; set; }


        public EmployeeComp(string name, string department, string designation, decimal salary)
        {
            Name = name;
            Department = department;
            Designation = designation;
            Salary = salary;
        }
    }
    internal class Question3
    {
        static void Main(string[] args)
        {
            List<EmployeeComp> employees = new List<EmployeeComp>
        {
            new EmployeeComp("John", "IT", "Developer", 6000),
            new EmployeeComp("Amit", "HR", "Manager", 12000),
            new EmployeeComp("Ravi", "Finance", "Analyst", 25000),
            new EmployeeComp("Neha", "IT", "Tester", 8000),
            new EmployeeComp("Priya", "Admin", "Clerk", 4500),
            new EmployeeComp("Suresh", "IT", "Architect", 55000)
        };


            Dictionary<string, List<EmployeeComp>> dempGroup = employees.GroupBy(e => e.Department).ToDictionary(g => g.Key , g => g.ToList());

            foreach(var item in dempGroup)
            {
               foreach(var emp in item.Value)
                {
                    Console.WriteLine(emp.Name + " " + emp.Salary) ;
                }
            }
                                                           
            



            // Group Of Salary 

            Dictionary<string , List<EmployeeComp>> salaryGroup = employees.GroupBy(e => e.Salary > 50000 ? ">50000" : e.Salary > 20000 ? ">20000" : e.Salary > 10000 ? ">10000" : e.Salary > 5000 ? ">5000" : "<5000" ).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in salaryGroup)
            {
                foreach (var emp in item.Value)
                {
                    Console.WriteLine(emp.Name + " " + emp.Salary);
                }
            }
        }
    }
}
