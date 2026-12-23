using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IBankService
    {
        string Name { get; set; }

        /// <summary>
        /// Метод для подсчета ЗП сотрудника с учетом %
        /// </summary>
        /// <param name="baseSalary">ЗП сотрудника</param>
        /// <returns>ЗП с %</returns>
        double CalculateSalary(double baseSalary);
    }
}
