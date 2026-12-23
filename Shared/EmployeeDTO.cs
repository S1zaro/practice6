using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class EmployeeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        public double BankSalary {  get; set; }
        public string Info { get; set; }

        /// <summary>
        /// Конструктор добавления сотрудника
        /// </summary>
        /// <param name="id">Id сотрудника</param>
        /// <param name="name">Должность</param>
        /// <param name="baseSalary">ЗП</param>
        /// <param name="bankService">банк</param>
        /// <param name="info">доп. информация</param>
        public EmployeeDTO(int id, string name, double baseSalary, IBankService bankService, string info)
        {
            Id = id;
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
            BankSalary = bankService.CalculateSalary(BaseSalary);
            Info = info;
        }

        
    }
}
