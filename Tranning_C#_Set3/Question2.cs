//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Tranning_C__Set3
//{

//    //record Employee(string Name, string Department, string Designation, decimal Salary);

//   public class Employee
//    {
//        public string Name { get; set; }
//        public string Department { get; set; }
//        public string Designation {  get; set; }
//        public decimal Salary { get; set; }


//        public Employee(string name , string department , string designation , decimal salary)
//        {
//            Name = name;
//            Department = department;
//            Designation = designation;
//            Salary = salary;
//        }
//    }

//    internal class Question2
//    {
//        static void Main(string[] args)
//        {

//            List<Employee> listEmp = new List<Employee>()
//            {
//               new Employee("Vishal" , "IT" , "JR.Developer" , 7735),
//               new Employee("Amit", "HR", "Manager", 4500),
//               new Employee("Ravi", "Finance", "Accountant", 7000),
//               new Employee("Neha", "IT", "Tester", 5000),
//               new Employee("Priya", "Admin", "Clerk", 3000)

//            };

//            foreach(Employee emp in listEmp)
//            {
//                Console.WriteLine($"{emp.Name} - {emp.Department} - {emp.Designation} - {emp.Salary}");
//            }





//        }
//    }
//}
