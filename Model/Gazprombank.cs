using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class Gazprombank : IBankService
    {
        public string Name { get; set; }

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary*0.985;
        }

        public Gazprombank()
        {
            Name = "Газпромбанк";
        }
    }
}
