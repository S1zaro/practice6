using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class Manager : Employee
    {
        public override string GetInfo()
        {
            return Name;
        }

        public Manager(IBankService bankService, int id) : base(bankService, id)
        {
            Name = "Менеджер";
            BaseSalary = 80000;
        }
    }
}
