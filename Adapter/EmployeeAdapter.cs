using System;
using System.Collections.Generic;

namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesArray)
        {
            List<Employee> employees = new();

            int rows = employeesArray.GetLength(0);

            for (int i = 0; i < rows; i++)
            {
                int id = int.Parse(employeesArray[i, 0]);
                string name = employeesArray[i, 1];
                string designation = employeesArray[i, 2];
                decimal salary = decimal.Parse(employeesArray[i, 3]);

                employees.Add(new Employee(id, name, designation, salary));
            }

            Console.WriteLine("Adapter converted array to List<Employee>.\n");
            thirdPartyBillingSystem.ProcessSalary(employees);
        }
    }
}