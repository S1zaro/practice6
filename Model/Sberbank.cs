using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class Sberbank : IBankService
    {
        public string Name { get; set; }
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary*0.99;
        }

        public Sberbank()
        {
            Name = "Сбербанк";
        }
    }
}
