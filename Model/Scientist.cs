using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class Scientist : Employee
    {
        public override string GetInfo()
        {
            return Name;
        }


        public Scientist(IBankService bankService, int id) : base(bankService, id)
        {
            Name = "Ученый";
            BaseSalary = 120000;
        }
    }
}
