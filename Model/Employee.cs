using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Shared;
using System.Threading.Tasks;

namespace Model
{
    public abstract class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        /// <summary>
        /// Метод вывода информации о сотруднике
        /// </summary>
        /// <returns>строка доп. информации</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Метод вывода ЗП сотрудника
        /// </summary>
        /// <returns>ЗП сотрудника</returns>
        public double CalculateSalary()
        {
            return BaseSalary;
        }

        /// <summary>
        /// Метод смены банка сотрудника
        /// </summary>
        /// <param name="bankService">банк</param>
        public void ChangeBank(IBankService bankService)
        {
            BankService = bankService;
        }

        public Employee(IBankService bankService, int id)
        {
            Id = id;
            BankService = bankService;
        }

    }
}
