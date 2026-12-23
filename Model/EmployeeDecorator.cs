using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public abstract class EmployeeDecorator : Employee
    {
        public Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee, IBankService bankService, int id) : base(bankService, id) 
        {
            Employee = employee;
            BaseSalary = employee.BaseSalary;
            Name = employee.Name;
        }
    }
}
