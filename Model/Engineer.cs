using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class Engineer : Employee
    {
        public override string GetInfo()
        {
            return Name;
        }


        public Engineer(IBankService bankService, int id) : base(bankService, id)
        {
            Name = "Инженер";
            BaseSalary = 100000;
        }
    }
}
